using System;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovementController2D : MonoBehaviour
{
    [Header("Baðýmlýlýklar")]
    [SerializeField] private MovementConfig _config;
    [SerializeField] private Transform _groundCheckPoint;
    [SerializeField] private LayerMask _groundLayer;

    private Rigidbody2D _rb;
    private IPlayerInput _input;

    private int _facingDirection = 1; // 1: Sað, -1: Sol
    private int _rollDirection = 1;
    private float _rollTimer;
    private float _rollCooldownTimer;
    private bool _isGrounded;

    public bool IsRolling { get; private set; }
    public bool IsGrounded => _isGrounded;
    public int FacingDirection => _facingDirection;
    public float CurrentHorizontalSpeed => Mathf.Abs(_rb.linearVelocity.x);

    public event Action OnRollStarted;
    public event Action OnRollEnded;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _input = GetComponent<IPlayerInput>();
    }

    private void OnEnable()
    {
        if (_input != null)
        {
            _input.OnRollPressed += TryStartRoll;
        }
    }

    private void OnDisable()
    {
        if (_input != null)
        {
            _input.OnRollPressed -= TryStartRoll;
        }
    }

    private void Update()
    {
        if (_config == null || _input == null) return;

        UpdateTimers();

        if (!IsRolling)
        {
            UpdateFacingDirection(_input.MoveX);
        }
    }

    private void FixedUpdate()
    {
        if (_config == null || _input == null) return;

        CheckGround();

        if (IsRolling)
        {
            ApplyRollMovement();
        }
        else
        {
            ApplyLocomotionMovement();
        }
    }

    private void CheckGround()
    {
        if (_groundCheckPoint == null) return;

        _isGrounded = Physics2D.OverlapCircle(
            _groundCheckPoint.position,
            _config.GroundCheckRadius,
            _groundLayer
        );
    }

    private void TryStartRoll()
    {
        if (IsRolling || _rollCooldownTimer > 0f)
            return;

        if (!_isGrounded && !_config.CanRollInAir)
            return;

        if (Mathf.Abs(_input.MoveX) > 0.01f)
        {
            UpdateFacingDirection(_input.MoveX);
        }

        _rollDirection = _facingDirection;
        IsRolling = true;
        _rollTimer = _config.RollDuration;

        OnRollStarted?.Invoke();
    }

    private void UpdateTimers()
    {
        if (IsRolling)
        {
            _rollTimer -= Time.deltaTime;
            if (_rollTimer <= 0f)
            {
                IsRolling = false;
                _rollCooldownTimer = _config.RollCooldown;
                OnRollEnded?.Invoke();
            }
        }
        else if (_rollCooldownTimer > 0f)
        {
            _rollCooldownTimer -= Time.deltaTime;
        }
    }

    private void ApplyLocomotionMovement()
    {
        float targetSpeed = _input.IsSprintHeld
            ? _config.SprintSpeed
            : _config.WalkSpeed;

        // Not: Unity 2022 ve öncesinde _rb.linearVelocity yerine _rb.velocity kullan.
        _rb.linearVelocity = new Vector2(_input.MoveX * targetSpeed, _rb.linearVelocity.y);
    }

    private void ApplyRollMovement()
    {
        float verticalVelocity = _isGrounded ? _rb.linearVelocity.y : 0f;
        _rb.linearVelocity = new Vector2(_rollDirection * _config.RollSpeed, verticalVelocity);
    }

    private void UpdateFacingDirection(float moveX)
    {
        if (moveX > 0.01f && _facingDirection != 1)
        {
            Flip(1);
        }
        else if (moveX < -0.01f && _facingDirection != -1)
        {
            Flip(-1);
        }
    }

    private void Flip(int direction)
    {
        _facingDirection = direction;
        Vector3 scale = transform.localScale;
        scale.x = Mathf.Abs(scale.x) * direction;
        transform.localScale = scale;
    }

    private void OnDrawGizmosSelected()
    {
        if (_groundCheckPoint == null || _config == null) return;

        Gizmos.color = _isGrounded ? Color.green : Color.red;
        Gizmos.DrawWireSphere(_groundCheckPoint.position, _config.GroundCheckRadius);
    }
}