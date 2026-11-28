using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class OyuncuSaldiri : MonoBehaviour
{
    [Header("Saldýrý Ayarlarý")]
    [SerializeField] private Collider2D saldiriAlani;
    [SerializeField] private float hasarMiktari = 25f;
    [SerializeField] private float saldiriBeklemeSuresi = 0.25f;
    [SerializeField] private LayerMask dusmanKatmani = ~0;

    [Header("New Input System (Opsiyonel)")]
    [SerializeField] private InputActionReference attackAction;

    private float sonrakiSaldiriZamani;
    private readonly List<Collider2D> vurulanColliderlar = new List<Collider2D>();
    private readonly HashSet<GameObject> hasarVerilenler = new HashSet<GameObject>();

    private void OnEnable()
    {
        attackAction?.action.Enable();
    }

    private void OnDisable()
    {
        attackAction?.action.Disable();
    }

    private void Update()
    {
        if (Time.time < sonrakiSaldiriZamani) return;

        // InputAction atanmýþsa onu, atanmamýþsa doðrudan fare sol týkýný okur
        bool solTikBasildi = attackAction != null
            ? attackAction.action.WasPressedThisFrame()
            : Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;

        if (solTikBasildi)
        {
            Saldir();
            sonrakiSaldiriZamani = Time.time + saldiriBeklemeSuresi;
        }
    }

    private void Saldir()
    {
        if (saldiriAlani == null)
        {
            Debug.LogWarning("Saldýrý alaný (Collider2D) atanmamýþ!");
            return;
        }

        // Sadece fiziksel düþman collider'larýný tara (düþmanlarýn trigger alanlarýný yoksay)
        ContactFilter2D filtre = new ContactFilter2D
        {
            useLayerMask = true,
            layerMask = dusmanKatmani,
            useTriggers = false
        };

        vurulanColliderlar.Clear();
        hasarVerilenler.Clear();

        saldiriAlani.Overlap(filtre, vurulanColliderlar);

        foreach (Collider2D col in vurulanColliderlar)
        {
            // Ayný düþmanda birden fazla collider varsa tek týkta yalnýzca bir kez hasar ver
            EnemyBase enemyBase = col.GetComponentInParent<EnemyBase>();
            if (enemyBase != null)
            {
                if (hasarVerilenler.Add(enemyBase.gameObject))
                {
                    enemyBase.HasarAl(hasarMiktari);
                }
                continue;
            }

            DusmanCan dusmanCan = col.GetComponentInParent<DusmanCan>();
            if (dusmanCan != null && hasarVerilenler.Add(dusmanCan.gameObject))
            {
                dusmanCan.HasarAl(hasarMiktari);
            }
        }
    }
}