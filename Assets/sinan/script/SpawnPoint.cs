using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class SpawnPoint : MonoBehaviour
{
    [Header("Görsel Geri Bildirim (İsteğe Bağlı)")]
    public SpriteRenderer bayrakGorseli;
    public Color aktifRenk = Color.green;

    private bool aktifMi = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!aktifMi && other.CompareTag("Player"))
        {
            OyuncuSpawn oyuncuSpawn = other.GetComponent<OyuncuSpawn>();
            if (oyuncuSpawn != null)
            {
                oyuncuSpawn.SpawnNoktasiGuncelle(transform.position);
                aktifMi = true;

                if (bayrakGorseli != null)
                {
                    bayrakGorseli.color = aktifRenk;
                }
            }
        }
    }
}