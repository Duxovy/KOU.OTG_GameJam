using UnityEngine;

public class HookPoint : MonoBehaviour
{
    [Tooltip("Boþ býrakýlýrsa karakter geldiði yöne göre platformun üstüne otomatik çýkar.")]
    [SerializeField] private Transform landingPoint;

    [Tooltip("UI ikonunun bu noktadan ne kadar yukarýda/yanda duracaðý.")]
    [SerializeField] private Vector2 uiOffset = new Vector2(0f, 0.8f);

    public Vector2 HookPosition => transform.position;
    public Vector2 UIPosition => (Vector2)transform.position + uiOffset;
    public Transform LandingPoint => landingPoint;

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, 0.25f);

        if (landingPoint != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(landingPoint.position, 0.2f);
            Gizmos.DrawLine(transform.position, landingPoint.position);
        }
    }
}