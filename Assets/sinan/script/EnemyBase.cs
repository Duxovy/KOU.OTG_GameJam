using UnityEngine;

public class EnemyBase : MonoBehaviour
{
    [Header("Temel Özellikler")]
    public float hareketHizi = 4f;
    public float maksimumCan = 100f;
    public float takipMenzili = 10f;
    public float durmaMesafesi = 1.2f;

    protected float mevcutCan;
    protected Transform oyuncu;
    protected Rigidbody2D rb;

    protected virtual void Start()
    {
        mevcutCan = maksimumCan;
        rb = GetComponent<Rigidbody2D>();

        // Sahnedeki "Player" etiketine (Tag) sahip objeyi otomatik bulur
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            oyuncu = playerObj.transform;
        }
    }

    protected virtual void FixedUpdate()
    {
        if (oyuncu == null) return;

        float mesafe = Vector2.Distance(transform.position, oyuncu.position);

        if (mesafe <= takipMenzili && mesafe > durmaMesafesi)
        {
            HareketEt();
        }
        else
        {
            Dur();
        }
    }

    // Alt sınıfların (miras alanların) değiştirebilmesi için 'virtual' tanımlıyoruz
    protected virtual void HareketEt()
    {
        Vector2 yon = (oyuncu.position - transform.position).normalized;
        rb.linearVelocity = new Vector2(yon.x * hareketHizi, rb.linearVelocity.y);

        // Düşmanın yüzünü oyuncuya dönmesi
        if (yon.x > 0)
            transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
        else if (yon.x < 0)
            transform.localScale = new Vector3(-Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
        Debug.Log($"Inspector Hızı: {hareketHizi} | Uygulanan X Hızı: {rb.linearVelocity.x}");
    }

    protected virtual void Dur()
    {
        rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
    }

    public virtual void HasarAl(float miktar)
    {
        mevcutCan -= miktar;
        if (mevcutCan <= 0)
        {
            Ol();
        }
    }

    protected virtual void Ol()
    {
        Destroy(gameObject);
    }
}