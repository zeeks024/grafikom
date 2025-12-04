using UnityEngine; // Mengimpor library Unity Engine
using UnityEngine.UI; // Mengimpor library UI standar
using TMPro; // Mengimpor library TextMeshPro

// Kelas VillageUIController mengatur UI saat pemain berada di desa
public class VillageUIController : MonoBehaviour
{
    // Singleton pattern
    public static VillageUIController Instance { get; private set; }

    [Header("Root")]
    [Tooltip("Panel utama Village (aktif saat di desa).")]
    public GameObject panelRoot;                // Panel utama

    [Header("Header")]
    public TMP_Text villageNameText;            // Teks nama desa

    [Header("Kebutuhan Desa")]
    public Slider   needSlider;                 // Slider progres kebutuhan
    public TMP_Text typeProgressText;           // Teks progres (misal: "Tipe Family : 3/10")

    [Header("Chip Stok di Truk")]
    public TMP_Text stockAText;                 // Teks stok A di truk
    public TMP_Text stockBText;                 // Teks stok B di truk
    public TMP_Text stockCText;                 // Teks stok C di truk

    [Header("Stepper Paket A")]
    public Button   minusAButton;               // Tombol kurangi A
    public TMP_Text sendAText;                  // Teks jumlah A yang akan dikirim
    public Button   plusAButton;                // Tombol tambah A

    [Header("Stepper Paket B")]
    public Button   minusBButton;               // Tombol kurangi B
    public TMP_Text sendBText;                  // Teks jumlah B yang akan dikirim
    public Button   plusBButton;                // Tombol tambah B

    [Header("Stepper Paket C")]
    public Button   minusCButton;               // Tombol kurangi C
    public TMP_Text sendCText;                  // Teks jumlah C yang akan dikirim
    public Button   plusCButton;                // Tombol tambah C

    [Header("Actions")]
    public Button   okButton;                   // Tombol konfirmasi kirim
    public TMP_Text messageText;                // Teks pesan error/info

    // ---- state ----
    private Village target; // Desa yang sedang aktif
    private int sendA, sendB, sendC; // Jumlah paket yang direncanakan untuk dikirim
    private GameManager GM => GameManager.Instance; // Shortcut ke GameManager

