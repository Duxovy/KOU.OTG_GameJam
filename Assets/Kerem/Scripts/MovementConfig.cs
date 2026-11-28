using UnityEngine;

[CreateAssetMenu(fileName = "MovementConfig", menuName = "Game/Movement Config")]
public class MovementConfig : ScriptableObject
{
    [Header("Hareket Hizlari")]
    public float WalkSpeed = 6f;
    public float SprintSpeed = 10f;

    [Header("Takla / Roll Ayarlari")]
    public float RollSpeed = 14f;
    public float RollDuration = 0.25f;
    public float RollCooldown = 0.6f;
    public bool CanRollInAir = false;

    [Header("Zemin Kontrolu")]
    public float GroundCheckRadius = 0.2f;
}