using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class KancaSaldiri2D : MonoBehaviour
{
    [Header("Giriş Ayarları (New Input System)")]
    public InputActionReference hafifSaldiriInput;
    public InputActionReference agirSaldiriInput;

    [Header("Referanslar ve Katman")]
    public Transform atisNoktasi;
    public LayerMask dusmanKatmani;
    public LineRenderer saldiriCizgisi; // Opsiyonel: Kanca izi göstermek için

    [Header("Hafif Saldırı (Menzilli Kanca)")]
    public float hafifHasar = 20f;
    public float hafifMenzil = 8f;
    public float hafifBeklemeSuresi = 0.4f;

    [Header("Ağır Saldırı (360° Alan Hasarı)")]
    public float agirHasar = 45f;
    public float agirMenzil = 3.5f;
    public float agirBeklemeSuresi = 1.2f;

    private float sonrakiHafifZaman;
    private float sonrakiAgirZaman;
    private Camera anaKamera;

    void Awake()
    {
        anaKamera = Camera.main;
        if (atisNoktasi == null) atisNoktasi = transform;
        if (saldiriCizgisi != null) saldiriCizgisi.enabled = false;
    }

    void OnEnable()
    {
        if (hafifSaldiriInput != null)
        {
            hafifSaldiriInput.action.Enable();
            hafifSaldiriInput.action.performed += OnHafifSaldiri;
        }
        if (agirSaldiriInput != null)
        {
            agirSaldiriInput.action.Enable();
            agirSaldiriInput.action.performed += OnAgirSaldiri;
        }
    }

    void OnDisable()
    {
        if (hafifSaldiriInput != null)
            hafifSaldiriInput.action.performed -= OnHafifSaldiri;

        if (agirSaldiriInput != null)
            agirSaldiriInput.action.performed -= OnAgirSaldiri;
    }

    void Update()
    {
        // Inspector'da InputActionReference atanmadıysa yedek olarak fare tuşlarını dinle
        if (Mouse.current == null) return;

        if (hafifSaldiriInput == null && Mouse.current.leftButton.wasPressedThisFrame)
            HafifSaldiriYap();

        if (agirSaldiriInput == null && Mouse.current.rightButton.wasPressedThisFrame)
            AgirSaldiriYap();
    }

    private void OnHafifSaldiri(InputAction.CallbackContext context) => HafifSaldiriYap();
    private void OnAgirSaldiri(InputAction.CallbackContext context) => AgirSaldiriYap();

    public void HafifSaldiriYap()
    {
        if (Time.time < sonrakiHafifZaman) return;
        sonrakiHafifZaman = Time.time + hafifBeklemeSuresi;

        if (anaKamera == null) anaKamera = Camera.main;
        if (anaKamera == null || Mouse.current == null) return;

        // Fare konumunu 2D sahne koordinatına çevir
        Vector2 fareEkran = Mouse.current.position.ReadValue();
        Vector3 fareDunya = anaKamera.ScreenToWorldPoint(new Vector3(fareEkran.x, fareEkran.y, Mathf.Abs(anaKamera.transform.position.z)));
        fareDunya.z = 0f;

        Vector2 baslangic = atisNoktasi.position;
        Vector2 yon = ((Vector2)fareDunya - baslangic).normalized;
        Vector2 bitisNoktasi = baslangic + yon * hafifMenzil;

        // Yalnızca Dusman katmanındaki objeleri tara
        RaycastHit2D isabet = Physics2D.Raycast(baslangic, yon, hafifMenzil, dusmanKatmani);

        if (isabet.collider != null)
        {
            bitisNoktasi = isabet.point;
            KarakterBase dusman = isabet.collider.GetComponentInParent<KarakterBase>();
            if (dusman != null)
            {
                dusman.HasarAl(hafifHasar);
            }
        }

        if (saldiriCizgisi != null)
            StartCoroutine(CizgiGoster(baslangic, bitisNoktasi));
    }

    public void AgirSaldiriYap()
    {
        if (Time.time < sonrakiAgirZaman) return;
        sonrakiAgirZaman = Time.time + agirBeklemeSuresi;

        // Karakter merkezli 360 derece alan taraması
        Collider2D[] vurulanlar = Physics2D.OverlapCircleAll(transform.position, agirMenzil, dusmanKatmani);

        foreach (Collider2D hedef in vurulanlar)
        {
            // Yanlışlıkla kendi karakterine vurmayı engelle
            if (hedef.transform.root == transform.root) continue;

            KarakterBase dusman = hedef.GetComponentInParent<KarakterBase>();
            if (dusman != null)
            {
                dusman.HasarAl(agirHasar);
            }
        }
    }

    private IEnumerator CizgiGoster(Vector2 baslangic, Vector2 bitis)
    {
        saldiriCizgisi.enabled = true;
        saldiriCizgisi.SetPosition(0, baslangic);
        saldiriCizgisi.SetPosition(1, bitis);
        yield return new WaitForSeconds(0.08f);
        saldiriCizgisi.enabled = false;
    }

    // Scene ekranında ağır saldırı menzilini kırmızı çember olarak gösterir
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, agirMenzil);
    }
}