    // Dipanggil saat script dimuat
    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        if (panelRoot) panelRoot.SetActive(false); // Sembunyikan panel di awal
    }

    // =====================================================================
    // SHOW / HIDE
    // =====================================================================
    // Menampilkan panel UI desa
    public void ShowPanel(Village v = null)
    {
        if (GM == null) return;
        target = v != null ? v : GM.currentVillage; // Tentukan target desa
        if (target == null) return;

        if (panelRoot) panelRoot.SetActive(true); // Tampilkan panel

        // Set Header
        if (villageNameText) villageNameText.text = target.villageName;

        // Set Progress kebutuhan
        if (needSlider)
        {
            needSlider.interactable = false;
            needSlider.minValue = 0;
            needSlider.maxValue  = target.requiredFood;
            needSlider.value     = target.CurrentFoodReceived;
        }
        if (typeProgressText)
            typeProgressText.text = $"Tipe {target.villageType} : {target.CurrentFoodReceived}/{target.requiredFood}";

        // Reset rencana kirim ke 0
        sendA = sendB = sendC = 0;

        WireButtons(); // Pasang listener tombol
        RefreshAll(); // Update tampilan
    }

    // Menyembunyikan panel
    public void HidePanel()
    {
        if (panelRoot) panelRoot.SetActive(false);
        target = null;
    }

    // =====================================================================
    // UI HANDLERS
    // =====================================================================
    // Menghubungkan fungsi ke tombol-tombol
    private void WireButtons()
    {
        // Bersihkan listener lama
        minusAButton?.onClick.RemoveAllListeners();
        plusAButton ?.onClick.RemoveAllListeners();
        minusBButton?.onClick.RemoveAllListeners();
        plusBButton ?.onClick.RemoveAllListeners();
        minusCButton?.onClick.RemoveAllListeners();
        plusCButton ?.onClick.RemoveAllListeners();
        okButton    ?.onClick.RemoveAllListeners();

        // Pasang listener baru dengan lambda expression
        minusAButton?.onClick.AddListener(() => Change(ref sendA, -1, 0));
        plusAButton ?.onClick.AddListener(() => Change(ref sendA, +1, 0));
        minusBButton?.onClick.AddListener(() => Change(ref sendB, -1, 1));
        plusBButton ?.onClick.AddListener(() => Change(ref sendB, +1, 1));
        minusCButton?.onClick.AddListener(() => Change(ref sendC, -1, 2));
        plusCButton ?.onClick.AddListener(() => Change(ref sendC, +1, 2));

        okButton?.onClick.AddListener(OnClickDeliver);
    }

    // Mengubah jumlah paket yang akan dikirim
    private void Change(ref int value, int delta, int typeIndex)
    {
        if (GM == null || target == null) return;

        // Cek stok truk untuk jenis ini
        int stockThis = (typeIndex == 0) ? GM.stockA : (typeIndex == 1) ? GM.stockB : GM.stockC;

        // Hitung sisa kebutuhan desa
        int remainingNeed = Mathf.Max(0, target.requiredFood - target.CurrentFoodReceived);

        // Hitung total rencana kirim selain jenis ini
        int sumOthers = (typeIndex == 0 ? 0 : sendA) +
                        (typeIndex == 1 ? 0 : sendB) +
                        (typeIndex == 2 ? 0 : sendC);

        // Batas maksimum untuk jenis ini: tidak melebihi stok & kebutuhan tersisa
        int maxThis = Mathf.Min(stockThis, Mathf.Max(0, remainingNeed - sumOthers));

        // Terapkan perubahan dengan batasan
        int newVal = Mathf.Clamp(value + delta, 0, maxThis);

        if (delta > 0 && newVal == value) Ping("Melebihi stok atau kebutuhan.");
        value = newVal;

        RefreshAll(); // Update UI
    }

    // Memperbarui semua elemen UI
    private void RefreshAll()
    {
        if (GM == null || target == null) return;

        // Tampilkan nilai stepper (rencana kirim)
        if (sendAText) sendAText.text = sendA.ToString();
        if (sendBText) sendBText.text = sendB.ToString();
        if (sendCText) sendCText.text = sendC.ToString();

        // Tampilkan stok truk saat ini
        if (stockAText) stockAText.text = $"A:{GM.stockA}";
        if (stockBText) stockBText.text = $"B:{GM.stockB}";
        if (stockCText) stockCText.text = $"C:{GM.stockC}";

        // Update progress bar
        if (needSlider) needSlider.value = target.CurrentFoodReceived;
        if (typeProgressText)
            typeProgressText.text = $"Tipe {target.villageType} : {target.CurrentFoodReceived}/{target.requiredFood}";

        // Enable/disable tombol plus/minus berdasarkan kondisi
        int remainingNeed = Mathf.Max(0, target.requiredFood - target.CurrentFoodReceived);
        int totalPlanned  = sendA + sendB + sendC;

        bool canPlusGlobal = totalPlanned < remainingNeed;

        if (plusAButton)  plusAButton.interactable  = canPlusGlobal && sendA < GM.stockA;
        if (plusBButton)  plusBButton.interactable  = canPlusGlobal && sendB < GM.stockB;
        if (plusCButton)  plusCButton.interactable  = canPlusGlobal && sendC < GM.stockC;

        if (minusAButton) minusAButton.interactable = sendA > 0;
        if (minusBButton) minusBButton.interactable = sendB > 0;
        if (minusCButton) minusCButton.interactable = sendC > 0;

        // Tombol OK aktif jika ada yang mau dikirim dan desa belum selesai
        bool villageDone = target.CurrentFoodReceived >= target.requiredFood;
        if (okButton) okButton.interactable = !villageDone && totalPlanned > 0;
        if (villageDone) Ping("Desa ini sudah terpenuhi.");
    }

    // Menampilkan pesan sementara
    private void Ping(string msg)
    {
        if (!messageText) return;
        messageText.text = msg;
        CancelInvoke(nameof(ClearMsg));
        Invoke(nameof(ClearMsg), 1.5f);
    }
    private void ClearMsg()
    {
        if (messageText) messageText.text = "";
    }

    // Fungsi tombol OK (Kirim)
    private void OnClickDeliver()
    {
        if (GM == null || target == null) return;

        // Panggil fungsi kirim di GameManager
        bool ok = GM.TryDeliverToCurrentVillage(sendA, sendB, sendC);
        if (!ok) { Ping("Gagal mengirim. Periksa stok/kebutuhan."); return; }

        // Reset rencana kirim & refresh UI
        sendA = sendB = sendC = 0;
        RefreshAll();

        // Auto-tutup panel jika desa selesai dibantu
        if (target.isHelped) HidePanel();
    }
}
