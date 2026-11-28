using UnityEngine;

public class DusmanBasit : EnemyBase
{
    protected override void Awake()
    {
        base.Awake();

        hizCarpani = 1.0f;   // Ana karakterle aynı hız (%100)
        canCarpani = 1.0f;   // Standart taban can (%100)
        hasarCarpani = 1.0f; // Ortalama saldırı hasarı (%100)
    }
}