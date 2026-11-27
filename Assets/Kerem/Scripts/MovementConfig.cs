using UnityEngine;

[CreateAssetMenu(fileName = "MovementConfig", menuName = "Game/Player/Movement Config")]
public class MovementConfig : ScriptableObject
{
    [Header("Yatay Hareket")]
    [SerializeField, Min(0f)] private float _walkSpeed = 5.5f;
    [SerializeField, Min(0f)] private float _sprintSpeed = 9f;

    [Header("Takla (Roll) Ayarlarý")]
    [SerializeField, Min(0f)] private float _rollSpeed = 13f;
    [SerializeField, Min(0.05f)] private float _rollDuration = 0.35f;
    [SerializeField, Min(0f)] private float _rollCooldown = 0.6f;
    [SerializeField] private bool _canRollInAir = true;

    [Header("Zemin Kontrolü")]
    [SerializeField, Min(0.01f)] private float _groundCheckRadius = 0.2f;

    public float WalkSpeed => _walkSpeed;
    public float SprintSpeed => _sprintSpeed;
    public float RollSpeed => _rollSpeed;
    public float RollDuration => _rollDuration;
    public float RollCooldown => _rollCooldown;
    public bool CanRollInAir => _canRollInAir;
    public float GroundCheckRadius => _groundCheckRadius;
}