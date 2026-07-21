using UnityEngine;
using UnityEngine.XR.ARFoundation;

/// <summary>
/// Tempel di GameObject "AR Session" (yang punya komponen ARSession).
/// Tambahkan di SEMUA 9 scene planet.
/// </summary>
[RequireComponent(typeof(ARSession))]
public class PersistentARSession : MonoBehaviour
{
    private static PersistentARSession _instance;

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            // Nonaktifkan dulu SEBELUM Destroy, supaya tidak ada 2 AR Session/Camera
            // aktif bersamaan di frame yang sama (Destroy() baru efektif di akhir frame)
            gameObject.SetActive(false);
            Destroy(gameObject);
            return;
        }

        _instance = this;
        DontDestroyOnLoad(gameObject);
    }
}