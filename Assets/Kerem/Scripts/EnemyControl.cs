using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Ana karaktere (Player tag'li "Character") eklenir.
/// Bir düþmana baðlanýnca düþmaný en fazla 'maxKontrolSuresi' saniye kontrol ettirir.
/// Kontrol sürdüðü her saniye oyuncu maksimum canýnýn %20'sini kaybeder.
/// </summary>
public class EnemyControl : MonoBehaviour
{
    [Header("Referanslar (boþ býrakýrsan Player tag'li objeden otomatik bulunur)")]
    public Transform oyuncu;
    public KarakterBase oyuncuCan;
    public MonoBehaviour oyuncuHareketScripti;   // PlayerMovementController2D
    public Rigidbody2D oyuncuRb;

    [Header("Kontrol Ayarlarý")]
    public float maxKontrolSuresi = 4f;          // En fazla kaç saniye kontrol edilebilir
    public float saniyeBasinaHasarYuzdesi = 20f; // Kontrol süresince saniyede maks. canýn %20'si
    public float hasarAraligi = 0.25f;           // Hasar bu aralýkla parça parça uygulanýr (toplam deðiþmez)

    [Header("Tuþla Baðlanma (kanca kullanmýyorsan)")]
    public bool tusIleBaglan = true;
    public Key baglanTusu = Key.E;               // Basýlý tut: kontrol eder, býrak: erken bitirir
    public float baglantiMenzili = 8f;

    [Header("Düþman Bulma")]
    [Tooltip("Düþmanlarda DusmanAI yoksa, bu tag'e sahip veya adýnda enemy/dusman geçen objeler düþman sayýlýr. Boþ býrakýrsan sadece ada bakýlýr.")]
    public string dusmanTagi = "";
    [Tooltip("Düþmanda DusmanAI yoksa çalýþma anýnda otomatik eklenir.")]
    public bool eksikBilesenleriOtomatikEkle = true;

    // Durum
    private DusmanAI hedef;
    private bool kontrolAktif;
    private bool tusIleBaslatildi;
    private float gecenSure;
    private float birikenSure;
    private RigidbodyType2D eskiBodyType;

    public bool KontrolAktif => kontrolAktif;
    public float KalanSure => kontrolAktif ? Mathf.Max(0f, maxKontrolSuresi - gecenSure) : 0f;

    private void Start()
    {
        if (oyuncu == null)
            oyuncu = transform; // Bu script zaten Character üzerinde

        if (oyuncuCan == null)
            oyuncuCan = oyuncu.GetComponent<KarakterBase>();

        if (oyuncuHareketScripti == null)
            oyuncuHareketScripti = oyuncu.GetComponent<PlayerMovementController2D>();

        if (oyuncuRb == null)
            oyuncuRb = oyuncu.GetComponent<Rigidbody2D>();

        if (oyuncuCan == null)
            Debug.LogError("[EnemyControl] KarakterBase bulunamadý! Bu script Character objesinde olmalý.", this);
    }

    private void Update()
    {
        if (oyuncuCan == null) return;

        Keyboard klavye = Keyboard.current;

        // ---- Kontrol yokken: tuþla baðlanmayý dinle ----
        if (!kontrolAktif)
        {
            if (tusIleBaglan && klavye != null && klavye[baglanTusu].wasPressedThisFrame)
            {
                DusmanAI enYakin = EnYakinDusmanBul();
                if (enYakin != null)
                    BaglantiKur(enYakin, true);
            }
            return;
        }

        // ---- Kontrol sürerken ----

        // Düþman yok edildiyse bitir
        if (hedef == null)
        {
            BaglantiyiBitir();
            return;
        }

        // Tuþla baþlattýysak, tuþu býrakýnca erken bitir
        if (tusIleBaslatildi && klavye != null && klavye[baglanTusu].wasReleasedThisFrame)
        {
            BaglantiyiBitir();
            return;
        }

        // Süre ve hasar (son karede 4 saniyeyi aþmamak için dt sýnýrlanýr)
        float dt = Mathf.Min(Time.deltaTime, maxKontrolSuresi - gecenSure);
        gecenSure += dt;
        birikenSure += dt;

        while (birikenSure >= hasarAraligi)
        {
            HasarUygula(hasarAraligi);
            birikenSure -= hasarAraligi;
        }

        // Oyuncu öldüyse veya süre bittiyse bitir
        if (oyuncuCan.OluMu || gecenSure >= maxKontrolSuresi)
            BaglantiyiBitir();
    }

    /// <summary>
    /// Kanca (hook) düþmana çarptýðýnda bu metodu çaðýr:
    /// enemyControl.BaglantiKur(dusmanAI);
    /// </summary>
    public bool BaglantiKur(DusmanAI yeniHedef)
    {
        return BaglantiKur(yeniHedef, false);
    }

    /// <summary>
    /// Düþmanda DusmanAI olmasa bile çalýþýr (eksikse otomatik ekler).
    /// Kanca için: enemyControl.BaglantiKur(carpanObje);
    /// </summary>
    public bool BaglantiKur(GameObject dusmanObjesi)
    {
        if (dusmanObjesi == null) return false;

        GameObject kok = DusmanObjesiniBul(dusmanObjesi.transform);
        if (kok == null) kok = dusmanObjesi;

        DusmanAI ai = DusmanAIHazirla(kok);
        return ai != null && BaglantiKur(ai, false);
    }

    private bool BaglantiKur(DusmanAI yeniHedef, bool tustanBasladi)
    {
        if (kontrolAktif || yeniHedef == null || oyuncuCan == null || oyuncuCan.OluMu)
            return false;

        hedef = yeniHedef;
        kontrolAktif = true;
        tusIleBaslatildi = tustanBasladi;
        gecenSure = 0f;
        birikenSure = 0f;

        // Düþman artýk oyuncunun tuþlarýyla hareket eder
        hedef.SetControlled(true);

        // Oyuncu hareketsiz kalsýn
        if (oyuncuHareketScripti != null)
            oyuncuHareketScripti.enabled = false;

        if (oyuncuRb != null)
        {
            eskiBodyType = oyuncuRb.bodyType;
#if UNITY_6000_0_OR_NEWER
            oyuncuRb.linearVelocity = Vector2.zero;
#else
            oyuncuRb.velocity = Vector2.zero;
#endif
            oyuncuRb.angularVelocity = 0f;
            oyuncuRb.bodyType = RigidbodyType2D.Kinematic; // havada asýlý kalmasýn, kaymasýn
        }

        return true;
    }

    public void BaglantiyiBitir()
    {
        if (!kontrolAktif) return;

        // Son yarým parça için kalan hasarý uygula (toplam hasar tam kalsýn)
        if (birikenSure > 0f && !oyuncuCan.OluMu)
            HasarUygula(birikenSure);
        birikenSure = 0f;

        kontrolAktif = false;
        tusIleBaslatildi = false;

        if (hedef != null)
            hedef.SetControlled(false);
        hedef = null;

        if (oyuncuRb != null)
            oyuncuRb.bodyType = eskiBodyType;

        if (oyuncuHareketScripti != null)
            oyuncuHareketScripti.enabled = true;
    }

    private void HasarUygula(float sure)
    {
        float hasar = oyuncuCan.MaksimumCan * (saniyeBasinaHasarYuzdesi / 100f) * sure;
        oyuncuCan.HasarAl(hasar);
    }

    private DusmanAI EnYakinDusmanBul()
    {
        Vector2 merkez = oyuncu.position;
        Collider2D[] bulunanlar = Physics2D.OverlapCircleAll(merkez, baglantiMenzili);

        GameObject enYakin = null;
        float enKisaMesafe = Mathf.Infinity;

        foreach (Collider2D c in bulunanlar)
        {
            GameObject aday = DusmanObjesiniBul(c.transform);
            if (aday == null) continue;

            float mesafe = Vector2.Distance(merkez, aday.transform.position);
            if (mesafe < enKisaMesafe)
            {
                enKisaMesafe = mesafe;
                enYakin = aday;
            }
        }

        if (enYakin == null)
        {
            Debug.LogWarning("[EnemyControl] Menzilde düþman bulunamadý. Düþmanda Collider2D olmalý ve menzil içinde olmalý.");
            return null;
        }

        return DusmanAIHazirla(enYakin);
    }

    // Çarpan collider'dan yukarý doðru çýkarak düþman objesini bulur
    private GameObject DusmanObjesiniBul(Transform t)
    {
        Transform simdiki = t;
        while (simdiki != null)
        {
            if (simdiki == oyuncu) return null; // oyuncunun kendisi/çocuklarý düþman deðil

            if (simdiki.GetComponent<DusmanAI>() != null)
                return simdiki.gameObject;

            if (eksikBilesenleriOtomatikEkle && DusmanMu(simdiki.gameObject))
                return simdiki.gameObject;

            simdiki = simdiki.parent;
        }
        return null;
    }

    private bool DusmanMu(GameObject go)
    {
        if (!string.IsNullOrEmpty(dusmanTagi) && go.CompareTag(dusmanTagi))
            return true;

        string ad = go.name.ToLowerInvariant();
        return ad.Contains("Enemy") || ad.Contains("dusman") || ad.Contains("düþman");

    }

    // Düþmanda DusmanAI yoksa ekler
    private DusmanAI DusmanAIHazirla(GameObject go)
    {
        DusmanAI ai = go.GetComponent<DusmanAI>();

        if (ai == null && eksikBilesenleriOtomatikEkle)
        {
            ai = go.AddComponent<DusmanAI>();
            ai.oyuncu = oyuncu;
            ai.saldiriMenzili = 0f;      // otomatik eklenen AI saldýrý yapmasýn
            ai.oyuncuyuTakipEt = false;
            Debug.Log("[EnemyControl] '" + go.name + "' objesinde DusmanAI yoktu, otomatik eklendi.");
        }

        return ai;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, baglantiMenzili);
    }
}