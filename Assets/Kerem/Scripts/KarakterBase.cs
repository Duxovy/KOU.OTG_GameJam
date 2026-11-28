using System;
using UnityEngine;
using UnityEngine.UI;

public class KarakterBase : MonoBehaviour
{
    [Header("Can Sistemi")]
    public float temelCan = 100f;
    public float canCarpani = 1f;
    public Slider canBariSlider;

    protected float maksimumCan;
    protected float mevcutCan;

    public float MevcutCan => mevcutCan;
    public float MaksimumCan => maksimumCan;
    public bool OluMu => mevcutCan <= 0f;

    public event Action<float, float> OnCanDegisti;
    public event Action<float> OnHasarAldi;
    public event Action OnOlum;

    protected virtual void Awake()
    {
        CanDegerleriniHesapla();
    }

    public void CanDegerleriniHesapla()
    {
        maksimumCan = temelCan * canCarpani;
        mevcutCan = maksimumCan;
        CanBariniGuncelle();
    }

    public virtual void HasarAl(float miktar)
    {
        if (OluMu || miktar <= 0f) return;

        mevcutCan = Mathf.Clamp(mevcutCan - miktar, 0f, maksimumCan);
        CanBariniGuncelle();

        OnHasarAldi?.Invoke(miktar);
        Debug.Log($"{gameObject.name} {miktar} hasar aldý! Kalan can: {mevcutCan}/{maksimumCan}");

        if (mevcutCan <= 0f)
        {
            Ol();
        }
    }

    protected virtual void Ol()
    {
        OnOlum?.Invoke();
        Debug.Log($"{gameObject.name} öldü!");
        Destroy(gameObject);
    }

    private void CanBariniGuncelle()
    {
        if (canBariSlider != null)
        {
            canBariSlider.maxValue = maksimumCan;
            canBariSlider.value = mevcutCan;
        }

        OnCanDegisti?.Invoke(mevcutCan, maksimumCan);
    }
}