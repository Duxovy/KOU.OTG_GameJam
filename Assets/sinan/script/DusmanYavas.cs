using UnityEngine;

public class DusmanYavas : EnemyBase
{
    protected override void Start()
    {
        // Temel hızın %75'i olarak ayarla (Örn: 4 * 0.75 = 3)
        hareketHizi = hareketHizi * 0.75f;

        // Üst sınıftaki (EnemyBase) Start işlemlerini (can ve oyuncu bulma) çalıştır
        base.Start();
    }
}