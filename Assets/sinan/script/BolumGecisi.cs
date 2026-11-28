using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Collider2D))]
public class BolumGecisi : MonoBehaviour
{
    [Header("Geçiş Türü")]
    public bool yeniSahneYukle = true;

    [Header("Yeni Sahne Ayarı (yeniSahneYukle açık ise)")]
    public string sonrakiSahneAdi;

    [Header("Aynı Sahne İçi Geçiş (yeniSahneYukle kapalı ise)")]
    public Transform yeniBolumBaslangicNoktasi;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        if (yeniSahneYukle)
        {
            SceneManager.LoadScene(sonrakiSahneAdi);
        }
        else if (yeniBolumBaslangicNoktasi != null)
        {
            other.transform.position = yeniBolumBaslangicNoktasi.position;

            OyuncuSpawn oyuncuSpawn = other.GetComponent<OyuncuSpawn>();
            if (oyuncuSpawn != null)
            {
                oyuncuSpawn.SpawnNoktasiGuncelle(yeniBolumBaslangicNoktasi.position);
            }
        }
    }
}