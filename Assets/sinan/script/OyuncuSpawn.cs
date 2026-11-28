using UnityEngine;

public class OyuncuSpawn : MonoBehaviour
{
    private Vector2 sonSpawnNoktasi;
    private KarakterBase karakterBase;
    private Rigidbody2D rb;
    private KarakterSwitchSistemi switchSistemi;

    void Awake()
    {
        karakterBase = GetComponent<KarakterBase>();
        rb = GetComponent<Rigidbody2D>();
        switchSistemi = GetComponent<KarakterSwitchSistemi>();
    }

    void Start()
    {
        // Bölüm başladığında karakterin ilk konumu otomatik başlangıç spawn noktası olur
        sonSpawnNoktasi = transform.position;
    }

    public void SpawnNoktasiGuncelle(Vector2 yeniKonum)
    {
        sonSpawnNoktasi = yeniKonum;
    }

    public void YenidenDog()
    {
        // 1. Switch ile bir düşman kontrol ediliyorsa önce ana karaktere dön
        if (switchSistemi != null)
        {
            switchSistemi.AnaKaraktereDon();
        }

        // 2. Düşüş hızını ve ivmeyi sıfırla
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
        }

        // 3. Son kaydedilen spawn noktasına ışınla
        transform.position = sonSpawnNoktasi;

        // 4. Canı ve can barını tamamen yenile
        if (karakterBase != null)
        {
            karakterBase.CanDegerleriniHesapla();
        }
    }
}