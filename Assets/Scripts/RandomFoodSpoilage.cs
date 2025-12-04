using UnityEngine; // Mengimpor library Unity Engine

// Kelas RandomFoodSpoilage mengatur event acak makanan rusak
public class RandomFoodSpoilage : MonoBehaviour
{
    [Header("Interval cek event (detik)")]
    public float checkInterval = 30f;   // Waktu interval pengecekan (setiap 30 detik)

    [Header("Peluang makanan rusak per cek (0–1)")]
    [Range(0f, 1f)] 
    public float spoilChance = 0.3f;    // Peluang terjadinya event (0.3 = 30%)

    [Header("Persentase stok yang bisa rusak")]
    public float minPercent = 0.1f;     // Minimal kerusakan (10% dari stok)
    public float maxPercent = 0.3f;     // Maksimal kerusakan (30% dari stok)

    private float timer = 0f; // Timer untuk menghitung waktu berjalan

    // Dipanggil setiap frame
    private void Update()
    {
        var gm = GameManager.Instance; // Mengambil referensi GameManager
        // Jika GameManager tidak ada atau misi tidak berjalan, hentikan
        if (gm == null || !gm.missionRunning) return;

        timer += Time.deltaTime; // Tambahkan waktu frame ke timer
        
        // Jika timer sudah mencapai interval yang ditentukan
        if (timer >= checkInterval)
        {
            timer = 0f; // Reset timer
            TrySpoil(gm); // Coba jalankan event kerusakan
        }
    }

    // Fungsi untuk mencoba merusak makanan
    private void TrySpoil(GameManager gm)
    {
        // Lempar dadu (0.0 - 1.0). Jika hasilnya lebih besar dari peluang, batalkan event
        if (Random.value > spoilChance) return;

        int totalStock = gm.GetTotalStock(); // Ambil total stok saat ini
        
        // Jika stok kosong, tidak ada yang bisa rusak
        if (totalStock <= 0)
        {
            Debug.Log("[EVENT] Makanan rusak di-skip (stok kosong).");
            return;
        }

        // Hitung berapa banyak paket yang akan rusak (antara minPercent dan maxPercent)
        float percent = Random.Range(minPercent, maxPercent);
        // Bulatkan ke integer terdekat, minimal 1 paket, maksimal semua stok
        int targetLoss = Mathf.Clamp(
            Mathf.RoundToInt(totalStock * percent),
            1,
            totalStock
        );

        int lost = 0; // Counter paket yang berhasil dirusak

        // Loop untuk mengurangi stok secara acak sampai targetLoss terpenuhi
        while (targetLoss > 0 && gm.GetTotalStock() > 0)
        {
            int type = Random.Range(0, 3); // Pilih tipe acak: 0=A, 1=B, 2=C

            // Jika tipe A terpilih dan ada stoknya
            if (type == 0 && gm.stockA > 0)
            {
                gm.stockA--; // Kurangi stok A
                targetLoss--; // Kurangi target kerusakan
                lost++; // Tambah counter hilang
            }
            // Jika tipe B terpilih dan ada stoknya
            else if (type == 1 && gm.stockB > 0)
            {
                gm.stockB--;
                targetLoss--;
                lost++;
            }
            // Jika tipe C terpilih dan ada stoknya
            else if (type == 2 && gm.stockC > 0)
            {
                gm.stockC--;
                targetLoss--;
                lost++;
            }
            else
            {
                // Jika tipe yang dipilih stoknya 0, cek apakah total stok sudah habis
                if (gm.GetTotalStock() <= 0) break;
            }
        }

        // Jika ada paket yang rusak
        if (lost > 0)
        {
            Debug.Log($"[EVENT] Makanan rusak: {lost} paket hilang."); // Log kejadian

            // Tampilkan pesan ke pemain lewat HUD
            if (gm.hintText != null)
            {
                gm.hintText.text = $"Sebagian makanan rusak di perjalanan! -{lost} paket.";
            }
        }
    }
}
