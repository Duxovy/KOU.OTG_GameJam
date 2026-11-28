using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D), typeof(LineRenderer))]
public class PlayerHook2D : MonoBehaviour
{
    [Header("Kontrol Kilidi")]
    [Tooltip("Kanca sýrasýnda devre dýþý kalacak hareket scriptlerini (örn. PlayerMovementController) buraya sürükle.")]
    [SerializeField] private MonoBehaviour[] scriptsToDisableDuringHook;

    [Header("Input (Yeni Input Sistemi)")]
    [SerializeField] private InputActionReference hookAction;

    [Header("Algýlama ve UI")]
    [SerializeField] private float detectionRadius = 8f;
    [SerializeField] private LayerMask hookPointLayer;
    [SerializeField] private LayerMask obstacleLayer; // Duvar arkasýndan tutunmayý engellemek için
    [SerializeField] private GameObject hookUIIcon;   // World Space Canvas veya Sprite ikonu
    [SerializeField] private Transform hookOrigin;    // Ýpin çýkacaðý nokta (karakterin eli/omzu)

    [Header("Zamanlama ve Animasyon Uyumu")]
    [Tooltip("Tuþa bastýktan sonra karakterin harekete geçmeden önce bekleyeceði süre (sn).")]
    [SerializeField] private float hookLaunchDelay = 0.2f;
    [SerializeField] private bool freezePlayerDuringDelay = true;

    [Header("Çekiþ ve Platforma Çýkma")]
    [SerializeField] private float pullSpeed = 18f;
    [Tooltip("Karakterin köþeye takýlmamasý için HookPoint'in ne kadar üstüne hedefleneceði.")]
    [SerializeField] private float climbClearanceY = 0.6f;
    [SerializeField] private float arrivalThreshold = 0.35f;

    [Tooltip("LandingPoint atanmamýþsa platformun içine doðru yatayda ne kadar ilerleyeceði.")]
    [SerializeField] private float autoMountHorizontalOffset = 1.2f;
    [SerializeField] private float autoMountVerticalOffset = 0.7f;
    [SerializeField] private float mountSpeed = 10f;
    [SerializeField] private float exitMomentumX = 3f;

    private Rigidbody2D rb;
    private LineRenderer lr;
    private HookPoint currentTarget;
    private float originalGravityScale;

    // Mevcut hareket scriptinin kanca sýrasýnda çakýþmamasý için bu özelliði kontrol et
    public bool IsHooking { get; private set; }

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        lr = GetComponent<LineRenderer>();

        if (hookOrigin == null) hookOrigin = transform;
        lr.positionCount = 0;

