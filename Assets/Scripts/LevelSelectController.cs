using UnityEngine; // Mengimpor library Unity Engine
using UnityEngine.SceneManagement; // Mengimpor library manajemen scene
using UnityEngine.UI; // Mengimpor library UI

// Kelas LevelSelectController mengatur pemilihan level
public class LevelSelectController : MonoBehaviour
{
    [Header("Level Buttons")]
    public Button level2Button; // Tombol level 2
    public Button level3Button; // Tombol level 3

    // Dipanggil saat script mulai
    private void Start()
    {
        // Ambil data level yang sudah terbuka dari PlayerPrefs (default 1)
        int unlocked = PlayerPrefs.GetInt("LevelUnlocked", 1);

        // Atur tombol Level 2 (aktif jika unlocked >= 2)
        if (level2Button != null)
            level2Button.interactable = (unlocked >= 2);

        // Atur tombol Level 3 (aktif jika unlocked >= 3)
        if (level3Button != null)
            level3Button.interactable = (unlocked >= 3);
    }

    // Load Level 1
    public void LoadLevel1()
    {
        SceneManager.LoadScene("Level1");
    }

    // Load Level 2 (MainScene)
    public void LoadLevel2()
    {
        SceneManager.LoadScene("MainScene");
    }

    // Load Level 3
    public void LoadLevel3()
    {
        SceneManager.LoadScene("Level3");
    }

    // Kembali ke Main Menu
    public void BackToMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    // Untuk testing - reset semua progress (hapus save data)
    public void ResetProgress()
    {
        PlayerPrefs.DeleteAll(); // Hapus semua key
        PlayerPrefs.Save(); // Simpan perubahan
        Debug.Log("Progress reset! Restart game untuk melihat perubahan.");
        
        // Refresh UI (panggil Start lagi)
        Start();
    }
}
