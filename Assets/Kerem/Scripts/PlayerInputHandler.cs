using System;
using UnityEngine;
using UnityEngine.InputSystem;

public interface IPlayerInput
{
    float MoveX { get; }
    bool IsSprintHeld { get; }
    event Action OnRollPressed;
}

public class PlayerInputHandler : MonoBehaviour, IPlayerInput
{
    [Header("Input Action Referanslarý")]
    [SerializeField] private InputActionReference _moveAction;
    [SerializeField] private InputActionReference _sprintAction;
    [SerializeField] private InputActionReference _rollAction;

    public float MoveX { get; private set; }
    public bool IsSprintHeld { get; private set; }
    public event Action OnRollPressed;

    private void OnEnable()
    {
        _moveAction?.action.Enable();
        _sprintAction?.action.Enable();

        if (_rollAction != null)
        {
            _rollAction.action.Enable();
            _rollAction.action.performed += HandleRollPerformed;
        }
    }

    private void OnDisable()
    {
        if (_rollAction != null)
        {
            _rollAction.action.performed -= HandleRollPerformed;
            _rollAction.action.Disable();
        }

        _moveAction?.action.Disable();
        _sprintAction?.action.Disable();

        MoveX = 0f;
        IsSprintHeld = false;
    }

    private void Update()
    {
        if (_moveAction != null)
        {
            MoveX = _moveAction.action.ReadValue<Vector2>().x;
        }

        if (_sprintAction != null)
        {
            IsSprintHeld = _sprintAction.action.IsPressed();
        }
    }

    private void HandleRollPerformed(InputAction.CallbackContext context)
    {
        OnRollPressed?.Invoke();
    }
}