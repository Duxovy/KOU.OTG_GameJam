using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D), typeof(LineRenderer))]
public class PlayerHook2D : MonoBehaviour
{
    [Header("Input (Yeni Input Sistemi)")]
    [SerializeField] private InputActionReference hookAction;

    [Header("Kontrol Kilidi ve Yön")]
    [Tooltip("Kanca sýrasýnda devre dýþý kalacak hareket scriptlerini buraya sürükle.")]
    [SerializeField] private MonoBehaviour[] scriptsToDisableDuringHook;
    [Tooltip("Karakterin yönünü SpriteRenderer.flipX ile çeviriyorsan karakterin SpriteRenderer'ýný buraya ata. Scale.x ile çeviriyorsan boþ býrakabilirsin.")]
    [SerializeField] private SpriteRenderer characterSprite;

    [Header("Algýlama ve UI")]
    [SerializeField] private float detectionRadius = 8f;
    [SerializeField] private LayerMask hookPointLayer;
    [SerializeField] private LayerMask obstacleLayer;
    [SerializeField] private GameObject hookUIIcon;
    [SerializeField] private Transform hookOrigin;

    [Header("Kanca Ucu Görseli")]
    [Tooltip("Zincirin ucuna takýlacak kanca Sprite objesi (Character'ýn alt objesi OLMAMALI).")]
    [SerializeField] private Transform hookTip;
    [Tooltip("Kanca görseli varsayýlan olarak SAÐA bakýyorsa 0, YUKARI bakýyorsa -90, SOLA bakýyorsa 180 gir.")]
    [SerializeField] private float hookTipAngleOffset = 0f;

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

    public bool IsHooking { get; private set; }

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        lr = GetComponent<LineRenderer>();

        if (hookOrigin == null) hookOrigin = transform;
        if (characterSprite == null) characterSprite = GetComponent<SpriteRenderer>();

        lr.positionCount = 0;

        if (hookUIIcon != null) hookUIIcon.SetActive(false);
        if (hookTip != null) hookTip.gameObject.SetActive(false);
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

        if (IsHooking)
        {
            lr.positionCount = 0;
            if (hookTip != null) hookTip.gameObject.SetActive(false);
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

    private void SetMovementScriptsEnabled(bool isEnabled)
    {
        if (scriptsToDisableDuringHook == null) return;

        foreach (MonoBehaviour script in scriptsToDisableDuringHook)
        {
            if (script != null) script.enabled = isEnabled;
        }
    }

    private float GetFacingDirection()
    {
        float dir = Mathf.Sign(transform.localScale.x);
        if (characterSprite != null && characterSprite.flipX)
        {
            dir = -dir;
        }
        return dir;
    }

    private void UpdateHookVisuals(Vector2 origin, Vector2 tipPos, Vector2 aimTarget)
    {
        // 0 noktasý uçta olduðundan zincir halkalarý kanca ucuyla birlikte ilerler ve duvara sabitlenir
        lr.SetPosition(0, tipPos);
        lr.SetPosition(1, origin);

        if (hookTip != null)
        {
            hookTip.position = tipPos;

            Vector2 dir = aimTarget - origin;
            if (dir.sqrMagnitude > 0.0001f)
            {
                float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
                hookTip.rotation = Quaternion.Euler(0f, 0f, angle + hookTipAngleOffset);
            }
        }
    }

    private void FindClosestHookPoint()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, detectionRadius, hookPointLayer);

        HookPoint bestTarget = null;
        float closestDistSqr = float.MaxValue;
        float facingDir = GetFacingDirection();

        foreach (Collider2D hit in hits)
        {
            if (!hit.TryGetComponent(out HookPoint point)) continue;

            // Karakterin baktýðý yön ile HookPoint ters taraftaysa (arkasý dönükse) atla
            float deltaX = point.HookPosition.x - transform.position.x;
            if (deltaX * facingDir < 0f) continue;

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
        SetMovementScriptsEnabled(false);
        if (hookUIIcon != null) hookUIIcon.SetActive(false);

        originalGravityScale = rb.gravityScale;
        Vector2 startPos = rb.position;
        Vector2 hookPos = target.HookPosition;

        float approachDirX = Mathf.Sign(hookPos.x - startPos.x);
        if (Mathf.Approximately(approachDirX, 0f))
            approachDirX = GetFacingDirection();

        // --- 1. AÞAMA: DELAY (Kanca Fýrlatma / Animasyon Bekleme) ---
        if (freezePlayerDuringDelay)
        {
            rb.gravityScale = 0f;
            rb.linearVelocity = Vector2.zero;
        }

        lr.positionCount = 2;
        if (hookTip != null) hookTip.gameObject.SetActive(true);

        float delayElapsed = 0f;
        while (delayElapsed < hookLaunchDelay)
        {
            delayElapsed += Time.deltaTime;
            float t = hookLaunchDelay > 0f ? Mathf.Clamp01(delayElapsed / hookLaunchDelay) : 1f;

            Vector2 currentTipPos = Vector2.Lerp(hookOrigin.position, hookPos, t);
            UpdateHookVisuals(hookOrigin.position, currentTipPos, hookPos);
            yield return null;
        }

        // --- 2. AÞAMA: AÇI VE MESAFEYE GÖRE YÜKSELME / ÇEKÝLME ---
        rb.gravityScale = 0f;
        Vector2 pullTarget = hookPos + Vector2.up * climbClearanceY;

        float initialDistance = Vector2.Distance(rb.position, pullTarget);
        float maxPullDuration = (initialDistance / Mathf.Max(pullSpeed, 0.1f)) + 0.5f;
        float pullElapsed = 0f;

        while (pullElapsed < maxPullDuration)
        {
            Vector2 toTarget = pullTarget - rb.position;
            float remainingDist = toTarget.magnitude;

            if (remainingDist <= arrivalThreshold)
                break;

            rb.linearVelocity = toTarget.normalized * pullSpeed;
            UpdateHookVisuals(hookOrigin.position, hookPos, hookPos);

            pullElapsed += Time.fixedDeltaTime;
            yield return new WaitForFixedUpdate();
        }

        lr.positionCount = 0;
        if (hookTip != null) hookTip.gameObject.SetActive(false);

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
}