using System;
using UnityEngine;

public interface IPlayerInput
{
    float MoveX { get; }
    bool IsSprintHeld { get; }
    event Action OnRollPressed;
}

public class PlayerInputHandler : MonoBehaviour, IPlayerInput
{
    [Header("Tuþ Atamalarý")]
    [SerializeField] private KeyCode _sprintKey = KeyCode.LeftShift;
    [SerializeField] private KeyCode _rollKey = KeyCode.LeftControl;

    public float MoveX { get; private set; }
    public bool IsSprintHeld { get; private set; }
    public event Action OnRollPressed;

    private void Update()
    {
        MoveX = Input.GetAxisRaw("Horizontal");
        IsSprintHeld = Input.GetKey(_sprintKey);

        if (Input.GetKeyDown(_rollKey))
        {
            OnRollPressed?.Invoke();
        }
    }
}