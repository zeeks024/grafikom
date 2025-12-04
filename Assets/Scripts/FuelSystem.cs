using UnityEngine; // Mengimpor library Unity Engine

// Memastikan komponen Rigidbody ada
[RequireComponent(typeof(Rigidbody))]
public class FuelSystem : MonoBehaviour
{
    [Header("Fuel Settings")]
    public float maxFuel = 100f; // Kapasitas maksimal bensin
    public float currentFuel; // Bensin saat ini
    public float fuelConsumptionRate = 1f; // Konsumsi bensin per detik saat bergerak

    private Rigidbody rb; // Referensi ke fisik truk
    private bool isOutOfFuel = false; // Status apakah bensin habis

    // Dipanggil saat script dimuat
    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Dipanggil saat mulai
    void Start()
    {
        currentFuel = maxFuel; // Isi penuh bensin di awal
    }

    // Dipanggil setiap frame
    void Update()
    {
        // Jika game belum mulai atau sudah selesai, jangan kurangi bensin
        if (!GameManager.Instance || !GameManager.Instance.missionRunning) return;
        
        // Jika bensin sudah habis, hentikan logika
        if (isOutOfFuel) return;

        ConsumeFuel(); // Jalankan logika konsumsi
    }

    // Logika pengurangan bensin
    void ConsumeFuel()
    {
        // Hanya kurangi bensin jika truk bergerak (kecepatan > 0.2)
        if (rb.linearVelocity.magnitude > 0.2f)
        {
            currentFuel -= fuelConsumptionRate * Time.deltaTime; // Kurangi berdasarkan waktu
            currentFuel = Mathf.Clamp(currentFuel, 0f, maxFuel); // Pastikan tidak minus
        }

        // Jika bensin habis dan belum ditandai habis
        if (currentFuel <= 0f && !isOutOfFuel)
        {
            OutOfFuel(); // Panggil fungsi habis bensin
        }
    }

    // Menangani kejadian bensin habis
    void OutOfFuel()
    {
        isOutOfFuel = true;
        currentFuel = 0;

        // Hentikan truk seketika
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        Debug.Log("Fuel habis → Mission Failed!");

        // Panggil EndMission di GameManager (Game Over)
        GameManager.Instance.EndMission();
    }

    // Fungsi publik untuk mengecek apakah masih ada bensin
    public bool HasFuel() => !isOutOfFuel;

    // Fungsi untuk mereset bensin (misal saat restart)
    public void ResetFuel()
    {
        currentFuel = maxFuel;
        isOutOfFuel = false;
    }
}
