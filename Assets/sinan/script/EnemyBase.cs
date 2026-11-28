using UnityEngine;

public class EnemyBase : KarakterBase
{
    [Header("Yapay Zeka ve Takip")]
    public float takipMenzili = 10f;
    public float durmaMesafesi = 1.2f;

    [Header("Saldırı Ayarları (Ortak Hız)")]
    public float temelSaldiriHasari = 20f;
    public float saldiriAraligi = 1.5f;
    public float saldiriMenzili = 1.5f;

    protected float hizCarpani = 1f;
    protected float hasarCarpani = 1f;

    protected Transform oyuncu;
    protected KarakterBase oyuncuKarakterBase;
    private float sonrakiSaldiriZamani = 0f;
    private float aktifHasar;

    [HideInInspector] public bool oyuncuKontrolunde = false;

    protected virtual void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            oyuncu = playerObj.transform;
            oyuncuKarakterBase = playerObj.GetComponent<KarakterBase>();

            if (oyuncuKarakterBase != null)
            {
                temelHiz = oyuncuKarakterBase.temelHiz;
                temelCan = oyuncuKarakterBase.temelCan;
            }
        }

        aktifHiz = temelHiz * hizCarpani;
        aktifHasar = temelSaldiriHasari * hasarCarpani;
        CanDegerleriniHesapla();
    }

    protected virtual void FixedUpdate()
    {
        if (oyuncuKontrolunde || oyuncu == null) return;

        float mesafe = Vector2.Distance(transform.position, oyuncu.position);

        if (mesafe <= takipMenzili && mesafe > durmaMesafesi)
        {
            float yonX = Mathf.Sign(oyuncu.position.x - transform.position.x);
            GirdiIleHareketEt(yonX, false);
        }
        else
        {
            GirdiIleHareketEt(0, false);
        }

        if (mesafe <= saldiriMenzili && Time.time >= sonrakiSaldiriZamani)
        {
            Saldir();
            sonrakiSaldiriZamani = Time.time + saldiriAraligi;
        }
    }

    protected virtual void Saldir()
    {
        float yonX = Mathf.Sign(oyuncu.position.x - transform.position.x);
        YonuCevir(yonX);

        if (anim != null)
        {
            anim.SetTrigger("Saldir");
        }

        if (oyuncuKarakterBase != null)
        {
            oyuncuKarakterBase.HasarAl(aktifHasar);
        }
    }

    protected override void Ol()
    {
        if (oyuncuKontrolunde)
        {
            KarakterSwitchSistemi switchSistemi = FindFirstObjectByType<KarakterSwitchSistemi>();
            if (switchSistemi != null) switchSistemi.AnaKaraktereDon();
        }
        base.Ol();
    }
}