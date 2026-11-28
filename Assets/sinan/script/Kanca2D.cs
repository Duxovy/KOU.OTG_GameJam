using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(LineRenderer), typeof(Rigidbody2D))]
public class Kanca2D : MonoBehaviour
{
    private LineRenderer lr;
    private DistanceJoint2D joint;
    private Vector2 kancaNoktasi;
    private KarakterSwitchSistemi switchSistemi;

    [Header("Kanca Ayarları")]
    public LayerMask tutunulabilirKatman;
    public Transform kancaUcu;
    public Camera anaKamera;
    public float maksimumMesafe = 15f;

    [Header("Yeni Input Sistemi")]
    public InputAction kancaAksiyonu; // Örn: E, Left Shift veya Orta Fare Tuşu

    void Awake()
    {
        lr = GetComponent<LineRenderer>();
        switchSistemi = GetComponent<KarakterSwitchSistemi>();
        if (anaKamera == null) anaKamera = Camera.main;
    }

    void OnEnable()
    {
        kancaAksiyonu.Enable();
    }

    void OnDisable()
    {
        kancaAksiyonu.Disable();
    }

    void Update()
    {
        // Switch aktifken ana karakterin kanca atmasını engeller
        if (switchSistemi != null && switchSistemi.DusmanKontrolEdiliyor)
        {
            if (joint != null) KancayiBirak();
            return;
        }

        if (kancaAksiyonu.WasPressedThisFrame())
        {
            KancaAt();
        }
        else if (kancaAksiyonu.WasReleasedThisFrame())
        {
            KancayiBirak();
        }
    }

    void LateUpdate()
    {
        IpiCiz();
    }

    void KancaAt()
    {
        if (Mouse.current == null) return;

        Vector2 fareEkranPos = Mouse.current.position.ReadValue();
        Vector2 farePozisyonu = anaKamera.ScreenToWorldPoint(fareEkranPos);
        Vector2 atisYonu = (farePozisyonu - (Vector2)kancaUcu.position).normalized;

        RaycastHit2D hit = Physics2D.Raycast(kancaUcu.position, atisYonu, maksimumMesafe, tutunulabilirKatman);

        if (hit.collider != null)
        {
            kancaNoktasi = hit.point;

            joint = gameObject.AddComponent<DistanceJoint2D>();
            joint.autoConfigureConnectedAnchor = false;
            joint.connectedAnchor = kancaNoktasi;

            joint.maxDistanceOnly = true;
            joint.distance = Vector2.Distance(transform.position, kancaNoktasi);

            lr.positionCount = 2;
        }
    }

    public void KancayiBirak()
    {
        lr.positionCount = 0;
        if (joint != null)
        {
            Destroy(joint);
        }
    }

    void IpiCiz()
    {
        if (joint == null) return;

        lr.SetPosition(0, kancaUcu.position);
        lr.SetPosition(1, kancaNoktasi);
    }
}