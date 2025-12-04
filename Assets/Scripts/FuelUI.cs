using UnityEngine; // Mengimpor library Unity Engine
using UnityEngine.UI; // Mengimpor library UI

// Kelas FuelUI mengatur tampilan bar bensin
public class FuelUI : MonoBehaviour
{
    public FuelSystem fuelSystem;  // Referensi ke script FuelSystem di truk
    public Slider fuelSlider;      // Referensi ke UI Slider

    // Dipanggil saat mulai
    private void Start()
    {
        // Optional: kalau lupa assign slider di inspector, coba ambil otomatis dari komponen sendiri
        if (fuelSlider == null)
            fuelSlider = GetComponent<Slider>();
    }

    // Dipanggil setiap frame
    private void Update()
    {
        // Safety check
        if (fuelSystem == null || fuelSlider == null) return;

        // Hitung persentase bensin (0.0 sampai 1.0)
        float percent = fuelSystem.currentFuel / fuelSystem.maxFuel;
        
        // Update nilai slider
        fuelSlider.value = percent;
    }
}
