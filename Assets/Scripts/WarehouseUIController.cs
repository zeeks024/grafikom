using UnityEngine; // Mengimpor library Unity Engine
using UnityEngine.UI; // Mengimpor library UI standar
using TMPro; // Mengimpor library TextMeshPro

// Kelas WarehouseUIController mengatur UI saat pemain berada di gudang
public class WarehouseUIController : MonoBehaviour
{
    // Singleton pattern
    public static WarehouseUIController Instance { get; private set; }

    [Header("Root")]
    [Tooltip("Panel utama gudang (WarehousePanel)")]
    public GameObject panelRoot; // Panel utama

    [Header("Title & Message")]
    public TMP_Text titleText;           // Teks judul
    public TMP_Text messageText;         // Teks pesan error/info

    [Header("Stepper A")]
    public Button minusAButton;          // Tombol kurangi A
    public TMP_Text countAText;          // Teks jumlah A
    public Button plusAButton;           // Tombol tambah A

    [Header("Stepper B")]
    public Button minusBButton;          // Tombol kurangi B
    public TMP_Text countBText;          // Teks jumlah B
    public Button plusBButton;           // Tombol tambah B

    [Header("Stepper C")]
    public Button minusCButton;          // Tombol kurangi C
    public TMP_Text countCText;          // Teks jumlah C
    public Button plusCButton;           // Tombol tambah C

    [Header("Capacity")]
    public TMP_Text capacityText;        // Teks kapasitas (misal: "3/10")
    public Slider capacitySlider;        // Slider kapasitas

    [Header("Actions")]
    public Button okButton;              // Tombol konfirmasi muat

    // --- State internal
    int a, b, c; // Jumlah paket yang akan dimuat
    // Kapasitas maksimal dari GameManager
    int Max => GameManager.Instance ? GameManager.Instance.maxCapacity : 10;

    // Dipanggil saat script dimuat
    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        if (panelRoot) panelRoot.SetActive(false); // Sembunyikan panel di awal
    }

    // =====================================================================
    //  PUBLIC API
    // =====================================================================
    // Menampilkan panel gudang
    public void ShowPanel()
    {
        if (!panelRoot) return;
        panelRoot.SetActive(true); // Tampilkan panel

        if (titleText) titleText.text = "Atur Paket";
        if (capacitySlider)
        {
            capacitySlider.interactable = false;
            capacitySlider.minValue = 0;
            capacitySlider.maxValue = Max;
        }

        // Reset jumlah ke 0 (bisa diubah jika ingin load stok lama)
        a = b = c = 0;

        WireButtons(); // Pasang listener
        UpdateUI(); // Update tampilan
    }

    // Menyembunyikan panel
    public void HidePanel()
    {
        if (panelRoot) panelRoot.SetActive(false);
    }

    // =====================================================================
    //  UI Handlers
    // =====================================================================
    // Menghubungkan fungsi ke tombol
    void WireButtons()
    {
        // Bersihkan listener lama
        minusAButton?.onClick.RemoveAllListeners();
        plusAButton?.onClick.RemoveAllListeners();
        minusBButton?.onClick.RemoveAllListeners();
        plusBButton?.onClick.RemoveAllListeners();
        minusCButton?.onClick.RemoveAllListeners();
        plusCButton?.onClick.RemoveAllListeners();
        okButton?.onClick.RemoveAllListeners();

        // Pasang listener baru
        minusAButton?.onClick.AddListener(() => Change(ref a, -1));
        plusAButton?.onClick.AddListener(() => Change(ref a, +1));
        minusBButton?.onClick.AddListener(() => Change(ref b, -1));
        plusBButton?.onClick.AddListener(() => Change(ref b, +1));
        minusCButton?.onClick.AddListener(() => Change(ref c, -1));
        plusCButton?.onClick.AddListener(() => Change(ref c, +1));
        okButton?.onClick.AddListener(OnClickConfirmLoad);
    }

    // Mengubah jumlah paket
    void Change(ref int value, int delta)
    {
        int total = a + b + c;

        // Cegah over-capacity saat menambah
        if (delta > 0 && total >= Max)
        {
            Ping("Kapasitas penuh.");
            return;
        }

        // Terapkan perubahan
        value = Mathf.Clamp(value + delta, 0, Max);
        UpdateUI();
    }

    // Memperbarui tampilan UI
    void UpdateUI()
    {
        // Update angka jumlah paket
        if (countAText) countAText.text = a.ToString();
        if (countBText) countBText.text = b.ToString();
        if (countCText) countCText.text = c.ToString();

        // Update kapasitas
        int total = a + b + c;
        if (capacityText)  capacityText.text = $"{total}/{Max}";
        if (capacitySlider) capacitySlider.value = total;

        // Atur interaksi tombol plus/minus
        bool canPlus = total < Max;
        if (plusAButton) plusAButton.interactable = canPlus;
        if (plusBButton) plusBButton.interactable = canPlus;
        if (plusCButton) plusCButton.interactable = canPlus;

        if (minusAButton) minusAButton.interactable = a > 0;
        if (minusBButton) minusBButton.interactable = b > 0;
        if (minusCButton) minusCButton.interactable = c > 0;
    }

    // Menampilkan pesan sementara
    void Ping(string msg)
    {
        if (!messageText) return;
        messageText.text = msg;
        CancelInvoke(nameof(ClearMsg));
        Invoke(nameof(ClearMsg), 1.5f);
    }
    void ClearMsg()
    {
        if (messageText) messageText.text = "";
    }

    // Fungsi tombol OK (Konfirmasi Muat)
    void OnClickConfirmLoad()
    {
        var gm = GameManager.Instance;
        if (!gm)
        {
            Ping("GameManager tidak ditemukan.");
            return;
        }

        // Panggil fungsi load di GameManager
        bool ok = gm.TryLoadPackages(a, b, c);
        if (ok) HidePanel(); // Tutup panel jika sukses
        else    Ping("Gagal memuat. Periksa kapasitas.");
    }
}
    