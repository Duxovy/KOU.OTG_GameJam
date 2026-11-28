using UnityEngine;
using UnityEngine.InputSystem;

public class KarakterHareketAnimasyon : MonoBehaviour
{
    private Animator animator;

    [Header("Input Actions")]
    [SerializeField] private InputActionReference moveAction;
    [SerializeField] private InputActionReference sprintAction;
    [SerializeField] private InputActionReference hitAction;

    private static readonly int IsWalkingHash = Animator.StringToHash("IsWalking");
    private static readonly int IsRunningHash = Animator.StringToHash("IsRunning");
    static readonly int IsHitHash = Animator.StringToHash("IsHit");

    void Awake()
    {
        animator = GetComponent<Animator>();
    }

    void OnEnable()
    {
        moveAction?.action.Enable();
        sprintAction?.action.Enable();
        hitAction?.action.Enable();
    }

    void OnDisable()
    {
        moveAction?.action.Disable();
        sprintAction?.action.Disable();
        hitAction?.action.Disable();
    }

    void Update()
    {
        if (moveAction == null || sprintAction == null || hitAction == null) return;

        // Hareket girdisini oku (WASD, ok tuþlarý veya gamepad analog)
        Vector2 hareketGirdisi = moveAction.action.ReadValue<Vector2>();
        bool hareketEdiyor = hareketGirdisi.sqrMagnitude > 0.01f;
        

        // Koþma (Sprint) tuþu basýlý tutuluyor mu kontrol et
        bool kosmaTusuBasili = sprintAction.action.IsPressed();

        animator.SetBool(IsWalkingHash, hareketEdiyor);
        animator.SetBool(IsRunningHash, hareketEdiyor && kosmaTusuBasili);

        bool hitTusuBasildi = hitAction.action.WasPressedThisFrame();
        animator.SetBool(IsHitHash, hitTusuBasildi);
    }
}