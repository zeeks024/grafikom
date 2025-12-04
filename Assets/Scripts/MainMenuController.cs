using UnityEngine; // Mengimpor library Unity Engine
using UnityEngine.SceneManagement; // Mengimpor library manajemen scene

// Kelas MainMenuController mengatur logika di Main Menu
public class MainMenuController : MonoBehaviour
{
    [Header("Panel How To Play")]
    public GameObject howToPlayPanel;  // Referensi ke panel tutorial

    // Fungsi untuk memulai game (pindah ke scene LevelSelect)
    public void PlayGame()
    {
        SceneManager.LoadScene("LevelSelect"); // Load scene pemilihan level
    }

    // Fungsi untuk keluar dari game
    public void QuitGame()
    {
        Application.Quit(); // Keluar aplikasi
        Debug.Log("Game Closed"); // Log untuk editor
    }

    // Fungsi untuk menampilkan panel tutorial
    public void HowToPlay()
    {
        if (howToPlayPanel != null)
        {
            howToPlayPanel.SetActive(true); // Aktifkan panel
        }
    }

    // Fungsi untuk menutup panel tutorial
    public void CloseHowToPlay()
    {
        if (howToPlayPanel != null)
        {
            howToPlayPanel.SetActive(false); // Nonaktifkan panel
        }
    }
}