        if (hookUIIcon != null) hookUIIcon.SetActive(false);
    }

    private void OnEnable()
    {
        if (hookAction != null)
        {
            hookAction.action.Enable();
            hookAction.action.performed += OnHookInput;
        }
    }

    private void OnDisable()
    {
        if (hookAction != null)
        {
            hookAction.action.performed -= OnHookInput;
        }

        if (hookAction != null)
        {
            hookAction.action.performed -= OnHookInput;
        }

        if (IsHooking)
        {
            SetMovementScriptsEnabled(true);
            IsHooking = false;
        }
    }

    private void Update()
    {
        if (IsHooking) return;

        FindClosestHookPoint();
        UpdateUIIcon();
    }

    private void FindClosestHookPoint()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, detectionRadius, hookPointLayer);

        HookPoint bestTarget = null;
        float closestDistSqr = float.MaxValue;

        foreach (Collider2D hit in hits)
        {
            if (!hit.TryGetComponent(out HookPoint point)) continue;

            // Arada katý duvar varsa bu noktayý geç (obstacleLayer boþ býrakýlýrsa kontrol edilmez)
            if (obstacleLayer.value != 0)
            {
                RaycastHit2D wallHit = Physics2D.Linecast(hookOrigin.position, point.HookPosition, obstacleLayer);
                if (wallHit.collider != null) continue;
            }

            float distSqr = ((Vector2)transform.position - point.HookPosition).sqrMagnitude;
            if (distSqr < closestDistSqr)
            {
                closestDistSqr = distSqr;
                bestTarget = point;
            }
        }

        currentTarget = bestTarget;
    }

    private void UpdateUIIcon()
    {
        if (hookUIIcon == null) return;

        if (currentTarget != null)
        {
            if (!hookUIIcon.activeSelf) hookUIIcon.SetActive(true);
            hookUIIcon.transform.position = currentTarget.UIPosition;
        }
        else if (hookUIIcon.activeSelf)
        {
            hookUIIcon.SetActive(false);
        }
    }

    private void OnHookInput(InputAction.CallbackContext context)
    {
        if (IsHooking || currentTarget == null) return;

        StartCoroutine(HookRoutine(currentTarget));
    }

    private IEnumerator HookRoutine(HookPoint target)
    {
        IsHooking = true;
        SetMovementScriptsEnabled(false); // Kontrolleri kapat
        if (hookUIIcon != null) hookUIIcon.SetActive(false);

        originalGravityScale = rb.gravityScale;
        Vector2 startPos = rb.position;
        Vector2 hookPos = target.HookPosition;

        // Geliþ yönünü baþlangýçta kaydet (saða mý sola mý çýkacaðýný belirler)
        float approachDirX = Mathf.Sign(hookPos.x - startPos.x);
        if (Mathf.Approximately(approachDirX, 0f))
            approachDirX = Mathf.Sign(transform.localScale.x);

        // --- 1. AÞAMA: DELAY (Kanca Fýrlatma / Animasyon Bekleme) ---
        if (freezePlayerDuringDelay)
        {
            rb.gravityScale = 0f;
            rb.linearVelocity = Vector2.zero; // Unity 2022 ve öncesi için: rb.velocity
        }

        lr.positionCount = 2;
        float delayElapsed = 0f;
        while (delayElapsed < hookLaunchDelay)
        {
            delayElapsed += Time.deltaTime;
            float t = hookLaunchDelay > 0f ? Mathf.Clamp01(delayElapsed / hookLaunchDelay) : 1f;

            // Geçici görsel geri bildirim: Ýp delay süresince hedefe uzanýr
            lr.SetPosition(0, hookOrigin.position);
            lr.SetPosition(1, Vector2.Lerp(hookOrigin.position, hookPos, t));
            yield return null;
        }

        // --- 2. AÞAMA: AÇI VE MESAFEYE GÖRE YÜKSELME / ÇEKÝLME ---
        rb.gravityScale = 0f;
        Vector2 pullTarget = hookPos + Vector2.up * climbClearanceY;

        // Mesafeye baðlý maksimum güvenlik süresi (engele takýlýrsa sonsuz döngü olmasýn)
        float initialDistance = Vector2.Distance(rb.position, pullTarget);
        float maxPullDuration = (initialDistance / Mathf.Max(pullSpeed, 0.1f)) + 0.5f;
        float pullElapsed = 0f;

        while (pullElapsed < maxPullDuration)
        {
            Vector2 toTarget = pullTarget - rb.position;
            float remainingDist = toTarget.magnitude;

            if (remainingDist <= arrivalThreshold)
                break;

            // Karakter ve HookPoint arasýndaki güncel açý doðrultusunda hýz uygula
            rb.linearVelocity = toTarget.normalized * pullSpeed;

            lr.SetPosition(0, hookOrigin.position);
            lr.SetPosition(1, hookPos);

            pullElapsed += Time.fixedDeltaTime;
            yield return new WaitForFixedUpdate();
        }

        // Ýpi býrak (artýk yükselme bitti, platformun üzerine geçiliyor)
        lr.positionCount = 0;

        // --- 3. AÞAMA: PLATFORMUN ÜZERÝNE ÇIKMA (SAÐA / SOLA ÝLERLEME) ---
        Vector2 mountTarget = target.LandingPoint != null
            ? (Vector2)target.LandingPoint.position
            : new Vector2(hookPos.x + (approachDirX * autoMountHorizontalOffset), hookPos.y + autoMountVerticalOffset);

        float mountDist = Vector2.Distance(rb.position, mountTarget);
        float maxMountDuration = (mountDist / Mathf.Max(mountSpeed, 0.1f)) + 0.35f;
        float mountElapsed = 0f;

        while (mountElapsed < maxMountDuration)
        {
            Vector2 toMount = mountTarget - rb.position;
            if (toMount.magnitude <= 0.15f)
                break;

            rb.linearVelocity = toMount.normalized * mountSpeed;

            mountElapsed += Time.fixedDeltaTime;
            yield return new WaitForFixedUpdate();
        }

        // --- BÝTÝÞ: FÝZÝÐÝ VE KONTROLÜ GERÝ VER ---
        rb.gravityScale = originalGravityScale;
        rb.linearVelocity = new Vector2(approachDirX * exitMomentumX, 0f);
        SetMovementScriptsEnabled(true);
        IsHooking = false;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);
    }
    private void SetMovementScriptsEnabled(bool isEnabled)
    {
        if (scriptsToDisableDuringHook == null) return;

        foreach (MonoBehaviour script in scriptsToDisableDuringHook)
        {
            if (script != null) script.enabled = isEnabled;
        }
    }
}