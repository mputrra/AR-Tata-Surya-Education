using UnityEngine;

/// <summary>
/// Tempel di root object tiap prefab planet (misal: Prefab_Bumi, Prefab_Mars, dst).
/// Prefab planet WAJIB punya Collider (misalnya SphereCollider) agar bisa di-tap.
/// </summary>
public class PlanetInfo : MonoBehaviour
{
    [Header("Data Planet")]
    [Tooltip("Gambar infografis planet (sudah memuat nama & penjelasan di dalam gambar), ditampilkan di panel info saat planet di-tap")]
    public Sprite gambarInformasiPlanet;

    [Header("Audio Penjelasan")]
    [Tooltip("Audio narasi penjelasan planet, diputar otomatis saat panel info dibuka")]
    public AudioClip audioPenjelasan;
}