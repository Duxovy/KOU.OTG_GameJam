using UnityEngine;
using UnityEngine.UI;

public class DusmanCanBari : MonoBehaviour
{
    [Header("UI Bileşenleri")]
    public Slider canSlider;
    public Image dolguGorseli; // Slider içindeki Fill objesi

    [Header("Görünüm Ayarları")]
    public bool tamCandaGizle = true;   // Can %100 iken barı gizler, hasar alınca açar
    public float gecisHizi = 10f;       // Barın azalma yumuşaklığı
    public Color tamCanRengi = Color.green;
    public Color ortaCanRengi = Color.yellow;
    public Color dusukCanRengi = Color.red;

    private KarakterBase karakter;
    private float baslangicScaleX;

    void Awake()
    {
        // Üst objedeki KarakterBase (EnemyBase) bileşenini otomatik bul
        karakter = GetComponentInParent<KarakterBase>();
        baslangicScaleX = Mathf.Abs(transform.localScale.x);

        if (canSlider != null)
        {
            canSlider.minValue = 0f;
            canSlider.maxValue = 1f;
            canSlider.value = 1f;
        }
    }

    void LateUpdate()
    {
        if (karakter == null || canSlider == null || karakter.MaksimumCan <= 0f) return;

        // 1. Can oranını (0 ile 1 arası) hesapla
        float hedefOran = Mathf.Clamp01(karakter.MevcutCan / karakter.MaksimumCan);

        // 2. Tam canda gizleme seçeneği aktifse barı aç/kapat
        if (tamCandaGizle)
        {
            bool gorunurOlsun = hedefOran < 0.99f && hedefOran > 0f;
            if (canSlider.gameObject.activeSelf != gorunurOlsun)
            {
                canSlider.gameObject.SetActive(gorunurOlsun);
            }
        }

        // 3. Bar doluluğunu yumuşak şekilde güncelle
        canSlider.value = Mathf.Lerp(canSlider.value, hedefOran, Time.deltaTime * gecisHizi);

        // 4. Can oranına göre rengi yeşilden sarıya ve kırmızıya geçir
        if (dolguGorseli != null)
        {
            if (hedefOran > 0.5f)
                dolguGorseli.color = Color.Lerp(ortaCanRengi, tamCanRengi, (hedefOran - 0.5f) * 2f);
            else
                dolguGorseli.color = Color.Lerp(dusukCanRengi, ortaCanRengi, hedefOran * 2f);
        }

        // 5. Düşman sağa-sola döndüğünde (Scale X eksi olduğunda) barın ters dönmesini engelle
        if (transform.parent != null)
        {
            float ebeveynYonX = Mathf.Sign(transform.parent.localScale.x);
            transform.localScale = new Vector3(
                ebeveynYonX * baslangicScaleX,
                transform.localScale.y,
                transform.localScale.z
            );
        }
    }
}