using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Rigidbody2D))]
public class KarakterBase : MonoBehaviour
{
    [Header("Ortak Hız ve Zıplama")]
    public float temelHiz = 6f;
    public float ziplamaGucu = 12f;
    public LayerMask zeminKatmani;
    public Transform zeminKontrol;

    [Header("Ortak Can Sistemi")]
    public float temelCan = 100f;      // Tüm oyunun referans taban canı
    public float canCarpani = 1f;      // Karakter/düşman tipine göre can çarpanı
    public Slider canBariSlider;       // Opsiyonel doğrudan slider bağlantısı

    protected float aktifHiz;
    protected float maksimumCan;
    protected float mevcutCan;
    protected Rigidbody2D rb;
    protected Animator anim;

    // DusmanCanBari scriptinin anlık canı okuyabilmesi için dışa açık özellikler
    public float MevcutCan => mevcutCan;
    public float MaksimumCan => maksimumCan;

    protected virtual void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        aktifHiz = temelHiz;
        CanDegerleriniHesapla();
    }

    public void CanDegerleriniHesapla()
    {
        maksimumCan = temelCan * canCarpani;
        mevcutCan = maksimumCan;

        if (canBariSlider != null)
        {
            canBariSlider.maxValue = maksimumCan;
            canBariSlider.value = mevcutCan;
        }
    }

    public virtual void HasarAl(float miktar)
    {
        mevcutCan -= miktar;
        mevcutCan = Mathf.Clamp(mevcutCan, 0f, maksimumCan);

        if (canBariSlider != null)
        {
            canBariSlider.value = mevcutCan;
        }

        if (mevcutCan <= 0f)
        {
            Ol();
        }
    }

    protected virtual void Ol()
    {
        // Ana karakter ise yok etmek yerine son spawn noktasına ışınla
        OyuncuSpawn oyuncuSpawn = GetComponent<OyuncuSpawn>();
        if (oyuncuSpawn != null)
        {
            oyuncuSpawn.YenidenDog();
            return;
        }

        // Düşman ise sahneden sil
        Destroy(gameObject);
    }

    // --- HAREKET METOTLARI ---
    public void GirdiIleHareketEt(float yatayGirdi, bool ziplamaBasildi)
    {
        rb.linearVelocity = new Vector2(yatayGirdi * aktifHiz, rb.linearVelocity.y);
        YonuCevir(yatayGirdi);

        if (anim != null)
        {
            anim.SetFloat("Hiz", Mathf.Abs(yatayGirdi));
        }

        if (ziplamaBasildi && YerdeMi())
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, ziplamaGucu);
        }
    }

    public bool YerdeMi()
    {
        if (zeminKontrol == null) return false;
        return Physics2D.OverlapCircle(zeminKontrol.position, 0.2f, zeminKatmani);
    }

    protected void YonuCevir(float yonX)
    {
        if (yonX > 0.01f)
            transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
        else if (yonX < -0.01f)
            transform.localScale = new Vector3(-Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
    }
}