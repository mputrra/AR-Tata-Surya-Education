using UnityEngine;

/// <summary>
/// Tempel di GameObject "XR Origin". Tambahkan di SEMUA 9 scene planet.
/// PENTING: ARPlanetSpawner TIDAK BOLEH lagi menempel di GameObject ini
/// (pindahkan ke GameObject baru "PlanetSpawnerData", lihat ARPlanetSpawner.cs yang sudah direvisi).
/// </summary>
public class PersistentXROrigin : MonoBehaviour
{
    private static PersistentXROrigin _instance;

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            gameObject.SetActive(false);
            Destroy(gameObject);
            return;
        }

        _instance = this;
        DontDestroyOnLoad(gameObject);
    }
}