using UnityEngine; // Mengimpor library Unity Engine

// Kelas WarehouseTrigger mendeteksi saat truk masuk ke area gudang
public class WarehouseTrigger : MonoBehaviour
{
    // Dipanggil saat ada objek masuk ke trigger area
    private void OnTriggerEnter(Collider other)
    {
        // Hanya bereaksi jika yang masuk adalah Player (Truk)
        if (!other.CompareTag("Player")) return;

        GameManager gm = GameManager.Instance; // Ambil referensi GameManager
        if (gm == null) return;

        // Set status di GameManager
        gm.isAtWarehouse = true;

        Debug.Log("Di Gudang: di sini kamu bisa memilih komposisi paket A/B/C.");

        // Tampilkan hint
        if (gm.hintText != null)
        {
            gm.hintText.text = "Di Gudang: pilih jumlah paket A/B/C sesuai kebutuhan desa.";
        }

        // Tampilkan panel UI gudang (untuk input muatan)
        if (WarehouseUIController.Instance != null)
        {
            WarehouseUIController.Instance.ShowPanel();
        }
    }

    // Dipanggil saat objek keluar dari trigger area
    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        GameManager gm = GameManager.Instance;
        if (gm == null) return;

        // Reset status di GameManager
        gm.isAtWarehouse = false;

        // Update hint
        if (gm.hintText != null)
        {
            gm.hintText.text = "Pergi ke desa dan kirim paket sesuai kebutuhan.";
        }

        // Sembunyikan panel UI gudang
        if (WarehouseUIController.Instance != null)
        {
            WarehouseUIController.Instance.HidePanel();
        }
    }
}
