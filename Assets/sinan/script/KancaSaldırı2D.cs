using System.Collections;
using UnityEngine;

public class KancaSaldiri2D : MonoBehaviour
{
    private LineRenderer lr;
    private Camera anaKamera;
    private bool saldiriyorMu = false;

    [Header("Genel Ayarlar")]
    public Transform kancaUcu;
    public LayerMask dusmanKatmani;

    [Header("Hafif Saldırı (İleri Fırlatma)")]
    public float hafifHasar = 20f;
    public float firlatmaMenzili = 8f;
    public float firlatmaHizi = 35f;

    [Header("Ağır Saldırı (Dairesel Alan)")]
    public float agirHasar = 45f;
    public float donusYaricapi = 3.5f;
    public float donusSuresi = 0.4f;

    void Awake()
    {
        lr = GetComponent<LineRenderer>();
        anaKamera = Camera.main;
    }

    void Update()
    {
        if (saldiriyorMu) return; // Saldırı bitmeden yenisini başlatma

        // Sol Tık: Hafif Saldırı (Kanca Fırlatma)
        if (Input.GetMouseButtonDown(0))
        {
            StartCoroutine(HafifSaldiriYap());
        }
        // Sağ Tık: Ağır Saldırı (Etrafında Döndürme)
        else if (Input.GetMouseButtonDown(1))
        {
            StartCoroutine(AgirSaldiriYap());
        }
    }

    IEnumerator HafifSaldiriYap()
    {
        saldiriyorMu = true;
        lr.positionCount = 2;

        Vector2 farePos = anaKamera.ScreenToWorldPoint(Input.mousePosition);
        Vector2 yon = (farePos - (Vector2)kancaUcu.position).normalized;
        Vector2 baslangicPos = kancaUcu.position;
        Vector2 hedefPos = baslangicPos + (yon * firlatmaMenzili);

        bool hasarVerildi = false;
        float gecenMesafe = 0f;

        // 1. Aşama: Kancayı ileri fırlat
        while (gecenMesafe < firlatmaMenzili)
        {
            gecenMesafe += firlatmaHizi * Time.deltaTime;
            Vector2 anlikUcPos = Vector2.Lerp(baslangicPos, hedefPos, gecenMesafe / firlatmaMenzili);

            lr.SetPosition(0, kancaUcu.position);
            lr.SetPosition(1, anlikUcPos);

            // Ucundaki küçük bir daire ile düşmana çarpma kontrolü
            Collider2D vurulan = Physics2D.OverlapCircle(anlikUcPos, 0.4f, dusmanKatmani);
            if (vurulan != null && !hasarVerildi)
            {
                DusmanCan dusman = vurulan.GetComponent<DusmanCan>();
                if (dusman != null) dusman.HasarAl(hafifHasar);

                hasarVerildi = true;
                hedefPos = anlikUcPos; // Düşmana çarpınca daha ileri gitmesin, geri dönsün
                break;
            }

            yield return null;
        }

        // 2. Aşama: Kancayı geri çek
        float donusOrani = 0f;
        Vector2 enUzakNokta = lr.GetPosition(1);
        while (donusOrani < 1f)
        {
            donusOrani += (firlatmaHizi / firlatmaMenzili) * Time.deltaTime;
            Vector2 geriPos = Vector2.Lerp(enUzakNokta, kancaUcu.position, donusOrani);

            lr.SetPosition(0, kancaUcu.position);
            lr.SetPosition(1, geriPos);
            yield return null;
        }

        lr.positionCount = 0;
        saldiriyorMu = false;
    }

    IEnumerator AgirSaldiriYap()
    {
        saldiriyorMu = true;
        lr.positionCount = 2;

        // Alan içindeki tüm düşmanları bul ve hasar ver
        Collider2D[] vurulanDusmanlar = Physics2D.OverlapCircleAll(transform.position, donusYaricapi, dusmanKatmani);
        foreach (Collider2D dusmanCollider in vurulanDusmanlar)
        {
            DusmanCan dusman = dusmanCollider.GetComponent<DusmanCan>();
            if (dusman != null)
            {
                dusman.HasarAl(agirHasar);
            }
        }

        // Kancayı karakterin etrafında 360 derece döndürerek görselleştir
        float gecenSure = 0f;
        while (gecenSure < donusSuresi)
        {
            gecenSure += Time.deltaTime;
            float aci = (gecenSure / donusSuresi) * 360f * Mathf.Deg2Rad;

            Vector2 donusNoktasi = (Vector2)transform.position + new Vector2(Mathf.Cos(aci), Mathf.Sin(aci)) * donusYaricapi;

            lr.SetPosition(0, kancaUcu.position);
            lr.SetPosition(1, donusNoktasi);
            yield return null;
        }

        lr.positionCount = 0;
        saldiriyorMu = false;
    }

    // Unity Sahne (Scene) ekranında ağır saldırı menzilini kırmızı çember olarak gösterir
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, donusYaricapi);
    }
}