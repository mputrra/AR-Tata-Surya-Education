using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    // Pindah scene berdasarkan nama
    public void LoadScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    // Pindah scene berdasarkan Build Index
    public void LoadScene(int sceneIndex)
    {
        SceneManager.LoadScene(sceneIndex);
    }

    // Restart scene yang sedang aktif
    public void ReloadScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // Keluar aplikasi
    public void ExitGame()
    {
        Debug.Log("Keluar dari aplikasi...");

#if UNITY_EDITOR
        // Jika dijalankan di Unity Editor
        UnityEditor.EditorApplication.isPlaying = false;
#else
        // Jika dijalankan di Android/Windows Build
        Application.Quit();
#endif
    }
}