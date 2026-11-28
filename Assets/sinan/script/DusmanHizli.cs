using UnityEngine;

public class DusmanHizli : EnemyBase
{
    protected override void Awake()
    {
        base.Awake();

        hizCarpani = 1.25f;  // Standart düşmanın %125'i kadar hız
        canCarpani = 0.6f;   // Standart taban canın %60'ı (Çevik ve kırılgan)
        hasarCarpani = 0.6f; // Standart saldırı hasarının %60'ı
    }
}