using UnityEngine; // Mengimpor library Unity Engine
using TMPro; // Mengimpor library TextMeshPro
using UnityEngine.UI; // Mengimpor library UI standar

// Kelas MissionBriefingUIController mengatur tampilan briefing sebelum misi dimulai
public class MissionBriefingUIController : MonoBehaviour
{
    [Header("Root")]
    public GameObject panelRoot;        // Referensi ke panel utama (untuk show/hide)

    [Header("Content (Template Mode)")]
    public Transform cardsParent;       // Parent tempat kartu desa akan dibuat
    public VillageCardUI templateCard;  // Template kartu desa yang akan diduplikasi

    [Header("Title")]
    public TMP_Text titleText;          // Teks judul briefing

    // Dipanggil saat script dimuat
    void Awake()
    {
        // Sembunyikan panel saat awal
        if (panelRoot) panelRoot.SetActive(false);

        // Auto-wire: cari template jika belum di-assign di inspector
        if (!templateCard && cardsParent)
        {
            var t = cardsParent.Find("VillageCard");
            if (t) templateCard = t.GetComponent<VillageCardUI>();
        }
        // Sembunyikan template agar tidak terlihat
        if (templateCard) templateCard.gameObject.SetActive(false);
    }

    // Menampilkan panel briefing
    public void ShowPanel()
    {
        if (!panelRoot) return;
        panelRoot.SetActive(true); // Aktifkan panel
        if (titleText) titleText.text = "Misi";

        // Bersihkan isi lama (hapus kartu yang sudah ada), tapi JANGAN hapus template
        for (int i = cardsParent.childCount - 1; i >= 0; i--)
        {
            var child = cardsParent.GetChild(i).gameObject;
            if (templateCard && child == templateCard.gameObject) continue; // Skip template
            Destroy(child);
        }

        var gm = GameManager.Instance;
        if (gm == null || gm.villages == null) return;

        // Loop setiap desa di GameManager untuk membuat kartu info
        foreach (var v in gm.villages)
        {
            if (!v) continue;

            // Duplikat template kartu
            var card = Instantiate(templateCard, cardsParent);
            card.gameObject.SetActive(true); // Aktifkan kartu baru

            string rec = v.GetRecommendedPackageLabel(); // Dapatkan rekomendasi paket (A/B/C)
            // Isi data kartu dengan info desa
            card.Bind(v.villageName, v.villageType.ToString(), $"{v.requiredFood} paket", rec);
        }

        // Paksa layout refresh agar tampilan rapi
        LayoutRebuilder.ForceRebuildLayoutImmediate(cardsParent as RectTransform);
    }

    // Menyembunyikan panel briefing
    public void HidePanel()
    {
        if (panelRoot) panelRoot.SetActive(false);
    }

    // Dipanggil saat tombol "Start Mission" ditekan
    public void OnClickStartMission()
    {
        HidePanel(); // Tutup briefing
        GameManager.Instance?.StartMission(); // Mulai misi di GameManager
    }
}
