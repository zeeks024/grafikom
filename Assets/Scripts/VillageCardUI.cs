using UnityEngine; // Mengimpor library Unity Engine
using TMPro; // Mengimpor library TextMeshPro

// Kelas VillageCardUI mengatur tampilan kartu info desa di Briefing
public class VillageCardUI : MonoBehaviour
{
    [SerializeField] TMP_Text villageNameText; // Teks nama desa
    [SerializeField] TMP_Text typeValueText;   // Teks tipe desa
    [SerializeField] TMP_Text needValueText;   // Teks kebutuhan
    [SerializeField] TMP_Text recValueText;    // Teks rekomendasi paket

    // Dipanggil saat script dimuat
    void Awake()
    {
        // Auto-wire: cari komponen anak jika belum di-assign di Inspector
        // Ini berguna agar tidak perlu drag-and-drop manual satu per satu
        if (!villageNameText)
            villageNameText = transform.Find("Card_Inner/Txt_VillageName")
                ?.GetComponent<TMP_Text>();
        if (!typeValueText)
            typeValueText = transform.Find("InfoGroup/Row_Type/Txt_ValueType")
                ?.GetComponent<TMP_Text>();
        if (!needValueText)
            needValueText = transform.Find("InfoGroup/Row_Need/Txt_ValueNeed")
                ?.GetComponent<TMP_Text>();
        if (!recValueText)
            recValueText = transform.Find("InfoGroup/Row_Rec/Txt_ValueRec")
                ?.GetComponent<TMP_Text>();
    }

    // Mengisi data ke dalam kartu
    public void Bind(string villageName, string type, string need, string rec)
    {
        if (villageNameText) villageNameText.text = villageName;
        if (typeValueText)   typeValueText.text   = type;
        if (needValueText)   needValueText.text   = need;
        if (recValueText)    recValueText.text    = rec;
    }
}
