using UnityEngine; // Mengimpor library Unity Engine
using UnityEngine.UI; // Mengimpor library UI standar Unity

// Kelas Village mengatur logika dan data untuk setiap desa
public class Village : MonoBehaviour
{
    [Header("Identitas Desa")]
    public string villageName = "Desa Tanpa Nama"; // Nama desa
    public VillageType villageType = VillageType.Family; // Tipe desa (Keluarga/Pekerja/Lansia)

    [Header("Kebutuhan Makanan")]
    public int requiredFood = 10; // Jumlah paket yang dibutuhkan desa
    [SerializeField] private int currentFoodReceived = 0; // Jumlah paket yang sudah diterima (private tapi terlihat di inspector)
    public bool isHelped = false; // Status apakah desa sudah selesai dibantu
    [HideInInspector] public bool isPerfect = true; // Status apakah pengiriman sempurna (tanpa salah)

    [Header("UI Hunger Bar")]
    public Slider hungerSlider; // Referensi ke UI Slider (bar kepuasan)

    // Properti publik untuk membaca jumlah makanan yang diterima
    public int CurrentFoodReceived => currentFoodReceived;

    // Dipanggil saat script mulai
    private void Start() { SetupSlider(); }

    // Mengatur nilai awal slider UI
    private void SetupSlider()
    {
        if (hungerSlider == null) return; // Cek null safety
        hungerSlider.minValue = 0; // Nilai minimal 0
        hungerSlider.maxValue = requiredFood; // Nilai maksimal sesuai kebutuhan
        hungerSlider.value = currentFoodReceived; // Set nilai awal
    }

    // Mereset status desa ke awal (untuk restart game)
    public void ResetVillage()
    {
        currentFoodReceived = 0; // Nolkan penerimaan
        isHelped = false; // Reset status bantuan
        isPerfect = true; // Reset status sempurna
        
        // Reset slider UI
        if (hungerSlider != null)
        {
            hungerSlider.minValue = 0;
            hungerSlider.maxValue = requiredFood;
            hungerSlider.value = 0;
        }
    }

    // Fungsi utama untuk menerima paket dari truk
    public void ReceivePackages(int countA, int countB, int countC)
    {
        if (isHelped) return; // Jika sudah terbantu, tolak paket tambahan

        // Pastikan jumlah tidak negatif
        int a = Mathf.Max(0, countA);
        int b = Mathf.Max(0, countB);
        int c = Mathf.Max(0, countC);

        int matched = 0; // Jumlah paket yang cocok
        int mismatched = 0; // Jumlah paket yang salah

        // Logika pencocokan berdasarkan tipe desa
        switch (villageType)
        {
            case VillageType.Family:  
                matched = a; // Desa Family hanya cocok dengan A
                mismatched = b + c; // B dan C dianggap salah
                break;
            case VillageType.Worker:  
                matched = b; // Desa Worker hanya cocok dengan B
                mismatched = a + c;
                break;
            case VillageType.Elderly: 
                matched = c; // Desa Elderly hanya cocok dengan C
                mismatched = a + b;
                break;
        }
        
        // Jika ada paket salah, tandai desa ini tidak sempurna
        if (mismatched > 0)
        {
            isPerfect = false;
        }
        
        if (matched <= 0) return; // Jika tidak ada paket cocok, hentikan proses (progres tidak naik)

        // Tambahkan paket cocok ke progres, tapi jangan melebihi kebutuhan
        currentFoodReceived = Mathf.Min(currentFoodReceived + matched, requiredFood);
        
        // Update tampilan slider
        if (hungerSlider != null) hungerSlider.value = currentFoodReceived;

        // Cek apakah kebutuhan sudah terpenuhi
        if (!isHelped && currentFoodReceived >= requiredFood)
        {
            isHelped = true; // Tandai selesai
            GameManager.Instance?.OnVillageHelped(this); // Lapor ke GameManager
        }
    }

    // Helper function untuk mendapatkan label paket yang direkomendasikan
    public string GetRecommendedPackageLabel()
    {
        switch (villageType)
        {
            case VillageType.Family:  return "A";
            case VillageType.Worker:  return "B";
            case VillageType.Elderly: return "C";
        }
        return "A"; // Default
    }
}
