using UnityEngine; // Mengimpor library Unity Engine

// Kelas VillageTrigger mendeteksi saat truk masuk ke area desa
public class VillageTrigger : MonoBehaviour
{
    private Village village; // Referensi ke script Village di objek ini

    // Dipanggil saat script dimuat
    private void Awake()
    {
        village = GetComponent<Village>(); // Ambil komponen Village
        if (village == null)
        {
            Debug.LogWarning("VillageTrigger dipasang di object tanpa komponen Village!", this);
        }
    }

    // Dipanggil saat ada objek lain masuk ke trigger area
    private void OnTriggerEnter(Collider other)
    {
        // Hanya bereaksi jika yang masuk adalah Player (Truk)
        if (!other.CompareTag("Player")) return;

        GameManager gm = GameManager.Instance; // Ambil referensi GameManager
        if (gm == null || village == null) return;

        // Set status di GameManager
        gm.isAtVillage = true;
        gm.currentVillage = village;

        Debug.Log($"Di Desa {village.villageName}: butuh {village.requiredFood} paket. Tipe: {village.villageType}");

        // Tampilkan hint di layar
        if (gm.hintText != null)
        {
            gm.hintText.text =
                $"Di {village.villageName}: butuh {village.requiredFood} paket. " +
                $"Atur A/B/C yang mau dikirim.";
        }

        // Tampilkan panel UI desa (untuk input pengiriman)
        if (VillageUIController.Instance != null)
        {
            VillageUIController.Instance.ShowPanel(village);
        }
    }

    // Dipanggil saat objek keluar dari trigger area
    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        GameManager gm = GameManager.Instance;
        if (gm == null) return;

        // Reset status di GameManager
        gm.isAtVillage = false;

        // Hanya null-kan currentVillage jika yang ditinggalkan adalah desa ini
        if (gm.currentVillage == village)
        {
            gm.currentVillage = null;
        }

        // Update hint
        if (gm.hintText != null)
        {
            gm.hintText.text = "Cari desa lain atau kembali ke gudang untuk isi paket.";
        }

        // Sembunyikan panel UI desa
        if (VillageUIController.Instance != null)
        {
            VillageUIController.Instance.HidePanel();
        }
    }
}
