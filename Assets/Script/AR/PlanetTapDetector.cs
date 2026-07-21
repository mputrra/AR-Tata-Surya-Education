using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// Tempel di GameObject kosong (misal "TapDetector") pada tiap scene AR.
/// Melempar raycast dari kamera AR ke titik tap, lalu cek apakah kena planet.
/// </summary>
public class PlanetTapDetector : MonoBehaviour
{
    [Tooltip("Drag AR Camera (child dari XR Origin) ke sini. Kalau dikosongkan, otomatis pakai Camera.main")]
    [SerializeField] private Camera arCamera;

    private void Awake()
    {
        if (arCamera == null)
            arCamera = Camera.main;
    }

    private void Update()
    {
        if (arCamera == null)
            return;

        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);

            if (touch.phase == TouchPhase.Began)
            {
                // Supaya tap ke tombol UI tidak ikut mendeteksi planet di belakangnya
                if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject(touch.fingerId))
                    return;

                DeteksiTap(touch.position);
            }
        }
        else if (Input.GetMouseButtonDown(0)) // supaya bisa ditest pakai mouse di dalam Editor
        {
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
                return;

            DeteksiTap(Input.mousePosition);
        }
    }

    private void DeteksiTap(Vector2 posisiLayar)
    {
        Ray ray = arCamera.ScreenPointToRay(posisiLayar);

        if (Physics.Raycast(ray, out RaycastHit hit, 100f))
        {
            PlanetInfo info = hit.collider.GetComponentInParent<PlanetInfo>();
            PlanetRotator rotator = hit.collider.GetComponentInParent<PlanetRotator>();
            PlanetZoom zoom = hit.collider.GetComponentInParent<PlanetZoom>();

            if (info != null && PlanetInfoUI.Instance != null)
            {
                PlanetInfoUI.Instance.TampilkanInfo(info, rotator, zoom);
            }
        }
    }
}