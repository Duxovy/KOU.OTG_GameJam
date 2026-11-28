using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Cinemachine; // Cinemachine 2.x kullanıyorsan "using Cinemachine;" yap

public class KarakterSwitchSistemi : MonoBehaviour
{
    [Header("Referanslar")]
    public CinemachineCamera sanalKamera; // Cinemachine 2.x ise CinemachineVirtualCamera yap
    public LayerMask dusmanKatmani;

    [Header("Switch Ayarları")]
    public float switchMenzili = 12f;
    public float saniyeBasiHasar = 10f;
    public float hasarAraligi = 1f;

    [Header("Yeni Input Sistemi Aksiyonları")]
    public InputAction hareketAksiyonu;
    public InputAction ziplamaAksiyonu;
    public InputAction switchAksiyonu;

    private KarakterBase anaKarakterBase;
    private EnemyBase kontrolEdilenDusman;
    private bool dusmanKontrolEdiliyor = false;
    private Coroutine hasarDongusu;

    // Diğer scriptlerin (örneğin kanca saldırısının) switch durumunu kontrol edebilmesi için
    public bool DusmanKontrolEdiliyor => dusmanKontrolEdiliyor;

    void Awake()
    {
        anaKarakterBase = GetComponent<KarakterBase>();
    }

    void OnEnable()
    {
        hareketAksiyonu.Enable();
        ziplamaAksiyonu.Enable();
        switchAksiyonu.Enable();
        switchAksiyonu.performed += SwitchTetiklendi;
    }

    void OnDisable()
    {
        hareketAksiyonu.Disable();
        ziplamaAksiyonu.Disable();
        switchAksiyonu.Disable();
        switchAksiyonu.performed -= SwitchTetiklendi;
    }

    void Update()
    {
        float yatayGirdi = hareketAksiyonu.ReadValue<Vector2>().x;
        bool ziplamaBasildi = ziplamaAksiyonu.WasPressedThisFrame();

        if (!dusmanKontrolEdiliyor)
        {
            anaKarakterBase.GirdiIleHareketEt(yatayGirdi, ziplamaBasildi);
        }
        else if (kontrolEdilenDusman != null)
        {
            kontrolEdilenDusman.GirdiIleHareketEt(yatayGirdi, ziplamaBasildi);
        }
    }

    private void SwitchTetiklendi(InputAction.CallbackContext context)
    {
        if (!dusmanKontrolEdiliyor)
            DusmanaGec();
        else
            AnaKaraktereDon();
    }

    void DusmanaGec()
    {
        if (Mouse.current == null) return;

        Vector2 fareEkranPos = Mouse.current.position.ReadValue();
        Vector2 fareDunyaPos = Camera.main.ScreenToWorldPoint(fareEkranPos);

        Collider2D hedefCollider = Physics2D.OverlapPoint(fareDunyaPos, dusmanKatmani);

        if (hedefCollider != null && Vector2.Distance(transform.position, hedefCollider.transform.position) <= switchMenzili)
        {
            EnemyBase hedefDusman = hedefCollider.GetComponent<EnemyBase>();
            if (hedefDusman != null)
            {
                kontrolEdilenDusman = hedefDusman;
                kontrolEdilenDusman.oyuncuKontrolunde = true;
                dusmanKontrolEdiliyor = true;

                // Ana karakter zihin kontrolü süresince olduğu yerde sabit kalsın
                anaKarakterBase.GirdiIleHareketEt(0, false);

                if (sanalKamera != null)
                    sanalKamera.Follow = kontrolEdilenDusman.transform;

                hasarDongusu = StartCoroutine(DuzenliHasarAl());
            }
        }
    }

    public void AnaKaraktereDon()
    {
        if (hasarDongusu != null) StopCoroutine(hasarDongusu);

        if (kontrolEdilenDusman != null)
        {
            kontrolEdilenDusman.oyuncuKontrolunde = false;
            kontrolEdilenDusman = null;
        }

        dusmanKontrolEdiliyor = false;

        if (sanalKamera != null)
            sanalKamera.Follow = transform;
    }

    IEnumerator DuzenliHasarAl()
    {
        while (dusmanKontrolEdiliyor)
        {
            yield return new WaitForSeconds(hasarAraligi);

            if (anaKarakterBase != null)
            {
                anaKarakterBase.HasarAl(saniyeBasiHasar);
            }
        }
    }
}