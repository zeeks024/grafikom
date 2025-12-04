using UnityEngine; // Mengimpor library Unity Engine
using UnityEngine.UI; // Mengimpor library UI standar
using UnityEngine.SceneManagement; // Mengimpor library manajemen scene
using TMPro; // Mengimpor library TextMeshPro

// Kelas ResultUIController mengatur tampilan hasil akhir misi
public class ResultUIController : MonoBehaviour
{
    [Header("Root & Title")]
    public GameObject panelRoot;           // Panel utama hasil
    public TMP_Text   titleText;           // Teks judul (Berhasil/Gagal)

    [Header("Stars")]
    public Image star1;                    // Gambar bintang 1
    public Image star2;                    // Gambar bintang 2
    public Image star3;                    // Gambar bintang 3
    [Range(0f,1f)] public float dimStarAlpha = 0.25f; // Transparansi bintang mati

    [Header("Score")]
    public TMP_Text scoreLabelText;        // Label skor
    public TMP_Text scoreValueText;        // Nilai skor

    [Header("Stats Values")]
    public TMP_Text vPaketTerkirim;        // Teks statistik paket terkirim
    public TMP_Text vDesaTerbantu;         // Teks statistik desa terbantu
    public TMP_Text vWaktuTerpakai;        // Teks statistik waktu
    public TMP_Text vPaketCocok;           // Teks statistik paket cocok
    public TMP_Text vPaketSalah;           // Teks statistik paket salah
    public TMP_Text vPerfectVillages;      // Teks statistik desa sempurna

    [Header("Buttons")]
    public Button btnRetry;                // Tombol ulang
    public Button btnClose;                // Tombol tutup/menu

    // Dipanggil saat script dimuat
    void Awake()
    {
        if (panelRoot) panelRoot.SetActive(false); // Sembunyikan panel di awal
        WireButtons(); // Pasang listener tombol
    }

    // Menghubungkan fungsi ke tombol
    void WireButtons()
    {
        if (btnRetry)
        {
            btnRetry.onClick.RemoveAllListeners();
            btnRetry.onClick.AddListener(OnClickRetry);
        }
        if (btnClose)
        {
            btnClose.onClick.RemoveAllListeners();
            btnClose.onClick.AddListener(OnClickClose);
        }
    }

    /// <summary>
    /// Tampilkan hasil misi dengan semua parameter dari GameManager
    /// </summary>
    public void ShowResult(
        bool success,
        int totalDelivered,
        int villagesHelped,
        int totalVillages,
        float timeUsed,
        int matchedStrict,
        int wrongPackages,
        int perfectVillages,
        int finalScore,
        int stars
    )
    {
        if (!panelRoot) return;
        panelRoot.SetActive(true); // Tampilkan panel

        // Set judul
        if (titleText) titleText.text = success ? "Misi Berhasil" : "Misi Selesai";

        // Set skor
        if (scoreValueText) scoreValueText.text = finalScore.ToString();

        // Set bintang
        SetStars(stars);

        // Hitung total paket aktual (benar + salah)
        int actualTotalDelivered = matchedStrict + wrongPackages;

        // Isi statistik ke UI
        if (vPaketTerkirim)   vPaketTerkirim.text    = actualTotalDelivered.ToString();
        if (vDesaTerbantu)    vDesaTerbantu.text     = $"{villagesHelped}/{Mathf.Max(1,totalVillages)}";
        if (vWaktuTerpakai)   vWaktuTerpakai.text    = FormatTime(timeUsed);
        if (vPaketCocok)      vPaketCocok.text       = matchedStrict.ToString();
        if (vPaketSalah)      vPaketSalah.text       = wrongPackages.ToString();
        if (vPerfectVillages) vPerfectVillages.text  = perfectVillages.ToString();
    }

    // Mengatur tampilan bintang (nyala/mati)
    void SetStars(int count)
    {
        SetStar(star1, count >= 1);
        SetStar(star2, count >= 2);
        SetStar(star3, count >= 3);
    }

    // Helper untuk mengatur satu bintang
    void SetStar(Image img, bool on)
    {
        if (!img) return;
        var c = img.color;
        c.a = on ? 1f : dimStarAlpha; // Ubah alpha channel
        img.color = c;
    }

    // Helper format waktu (detik -> MM:SS)
    string FormatTime(float t)
    {
        int m = Mathf.FloorToInt(t / 60f);
        int s = Mathf.FloorToInt(t % 60f);
        return $"{m:00}:{s:00}";
    }

    // Fungsi tombol Retry
    public void OnClickRetry()
    {
        var gm = GameManager.Instance;
        if (gm)
        {
            panelRoot.SetActive(false);
            gm.StartMission(); // Restart misi
        }
    }

    // Fungsi tombol Close (kembali ke Main Menu)
    public void OnClickClose()
    {
        panelRoot.SetActive(false);
        SceneManager.LoadScene("MainMenu"); // Load scene menu
    }
}
