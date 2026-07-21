using UnityEngine;

/// <summary>
/// Static class (bukan MonoBehaviour) untuk menyimpan & membaca skor kuis
/// menggunakan PlayerPrefs. Bisa dipanggil dari mana saja: ScoreManager.SaveScore(...)
/// </summary>
public static class ScoreManager
{
    private const string KEY_LAST_SCORE = "QuizLastScore";
    private const string KEY_BEST_SCORE = "QuizBestScore";
    private const string KEY_TOTAL_SOAL = "QuizTotalSoal";

    public static void SaveScore(int skor, int totalSoal)
    {
        PlayerPrefs.SetInt(KEY_LAST_SCORE, skor);
        PlayerPrefs.SetInt(KEY_TOTAL_SOAL, totalSoal);

        int skorTerbaik = PlayerPrefs.GetInt(KEY_BEST_SCORE, 0);
        if (skor > skorTerbaik)
        {
            PlayerPrefs.SetInt(KEY_BEST_SCORE, skor);
        }

        PlayerPrefs.Save();
    }

    public static int GetLastScore() => PlayerPrefs.GetInt(KEY_LAST_SCORE, 0);
    public static int GetBestScore() => PlayerPrefs.GetInt(KEY_BEST_SCORE, 0);
    public static int GetTotalSoal() => PlayerPrefs.GetInt(KEY_TOTAL_SOAL, 0);

    public static void ResetScore()
    {
        PlayerPrefs.DeleteKey(KEY_LAST_SCORE);
        PlayerPrefs.DeleteKey(KEY_BEST_SCORE);
        PlayerPrefs.DeleteKey(KEY_TOTAL_SOAL);
        PlayerPrefs.Save();
    }
}
