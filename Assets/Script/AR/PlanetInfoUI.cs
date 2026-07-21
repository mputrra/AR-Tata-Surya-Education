using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Ditempel di GameObject Canvas/PanelInfoPlanet pada tiap scene AR.
/// Dipanggil oleh PlanetTapDetector setiap kali user tap sebuah planet.
///
/// CATATAN untuk skema 9 scene terpisah:
/// Karena tiap scene dimuat lewat SceneManager.LoadScene (bukan additive) dan
/// TIDAK memakai DontDestroyOnLoad, singleton "Instance" di bawah ini aman -
/// setiap scene baru otomatis mendapat instance PlanetInfoUI miliknya sendiri.
/// </summary>
public class PlanetInfoUI : MonoBehaviour
{
    public static PlanetInfoUI Instance;

    [Header("Referensi UI")]
    [SerializeField] private GameObject panelInfo;
    [Tooltip("Gambar informasi planet (infografis yang sudah memuat nama & deskripsi di dalam gambarnya)")]
    [SerializeField] private Image gambarPlanet;
    [SerializeField] private Button tombolRotasi;
    [SerializeField] private TMP_Text teksTombolRotasi;

    [Tooltip("Tombol zoom: klik untuk memperbesar planet, klik lagi untuk mengembalikan ukuran semula")]
    [SerializeField] private Button tombolZoom;
    [SerializeField] private TMP_Text teksTombolZoom;

    [Tooltip("Tombol toggle: klik untuk tutup panel, klik lagi untuk buka lagi (menampilkan planet yang sama)")]
    [SerializeField] private Button tombolToggleInfo;
    [Tooltip("Opsional, teks label di tombol toggle. Kalau kosong tidak masalah")]
    [SerializeField] private TMP_Text teksTombolToggleInfo;

    [Header("Audio")]
    [Tooltip("Drag AudioSource yang ada di Canvas ini (atau GameObject lain di scene)")]
    [SerializeField] private AudioSource audioSource;

    private PlanetRotator rotatorTerpilih;
    private PlanetZoom zoomTerpilih;
    private PlanetInfo infoTerakhir;
    private bool panelSedangTerbuka = false;

    private void Awake()
    {
        Instance = this;
        panelInfo.SetActive(false);
        panelSedangTerbuka = false;

        SembunyikanTombolAksi();

        if (tombolToggleInfo != null)
            tombolToggleInfo.onClick.AddListener(OnKlikTombolToggleInfo);

        UpdateTeksTombolToggleInfo();

        if (audioSource == null)
            Debug.LogWarning("PlanetInfoUI: audioSource belum di-assign, audio penjelasan tidak akan diputar.");
    }

    public void TampilkanInfo(PlanetInfo info, PlanetRotator rotator, PlanetZoom zoom)
    {
        infoTerakhir = info;
        rotatorTerpilih = rotator;
        zoomTerpilih = zoom;

        TampilkanTombolAksi();
        BukaPanel();

        tombolRotasi.onClick.RemoveAllListeners();
        tombolRotasi.onClick.AddListener(OnKlikTombolRotasi);

        if (tombolZoom != null)
        {
            tombolZoom.onClick.RemoveAllListeners();
            tombolZoom.onClick.AddListener(OnKlikTombolZoom);
        }

        UpdateTeksTombolZoom();
    }

    private void SembunyikanTombolAksi()
    {
        if (tombolRotasi != null)
            tombolRotasi.gameObject.SetActive(false);

        if (tombolZoom != null)
            tombolZoom.gameObject.SetActive(false);

        if (tombolToggleInfo != null)
            tombolToggleInfo.gameObject.SetActive(false);
    }

    private void TampilkanTombolAksi()
    {
        if (tombolRotasi != null)
            tombolRotasi.gameObject.SetActive(true);

        if (tombolZoom != null)
            tombolZoom.gameObject.SetActive(true);

        if (tombolToggleInfo != null)
            tombolToggleInfo.gameObject.SetActive(true);
    }

    private void BukaPanel()
    {
        if (infoTerakhir == null)
            return;

        panelInfo.SetActive(true);
        panelSedangTerbuka = true;

        if (gambarPlanet != null)
            gambarPlanet.sprite = infoTerakhir.gambarInformasiPlanet;

        PutarAudio(infoTerakhir.audioPenjelasan);

        UpdateTeksTombolRotasi();
        UpdateTeksTombolToggleInfo();
    }

    /// <summary>Dipanggil saat tombol toggle diklik: tutup kalau lagi terbuka, buka lagi kalau lagi tertutup.</summary>
    private void OnKlikTombolToggleInfo()
    {
        if (panelSedangTerbuka)
            TutupPanel();
        else
            BukaPanel();
    }

    private void UpdateTeksTombolToggleInfo()
    {
        if (teksTombolToggleInfo == null) return;
        teksTombolToggleInfo.text = panelSedangTerbuka ? "" : "";
    }

    private void PutarAudio(AudioClip clip)
    {
        if (audioSource == null)
            return;

        audioSource.Stop();

        if (clip != null)
        {
            audioSource.clip = clip;
            audioSource.Play();
        }
    }

    private void OnKlikTombolRotasi()
    {
        if (rotatorTerpilih == null) return;

        rotatorTerpilih.ToggleRotasi();
        UpdateTeksTombolRotasi();
    }

    private void UpdateTeksTombolRotasi()
    {
        if (rotatorTerpilih == null || teksTombolRotasi == null) return;
        teksTombolRotasi.text = rotatorTerpilih.IsBerotasi() ? "" : "";
    }

    private void OnKlikTombolZoom()
    {
        if (zoomTerpilih == null) return;

        zoomTerpilih.ToggleZoom();
        UpdateTeksTombolZoom();
    }

    private void UpdateTeksTombolZoom()
    {
        if (zoomTerpilih == null || teksTombolZoom == null) return;
        teksTombolZoom.text = zoomTerpilih.IsSedangZoom() ? "" : "";
    }

    public void TutupPanel()
    {
        panelInfo.SetActive(false);
        panelSedangTerbuka = false;

        if (audioSource != null)
            audioSource.Stop();

        UpdateTeksTombolToggleInfo();
    }
}