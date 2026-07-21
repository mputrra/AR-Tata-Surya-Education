using UnityEngine;

/// <summary>
/// Tempel di root object tiap prefab planet (satu GameObject dengan PlanetInfo).
/// Klik tombol Rotasi sekali -> mulai berputar terus-menerus.
/// Klik lagi -> berhenti. Kecepatan diatur lewat field "Kecepatan Rotasi" di Inspector.
/// </summary>
public class PlanetRotator : MonoBehaviour
{
    [Header("Pengaturan Rotasi")]
    [Tooltip("Kecepatan rotasi dalam derajat per detik. Beda-beda tiap planet kalau mau.")]
    [SerializeField] private float kecepatanRotasi = 20f;

    [SerializeField] private Vector3 sumbuRotasi = Vector3.up;

    private bool sedangBerotasi = false;

    private void Update()
    {
        if (sedangBerotasi)
        {
            transform.Rotate(sumbuRotasi, kecepatanRotasi * Time.deltaTime, Space.Self);
        }
    }

    /// <summary>Panggil dari tombol UI "Rotasi" -> otomatis toggle antara jalan/berhenti.</summary>
    public void ToggleRotasi()
    {
        sedangBerotasi = !sedangBerotasi;
    }

    public void SetRotasi(bool aktif)
    {
        sedangBerotasi = aktif;
    }

    public bool IsBerotasi() => sedangBerotasi;

    /// <summary>Opsional: ubah kecepatan dari script lain, misalnya dari slider UI.</summary>
    public void SetKecepatan(float kecepatanBaru)
    {
        kecepatanRotasi = kecepatanBaru;
    }
}