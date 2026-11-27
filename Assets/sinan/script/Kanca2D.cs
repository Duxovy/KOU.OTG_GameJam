using UnityEngine;

public class Kanca2D : MonoBehaviour
{
    private LineRenderer lr;
    private DistanceJoint2D joint;
    private Vector2 kancaNoktasi;

    [Header("Ayarlar")]
    public LayerMask tutunulabilirKatman;
    public Transform kancaUcu;
    public Camera anaKamera;
    public float maksimumMesafe = 15f;

    void Awake()
    {
        lr = GetComponent<LineRenderer>();
        if (anaKamera == null) anaKamera = Camera.main;
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            KancaAt();
        }
        else if (Input.GetMouseButtonUp(0))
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
        // Farenin ekrandaki yerini 2D oyun dünyası koordinatına çevirir
        Vector2 farePozisyonu = anaKamera.ScreenToWorldPoint(Input.mousePosition);
        Vector2 atisYonu = (farePozisyonu - (Vector2)kancaUcu.position).normalized;

        // Kanca ucundan fare yönüne doğru 2D ışın gönderir
        RaycastHit2D hit = Physics2D.Raycast(kancaUcu.position, atisYonu, maksimumMesafe, tutunulabilirKatman);

        if (hit.collider != null)
        {
            kancaNoktasi = hit.point;

            // Karaktere anlık olarak DistanceJoint2D ekle
            joint = gameObject.AddComponent<DistanceJoint2D>();
            joint.autoConfigureConnectedAnchor = false;
            joint.connectedAnchor = kancaNoktasi;

            // Sadece maksimum mesafeyi sınırla ki ip gevşeyebilsin (sallanma hissi için kritik)
            joint.maxDistanceOnly = true;
            joint.distance = Vector2.Distance(transform.position, kancaNoktasi);

            lr.positionCount = 2;
        }
    }

    void KancayiBirak()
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