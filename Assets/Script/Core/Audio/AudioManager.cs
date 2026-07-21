using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Tempel di GameObject root "AudioManager" HANYA di scene MainMenu.
/// GameObject ini akan otomatis persist (DontDestroyOnLoad) ke semua scene lain,
/// jadi tidak perlu ditaruh ulang di 9 scene AR.
///
/// Cara kerja backsound per scene:
/// - Isi "Daftar Backsound" di Inspector, satu baris = satu scene + 1 AudioClip.
/// - Kalau 2 scene beda tapi backsound-nya SAMA (misal MainMenu & Petunjuk pakai lagu
///   yang sama), isi AudioClip yang SAMA di kedua baris itu -> musik otomatis lanjut,
///   TIDAK restart dari awal saat pindah scene.
/// - Kalau AudioClip beda dari scene sebelumnya, musik baru otomatis diputar.
///
/// Tombol Mute/Unmute juga ditaruh di sini (jadi child dari GameObject ini),
/// supaya otomatis ikut persist dan tetap muncul di semua scene tanpa setup ulang.
/// </summary>
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [System.Serializable]
    public class SceneBacksound
    {
        [Tooltip("Nama scene PERSIS sama seperti di Build Settings, misal: 'MainMenu', 'AR_Bumi', 'Petunjuk'")]
        public string namaScene;

        [Tooltip("Backsound untuk scene ini. Isi AudioClip yang SAMA di beberapa baris kalau mau backsound lanjut tanpa restart")]
        public AudioClip backsound;
    }

    [Header("Daftar Backsound per Scene")]
    [SerializeField] private List<SceneBacksound> daftarBacksound;

    [Tooltip("Dipakai kalau nama scene yang aktif TIDAK ditemukan di Daftar Backsound di atas")]
    [SerializeField] private AudioClip backsoundDefault;

    [Header("Audio Source Musik")]
    [SerializeField] private AudioSource musicSource;

    [Header("Tombol Mute/Unmute")]
    [SerializeField] private Button tombolMute;
    [SerializeField] private Image iconTombolMute;
    [Tooltip("Icon yang tampil saat suara AKTIF (belum di-mute)")]
    [SerializeField] private Sprite spriteUnmute;
    [Tooltip("Icon yang tampil saat suara SEDANG di-mute")]
    [SerializeField] private Sprite spriteMute;

    private bool sedangMute = false;

    private void Awake()
    {
        // Cegah duplikat: kalau sudah ada AudioManager lain yang persist, hancurkan yang baru ini
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        if (tombolMute != null)
            tombolMute.onClick.AddListener(ToggleMute);

        UpdateIconMute();
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void Start()
    {
        // Mainkan backsound untuk scene yang aktif pertama kali (biasanya MainMenu)
        MainkanBacksoundUntukScene(SceneManager.GetActiveScene().name);
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        MainkanBacksoundUntukScene(scene.name);
    }

    private void MainkanBacksoundUntukScene(string namaScene)
    {
        AudioClip clipBaru = CariBacksound(namaScene);

        if (clipBaru == null)
        {
            if (backsoundDefault != null)
            {
                Debug.Log($"AudioManager: scene '{namaScene}' tidak terdaftar di Daftar Backsound, memakai Backsound Default.");
                clipBaru = backsoundDefault;
            }
            else
            {
                Debug.LogWarning($"AudioManager: tidak ada backsound untuk scene '{namaScene}' dan Backsound Default juga belum diisi.");
                musicSource.Stop();
                musicSource.clip = null;
                return;
            }
        }

        // Kalau clip yang mau diputar SAMA dengan yang sedang jalan, lanjutkan saja - jangan restart
        if (musicSource.clip == clipBaru && musicSource.isPlaying)
            return;

        musicSource.clip = clipBaru;
        musicSource.loop = true;
        musicSource.Play();
    }

    private AudioClip CariBacksound(string namaScene)
    {
        foreach (var item in daftarBacksound)
        {
            if (item.namaScene == namaScene)
                return item.backsound;
        }
        return null;
    }

    public void ToggleMute()
    {
        sedangMute = !sedangMute;
        musicSource.mute = sedangMute;
        UpdateIconMute();
    }

    private void UpdateIconMute()
    {
        if (iconTombolMute == null) return;
        iconTombolMute.sprite = sedangMute ? spriteMute : spriteUnmute;
    }
}