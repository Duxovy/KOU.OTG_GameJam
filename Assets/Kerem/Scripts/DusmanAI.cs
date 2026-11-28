using UnityEngine;
using UnityEngine.InputSystem;

public class DusmanAI : MonoBehaviour
{
    [Header("Algýlama Ayarlarý")]
    public float algilamaMesafesi = 50f;
    public Transform oyuncu;

    [Header("Saldýrý Ayarlarý")]
    public float saldiriMenzili = 2f;
    public float saldiriHasari = 10f;
    public float saldiriAraligi = 2f;

    [Header("Hareket Ayarlarý")]
    public bool oyuncuyuTakipEt = false;   // Ýstersen düþman oyuncuya yürüsün
    public float takipHizi = 2f;

    [Header("Kontrol (oyuncu ele geçirince)")]
    public float kontrolHizi = 4f;

    private float sonrakiSaldiriZamani;
    private bool kontrolEdiliyor;

    private Animator anim;
    private Rigidbody2D rb;

    public bool KontrolEdiliyor => kontrolEdiliyor;

    private void Start()
    {
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();

        // Oyuncuyu otomatik bul
        if (oyuncu == null)
        {
            GameObject bulunanOyuncu = GameObject.FindGameObjectWithTag("Player");

            if (bulunanOyuncu != null)
                oyuncu = bulunanOyuncu.transform;
        }
    }

    // EnemyControl tarafýndan çaðrýlýr
    public void SetControlled(bool deger)
    {
        kontrolEdiliyor = deger;

        // Kontrol bitince yatay hareket dursun
        if (!deger)
            HareketEt(Vector2.zero);
    }

    private void Update()
    {
        // Oyuncu tarafýndan kontrol ediliyorsa normal AI çalýþmaz
        if (kontrolEdiliyor)
        {
            KontrolluHareket();
            return;
        }

        if (oyuncu == null)
            return;

        float mesafe = Vector2.Distance(transform.position, oyuncu.position);

        if (mesafe <= algilamaMesafesi)
        {
            if (mesafe <= saldiriMenzili)
            {
                Saldir();
            }
            else if (oyuncuyuTakipEt)
            {
                Vector2 yon = (oyuncu.position - transform.position).normalized;
                HareketEt(yon * takipHizi);
            }
        }
    }

    private void KontrolluHareket()
    {
        Keyboard k = Keyboard.current;
        if (k == null) return;

        Vector2 girdi = Vector2.zero;
        if (k.wKey.isPressed || k.upArrowKey.isPressed) girdi.y += 1f;
        if (k.sKey.isPressed || k.downArrowKey.isPressed) girdi.y -= 1f;
        if (k.dKey.isPressed || k.rightArrowKey.isPressed) girdi.x += 1f;
        if (k.aKey.isPressed || k.leftArrowKey.isPressed) girdi.x -= 1f;

        HareketEt(girdi.normalized * kontrolHizi);
    }

    private void HareketEt(Vector2 hiz)
    {
        if (rb == null)
        {
            transform.Translate(hiz * Time.deltaTime);
            return;
        }

#if UNITY_6000_0_OR_NEWER
        Vector2 mevcut = rb.linearVelocity;
#else
        Vector2 mevcut = rb.velocity;
#endif

        // Yer çekimi varsa (platformer) sadece yatay hareket et, düþüþü bozma
        Vector2 yeni = rb.gravityScale > 0f ? new Vector2(hiz.x, mevcut.y) : hiz;

#if UNITY_6000_0_OR_NEWER
        rb.linearVelocity = yeni;
#else
        rb.velocity = yeni;
#endif
    }

    private void Saldir()
    {
        if (Time.time < sonrakiSaldiriZamani)
            return;

        sonrakiSaldiriZamani = Time.time + saldiriAraligi;

        KarakterBase oyuncuCan = oyuncu.GetComponent<KarakterBase>();

        if (oyuncuCan != null)
        {
            oyuncuCan.HasarAl(saldiriHasari);
        }

        if (anim != null)
        {
            anim.SetTrigger("Saldiri");
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, algilamaMesafesi);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, saldiriMenzili);
    }
}
