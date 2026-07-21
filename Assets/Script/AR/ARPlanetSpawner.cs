using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;


public class ARPlanetSpawner : MonoBehaviour
{
    [Header("Prefab planet KHUSUS untuk scene ini")]
    [Tooltip("Contoh: di scene AR_Bumi isi dengan Prefab_Bumi, di scene AR_Mars isi dengan Prefab_Mars, dst.")]
    [SerializeField] private GameObject prefabPlanet;

    [Header("Referensi AR (opsional - kosongkan saja, akan dicari otomatis)")]
    [SerializeField] private ARPlaneManager planeManager;
    [SerializeField] private ARRaycastManager raycastManager;

    [Header("Opsional")]
    [Tooltip("Jarak minimum planet dari kamera dianggap valid (hindari planet nempel terlalu dekat)")]
    [SerializeField] private float jarakMinimumDariKamera = 0.1f;

    private readonly List<ARRaycastHit> hasilRaycast = new List<ARRaycastHit>();
    private GameObject planetTerpasang;

    private void Awake()
    {
        // Cari otomatis ke XR Origin yang sedang persist (dibuat di scene sebelumnya)
        if (raycastManager == null)
            raycastManager = FindObjectOfType<ARRaycastManager>();

        if (planeManager == null)
            planeManager = FindObjectOfType<ARPlaneManager>();
    }

    private void Start()
    {
        if (raycastManager == null || planeManager == null)
        {
            Debug.LogError("ARPlanetSpawner: ARRaycastManager/ARPlaneManager tidak ditemukan! " +
                            "Pastikan XR Origin (dengan PersistentXROrigin) sudah ada di scene sebelumnya.");
            return;
        }

        // PENTING: plane manager mungkin masih dalam kondisi "disabled" sisa dari scene
        // planet sebelumnya (dimatikan setelah planet ditempatkan). Aktifkan lagi
        // supaya deteksi plane bisa jalan untuk target planet yang baru.
        TogglePlaneDetection(true);

        // Bersihkan tracking lama supaya deteksi plane mulai fresh untuk planet baru ini
        ARSession session = FindObjectOfType<ARSession>();
        if (session != null)
            session.Reset();
    }

    private void Update()
    {
        if (planetTerpasang != null)
            return;

        if (raycastManager == null)
            return;

        Vector2? posisiTap = AmbilPosisiTap();
        if (posisiTap == null)
            return;

        if (raycastManager.Raycast(posisiTap.Value, hasilRaycast, TrackableType.PlaneWithinPolygon))
        {
            Pose pose = hasilRaycast[0].pose;
            TempatkanPlanet(pose);
        }
    }

    private void TempatkanPlanet(Pose pose)
    {
        if (prefabPlanet == null)
        {
            Debug.LogWarning("ARPlanetSpawner: prefabPlanet belum di-assign di Inspector untuk scene ini!");
            return;
        }

        planetTerpasang = Instantiate(prefabPlanet, pose.position, pose.rotation);
        TogglePlaneDetection(false);
    }

    private void TogglePlaneDetection(bool aktif)
    {
        if (planeManager == null)
            return;

        planeManager.enabled = aktif;

        foreach (var plane in planeManager.trackables)
        {
            plane.gameObject.SetActive(aktif);
        }
    }

    public void ResetPenempatan()
    {
        if (planetTerpasang != null)
        {
            Destroy(planetTerpasang);
            planetTerpasang = null;
        }

        TogglePlaneDetection(true);
    }

    private Vector2? AmbilPosisiTap()
    {
        if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began)
        {
            int fingerId = Input.GetTouch(0).fingerId;

            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject(fingerId))
                return null;

            return Input.GetTouch(0).position;
        }

#if UNITY_EDITOR
        if (Input.GetMouseButtonDown(0))
        {
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
                return null;

            return Input.mousePosition;
        }
#endif

        return null;
    }
}