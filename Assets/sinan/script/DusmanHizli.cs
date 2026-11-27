using UnityEngine;

public class DusmanHizli : EnemyBase
{
    protected override void Start()
    {
        // Temel hızın %125'i olarak ayarla (Örn: 4 * 1.25 = 5)
        hareketHizi = hareketHizi * 1.25f;

        base.Start();
    }
}