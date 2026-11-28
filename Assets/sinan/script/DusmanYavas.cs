using UnityEngine;

public class DusmanYavas : EnemyBase
{
    protected override void Awake()
    {
        base.Awake();

        hizCarpani = 0.75f;  // Standart düşmanın %75'i kadar hız
        canCarpani = 1.5f;   // Standart taban canın %150'si (Tank yapı)
        hasarCarpani = 1.5f; // Standart saldırı hasarının %150'si
    }
}