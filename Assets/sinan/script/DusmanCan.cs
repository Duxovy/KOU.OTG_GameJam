using UnityEngine;

public class EnemyBase : MonoBehaviour
{
    public float maksimumCan = 100f;
    private float mevcutCan;

    void Start()
    {
        mevcutCan = maksimumCan;
    }

    public void HasarAl(float miktar)
    {
        mevcutCan -= miktar;
        Debug.Log(gameObject.name + " hasar aldı! Kalan can: " + mevcutCan);

        if (mevcutCan <= 0)
        {
            Destroy(gameObject);
        }
    }
}