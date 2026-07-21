using UnityEngine;

/// <summary>
/// Tempel di root object tiap prefab planet (satu GameObject dengan PlanetInfo & PlanetRotator).
/// Klik tombol Zoom sekali -> planet membesar (zoom in).
/// Klik lagi -> planet kembali ke ukuran semula (zoom out).
/// Perubahan ukuran dianimasikan halus, bukan langsung loncat.
/// </summary>
public class PlanetZoom : MonoBehaviour
{
    [Header("Pengaturan Zoom")]
    [Tooltip("Kelipatan ukuran saat di-zoom. 1.5 = 150% dari ukuran semula")]
    [SerializeField] private float faktorZoom = 1.5f;

    [Tooltip("Kecepatan animasi transisi zoom (semakin besar semakin cepat)")]
    [SerializeField] private float kecepatanZoom = 4f;

    private Vector3 skalaAsli;
    private Vector3 skalaTarget;
    private bool sedangZoom = false;

    private void Awake()
    {
        skalaAsli = transform.localScale;
        skalaTarget = skalaAsli;
    }

    private void Update()
    {
        // Gerakkan skala secara halus menuju target (zoom in / zoom out)
        if (transform.localScale != skalaTarget)
        {
            transform.localScale = Vector3.Lerp(transform.localScale, skalaTarget, Time.deltaTime * kecepatanZoom);

            // Snap kalau sudah sangat dekat, supaya tidak mengambang selamanya
            if (Vector3.Distance(transform.localScale, skalaTarget) < 0.001f)
                transform.localScale = skalaTarget;
        }
    }

    /// <summary>Panggil dari tombol UI "Zoom" -> otomatis toggle antara membesar/mengecil.</summary>
    public void ToggleZoom()
    {
        sedangZoom = !sedangZoom;
        skalaTarget = sedangZoom ? skalaAsli * faktorZoom : skalaAsli;
    }

    public bool IsSedangZoom() => sedangZoom;
}