using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Ditempel di GameObject "QuizManager" pada scene QuizScene.
/// Alur: TampilkanSoal() -> user klik jawaban -> OnJawabanDipilih() -> feedback -> soal berikutnya
/// atau ke Win Screen kalau soal sudah habis.
/// </summary>
public class QuizManager : MonoBehaviour
{
    [Header("Data Soal")]
    [SerializeField] private QuizQuestion[] daftarSoal;

    [Header("UI Soal")]
    [SerializeField] private TMP_Text teksPertanyaan;
    [SerializeField] private Button[] tombolJawaban;       // urutan harus konsisten dgn pilihanJawaban
    [SerializeField] private TMP_Text[] teksTombolJawaban; // teks di dalam tiap tombol

    [Header("UI Feedback Benar/Salah")]
    [SerializeField] private Image gambarFeedback;
    [SerializeField] private Sprite spriteBenar;
    [SerializeField] private Sprite spriteSalah;
    [SerializeField] private float durasiFeedback = 1f;

    [Header("Audio Feedback")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip soundBenar;
    [SerializeField] private AudioClip soundSalah;

    [Header("UI Skor & Progres")]
    [SerializeField] private TMP_Text teksSkor;
    [SerializeField] private TMP_Text teksNomorSoal;

    [Header("Win Screen")]
    [SerializeField] private GameObject panelKuis;
    [SerializeField] private GameObject panelWinScreen;
    [SerializeField] private TMP_Text teksSkorAkhir;
    [SerializeField] private TMP_Text teksSkorTerbaik;

    private int soalKe = 0;
    private int skor = 0;
    private bool bolehKlik = true;

    private void Start()
    {
        if (daftarSoal == null || daftarSoal.Length == 0)
        {
            Debug.LogError("Daftar soal masih kosong! Isi dulu di Inspector pada QuizManager.");
            return;
        }

        panelWinScreen.SetActive(false);
        panelKuis.SetActive(true);
        gambarFeedback.gameObject.SetActive(false);

        skor = 0;
        soalKe = 0;

        TampilkanSoal();
    }

    private void TampilkanSoal()
    {
        bolehKlik = true;
        gambarFeedback.gameObject.SetActive(false);

        QuizQuestion soal = daftarSoal[soalKe];
        teksPertanyaan.text = soal.pertanyaan;
        teksNomorSoal.text = $"Soal {soalKe + 1} / {daftarSoal.Length}";
        teksSkor.text = $"Skor: {skor}";

        for (int i = 0; i < tombolJawaban.Length; i++)
        {
            int index = i; // penting: disalin ke variabel lokal supaya tidak salah tangkap oleh closure

            teksTombolJawaban[i].text = i < soal.pilihanJawaban.Length ? soal.pilihanJawaban[i] : "";

            tombolJawaban[i].onClick.RemoveAllListeners();
            tombolJawaban[i].onClick.AddListener(() => OnJawabanDipilih(index));
        }
    }

    private void OnJawabanDipilih(int indexDipilih)
    {
        if (!bolehKlik) return; // cegah klik ganda / dobel skor
        bolehKlik = false;

        QuizQuestion soal = daftarSoal[soalKe];
        bool benar = indexDipilih == soal.indexJawabanBenar;

        gambarFeedback.gameObject.SetActive(true);

        if (benar)
        {
            skor++;
            gambarFeedback.sprite = spriteBenar;
            if (audioSource != null && soundBenar != null)
                audioSource.PlayOneShot(soundBenar);
        }
        else
        {
            gambarFeedback.sprite = spriteSalah;
            if (audioSource != null && soundSalah != null)
                audioSource.PlayOneShot(soundSalah);
        }

        teksSkor.text = $"Skor: {skor}";

        Invoke(nameof(LanjutSoalBerikutnya), durasiFeedback);
    }

    private void LanjutSoalBerikutnya()
    {
        soalKe++;

        if (soalKe >= daftarSoal.Length)
        {
            TampilkanWinScreen();
        }
        else
        {
            TampilkanSoal();
        }
    }

    private void TampilkanWinScreen()
    {
        panelKuis.SetActive(false);
        panelWinScreen.SetActive(true);

        ScoreManager.SaveScore(skor, daftarSoal.Length);

        teksSkorAkhir.text = $"Skor Kamu: {skor} / {daftarSoal.Length}";
        teksSkorTerbaik.text = $"Skor Terbaik: {ScoreManager.GetBestScore()} / {daftarSoal.Length}";
    }

    // Hubungkan ke tombol "Main Lagi" di Win Screen
    public void OnClickMainLagi()
    {
        skor = 0;
        soalKe = 0;
        panelWinScreen.SetActive(false);
        panelKuis.SetActive(true);
        TampilkanSoal();
    }

    // Hubungkan ke tombol "Kembali ke Menu" di Win Screen
    public void OnClickKembaliMenu()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("MenuUtama");
    }
}
