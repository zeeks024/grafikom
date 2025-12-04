using System.Collections.Generic; // Mengimpor library untuk struktur data List
using UnityEngine; // Mengimpor library utama Unity Engine
using TMPro; // Mengimpor library TextMeshPro untuk UI teks

// Kelas GameManager: Pusat logika permainan, mengatur misi, skor, dan status game
public class GameManager : MonoBehaviour
{
    // Singleton pattern: Memastikan hanya ada satu instance GameManager di scene
    public static GameManager Instance { get; private set; }

    [Header("Pengaturan Misi")]
    public float missionDuration = 300f; // Durasi misi dalam detik (5 menit)
    [HideInInspector] public float timeRemaining; // Waktu tersisa (disembunyikan di inspector)
    [HideInInspector] public bool missionRunning = false; // Status apakah misi sedang berjalan

    [Header("Kapasitas Truk & Stok Paket")]
    public int maxCapacity = 10; // Kapasitas maksimal muatan truk
    [HideInInspector] public int stockA = 0; // Jumlah stok paket tipe A di truk
    [HideInInspector] public int stockB = 0; // Jumlah stok paket tipe B di truk
    [HideInInspector] public int stockC = 0; // Jumlah stok paket tipe C di truk

    [Header("Statistik Misi")]
    [HideInInspector] public int totalBoxesDelivered = 0; // Total paket yang berhasil dikirim
    [HideInInspector] public int villagesHelpedCount = 0; // Jumlah desa yang sudah selesai dibantu
    
    [Header("Scoring System")]
    [HideInInspector] public int totalScore = 0; // Skor total pemain
    [HideInInspector] public int correctPackages = 0; // Jumlah paket yang cocok dengan tipe desa
    [HideInInspector] public int wrongPackages = 0; // Jumlah paket yang salah tipe
    [HideInInspector] public int perfectVillages = 0; // Jumlah desa yang dilayani tanpa kesalahan
    [HideInInspector] public int overloadAttempts = 0; // Berapa kali pemain mencoba memuat melebihi kapasitas
    [HideInInspector] public int stars = 0; // Rating bintang (0-3)

    [Header("UI (TextMeshPro)")]
    public TMP_Text timerText; // Referensi ke teks timer di layar
    public TMP_Text stockText; // Referensi ke teks stok di layar
    public TMP_Text deliveredText; // Referensi ke teks progres pengiriman
    public TMP_Text hintText; // Referensi ke teks petunjuk/hint

    [Header("Desa")]
    public List<Village> villages = new List<Village>(); // Daftar semua desa dalam level ini

    [Header("Status Interaksi")]
    [HideInInspector] public bool isAtWarehouse = false; // Apakah truk berada di area gudang?
    [HideInInspector] public bool isAtVillage = false; // Apakah truk berada di area desa?
    [HideInInspector] public Village currentVillage = null; // Referensi ke desa yang sedang dikunjungi

    [Header("Briefing & Result")]
    public bool startWithBriefing = true; // Apakah mulai dengan briefing?
    public MissionBriefingUIController missionBriefingUI; // Referensi ke UI briefing
    public ResultUIController resultUI; // Referensi ke UI hasil akhir
    private float missionTimeUsed = 0f; // Waktu yang terpakai untuk menyelesaikan misi
    
    [Header("Level Progress")]
    public int currentLevel = 1;  // Level saat ini (1, 2, dst)
    
    [Header("Player Truck")]
    public Transform playerTruck; // Referensi ke transform truk pemain
    public Transform spawnPoint; // Titik awal munculnya truk

    // Dipanggil saat script dimuat, sebelum Start
    private void Awake()
    {
        // Implementasi Singleton: Hancurkan duplikat jika ada
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    // Dipanggil saat frame pertama
    private void Start()
    {
        // Jika mode briefing aktif dan UI-nya ada, tampilkan briefing dulu
        if (startWithBriefing && missionBriefingUI != null)
        {
            PrepareMissionForBriefing();
            missionBriefingUI.ShowPanel();
        }
        else
        {
            // Jika tidak, langsung mulai misi
            StartMission();
        }
    }

    // Dipanggil setiap frame
    private void Update()
    {
        if (!missionRunning) return; // Jika misi tidak jalan, hentikan update

        timeRemaining -= Time.deltaTime; // Kurangi waktu tersisa
        missionTimeUsed += Time.deltaTime; // Tambah waktu terpakai

        // Jika waktu habis
        if (timeRemaining <= 0f)
        {
            timeRemaining = 0f;
            EndMission(); // Akhiri misi
        }

        UpdateUI(); // Perbarui tampilan UI
    }

    // Menyiapkan state game saat briefing (pause logic)
    private void PrepareMissionForBriefing()
    {
        foreach (var v in villages) if (v != null) v.ResetVillage(); // Reset semua desa
        timeRemaining = missionDuration; // Set waktu
        missionRunning = false; // Pause misi
        missionTimeUsed = 0f; // Reset waktu terpakai
        if (hintText != null) hintText.text = "Baca Mission Briefing, lalu tekan Start Mission.";
    }

    // Memulai logika misi
    public void StartMission()
    {
        missionRunning = true; // Jalankan misi
        timeRemaining = missionDuration; // Reset waktu
        missionTimeUsed = 0f;

        // Reset stok dan statistik
        stockA = stockB = stockC = 0;
        totalBoxesDelivered = 0;
        villagesHelpedCount = 0;
        
        // Reset sistem skor
        totalScore = 0;
        correctPackages = 0;
        wrongPackages = 0;
        perfectVillages = 0;
        overloadAttempts = 0;
        stars = 0;

        // Reset status setiap desa
        foreach (var v in villages) if (v != null) v.ResetVillage();
        
        // Reset posisi truk ke spawn point
        if (playerTruck != null && spawnPoint != null)
        {
            playerTruck.position = spawnPoint.position;
            playerTruck.rotation = spawnPoint.rotation;
            
            // Reset fisika truk (kecepatan nol)
            var rb = playerTruck.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
            }
            
            // Isi ulang bensin
            var fuelSystem = playerTruck.GetComponent<FuelSystem>();
            if (fuelSystem != null)
            {
                fuelSystem.ResetFuel();
            }
        }

        // Tampilkan petunjuk awal
        if (hintText != null)
            hintText.text = "Gunakan W/S/A/D untuk mengemudi. Pergi ke gudang untuk memilih paket A/B/C.";
        Debug.Log("Misi dimulai.");
    }

    // Menghitung skor akhir berdasarkan performa
    private void CalculateFinalScore()
    {
        totalScore = 0;
        
        // Hitung total paket yang dibutuhkan semua desa
        int totalRequiredPackages = 0;
        foreach (var v in villages)
        {
            if (v != null) totalRequiredPackages += v.requiredFood;
        }
        
        // Poin dasar: +10 per paket yang benar
        int basePoints = correctPackages * 10;
        
        // Penalti: -5 per paket yang salah
        int wrongPenalty = wrongPackages * 5;
        
        // Bonus desa terbantu: +50 per desa
        int villageBonus = villagesHelpedCount * 50;
        
        // Bonus penyelesaian misi (dinamis berdasarkan %)
        int missionBonus = 0;
        if (villages.Count > 0)
        {
            float completionRate = (float)villagesHelpedCount / villages.Count;
            missionBonus = Mathf.RoundToInt(completionRate * 200);
        }
        
        // Bonus kecepatan (semakin cepat semakin besar)
        int speedBonus = 0;
        if (missionDuration > 0)
        {
            float timeRate = timeRemaining / missionDuration;
            int maxSpeedBonus = villages.Count * 50;
            speedBonus = Mathf.RoundToInt(timeRate * maxSpeedBonus);
        }
        
        // Bonus desa sempurna (tanpa kesalahan kirim)
        perfectVillages = 0;
        foreach (var v in villages)
        {
            if (v != null && v.isHelped && v.isPerfect) perfectVillages++;
        }
        int perfectBonus = perfectVillages * 30;
        
        // Bonus tanpa sampah (zero waste)
        int zeroWasteBonus = 0;
        if (wrongPackages == 0 && correctPackages > 0)
        {
            zeroWasteBonus = totalRequiredPackages * 2;
        }
        
        // Bonus efisiensi (rasio benar vs total kirim)
        int efficiencyBonus = 0;
        int totalDelivered = correctPackages + wrongPackages;
        if (totalDelivered > 0)
        {
            float efficiency = (float)correctPackages / totalDelivered;
            efficiencyBonus = Mathf.RoundToInt(efficiency * villages.Count * 10);
        }
        
        // Penalti kelebihan muatan
        int overloadPenalty = overloadAttempts * 10;
        
        // Total skor akhir
        totalScore = basePoints - wrongPenalty + villageBonus + missionBonus + 
                     speedBonus + perfectBonus + zeroWasteBonus + efficiencyBonus - overloadPenalty;
        totalScore = Mathf.Max(0, totalScore); // Skor tidak boleh negatif
        
        // Hitung skor maksimal yang mungkin didapat (untuk referensi bintang)
        int maxPossibleScore = (totalRequiredPackages * 10) + // semua benar
                              (villages.Count * 50) +         // semua desa
                              200 +                            // bonus misi penuh
                              (villages.Count * 50) +         // bonus kecepatan max
                              (villages.Count * 30) +         // semua sempurna
                              (totalRequiredPackages * 2) +   // zero waste
                              (villages.Count * 10);          // efisiensi max
        
        // Hitung persentase skor
        float scorePercentage = maxPossibleScore > 0 ? (float)totalScore / maxPossibleScore : 0;
        bool allVillagesHelped = villagesHelpedCount == villages.Count;
        bool zeroWaste = wrongPackages == 0;
        
        // Tentukan bintang berdasarkan kriteria
        if (scorePercentage >= 0.8f && zeroWaste && allVillagesHelped)
            stars = 3;
        else if (scorePercentage >= 0.6f && allVillagesHelped)
            stars = 2;
        else if (scorePercentage >= 0.3f)
            stars = 1;
        else
            stars = 0;
        
        Debug.Log($"Final Score: {totalScore}/{maxPossibleScore} ({scorePercentage * 100:F1}%) - {stars} Stars");
    }
    
    // Mengakhiri misi (sukses atau gagal/waktu habis)
    public void EndMission()
    {
        missionRunning = false;
        
        // Terapkan penalti waktu untuk paket yang salah (simulasi)
        int timePenaltySeconds = (wrongPackages / 3) * 10;
        if (timePenaltySeconds > 0)
        {
            missionTimeUsed += timePenaltySeconds;
            Debug.Log($"Time penalty applied: +{timePenaltySeconds}s for {wrongPackages} wrong packages");
        }
        
        // Hitung skor
        CalculateFinalScore();

        // Cek apakah semua desa terbantu
        bool allHelped = true;
        foreach (var v in villages) { if (v != null && !v.isHelped) { allHelped = false; break; } }

        if (allHelped)
        {
            Debug.Log($"MISI BERHASIL! Semua desa terbantu. Paket terkirim: {totalBoxesDelivered}");
            if (hintText != null) hintText.text = "Misi selesai: semua desa terbantu! Tekan Play lagi untuk mengulang.";
            
            // Buka level berikutnya
            UnlockNextLevel();
        }
        else
        {
            Debug.Log($"MISI GAGAL. Masih ada desa yang belum terpenuhi. Paket terkirim: {totalBoxesDelivered}, Desa terbantu: {villagesHelpedCount}/{villages.Count}");
            if (hintText != null) hintText.text = "Misi selesai: masih ada desa yang lapar. Coba lagi.";
        }

        // Tampilkan UI hasil
        if (resultUI != null)
        {
            resultUI.ShowResult(
                allHelped,              // sukses?
                totalBoxesDelivered,    // total paket
                villagesHelpedCount,    // desa terbantu
                villages.Count,         // total desa
                missionTimeUsed,        // waktu terpakai
                correctPackages,        // paket benar
                wrongPackages,          // paket salah
                perfectVillages,        // desa sempurna
                totalScore,             // skor akhir
                stars                   // bintang
            );
        }
    }

    // ===================== GUDANG =====================
    // Mencoba memuat paket ke truk
    public bool TryLoadPackages(int countA, int countB, int countC)
    {
        int a = Mathf.Max(0, countA), b = Mathf.Max(0, countB), c = Mathf.Max(0, countC);
        int total = a + b + c;
        
        // Cek kapasitas
        if (total > maxCapacity)
        {
            overloadAttempts++;
            Debug.LogWarning($"Total paket ({total}) melebihi kapasitas truk ({maxCapacity}).");
            if (hintText != null) hintText.text = $"Total {total} > kapasitas {maxCapacity}. Kurangi jumlahnya.";
            return false;
        }

        // Isi stok
        stockA = a; stockB = b; stockC = c;
        Debug.Log($"Truk diisi: A={stockA}, B={stockB}, C={stockC}");
        if (hintText != null) hintText.text = $"Stok truk: A={stockA}, B={stockB}, C={stockC}. Pergi ke desa untuk mengirim.";
        UpdateUI();
        return true;
    }

    // Mendapatkan total stok saat ini
    public int GetTotalStock() => stockA + stockB + stockC;

    // ===================== DESA / DELIVER =====================
    // Mencoba mengirim paket ke desa saat ini
    public bool TryDeliverToCurrentVillage(int sendA, int sendB, int sendC)
    {
        if (currentVillage == null)
        {
            Debug.Log("Tidak ada desa yang sedang dikunjungi.");
            return false;
        }

        if (GetTotalStock() <= 0)
        {
            if (hintText != null) hintText.text = "Stok habis! Kembali ke gudang.";
            return false;
        }

        // Batasi jumlah kirim sesuai stok yang ada
        int a = Mathf.Clamp(sendA, 0, stockA);
        int b = Mathf.Clamp(sendB, 0, stockB);
        int c = Mathf.Clamp(sendC, 0, stockC);
        int totalToSend = a + b + c;
        if (totalToSend <= 0)
        {
            Debug.Log("Jumlah kirim 0.");
            return false;
        }

        // Hitung kecocokan paket dengan tipe desa
        int matched = 0;
        switch (currentVillage.villageType)
        {
            case VillageType.Family:  matched = a; break;     // Keluarga butuh A
            case VillageType.Worker:  matched = b; break;     // Pekerja butuh B
            case VillageType.Elderly: matched = c; break;     // Lansia butuh C
        }
        int mismatched = totalToSend - matched; // Sisanya salah
        
        // Update statistik
        correctPackages += matched;
        wrongPackages += mismatched;
        
        // Tandai desa tidak sempurna jika ada yang salah
        if (mismatched > 0)
        {
            currentVillage.isPerfect = false;
        }

        // Kurangi stok truk
        stockA -= a;
        stockB -= b;
        stockC -= c;

        // Kirim ke desa (logika penerimaan ada di script Village)
        currentVillage.ReceivePackages(a, b, c);

        totalBoxesDelivered += totalToSend;

        Debug.Log(
            $"[DELIVERY] Kirim ke {currentVillage.villageName}: A={a}, B={b}, C={c} (Total={totalToSend}). " +
            $"Cocok={matched}, Salah={mismatched}. Total Delivered So Far={totalBoxesDelivered}. " +
            $"Correct={correctPackages}, Wrong={wrongPackages}"
        );

        // Update hint text
        if (hintText != null)
        {
            string note = matched == 0 ? " (semua salah)" : (mismatched > 0 ? " (sebagian salah)" : "");
            hintText.text =
                $"Kirim: A={a}, B={b}, C={c} → Cocok {matched}, Salah {mismatched}{note}.\n" +
                $"Progres {currentVillage.villageName}: {currentVillage.CurrentFoodReceived}/{currentVillage.requiredFood}. " +
                $"Aturan: hanya paket cocok yang dihitung.";
        }

        UpdateUI();
        return true;
    }

    // Callback saat desa selesai dibantu
    public void OnVillageHelped(Village v)
    {
        villagesHelpedCount++;
        Debug.Log("Desa terbantu: " + v.villageName);
        // Jika semua desa terbantu, menangkan misi
        if (missionRunning && villagesHelpedCount == villages.Count) EndMission();
    }

    // ===================== HUD =====================
    // Memperbarui tampilan UI
    private void UpdateUI()
    {
        if (timerText != null)
        {
            int m = Mathf.FloorToInt(timeRemaining / 60f);
            int s = Mathf.FloorToInt(timeRemaining % 60f);
            timerText.text = $"{m:00}:{s:00}";
        }
        if (stockText != null) stockText.text = $"A:{stockA}  B:{stockB}  C:{stockC}  (Max {maxCapacity})";
        if (deliveredText != null) deliveredText.text = $"Terkirim: {totalBoxesDelivered}\nDesa terbantu: {villagesHelpedCount}/{villages.Count}";
    }

    // ===================== LEVEL PROGRESS =====================
    // Membuka level selanjutnya di PlayerPrefs
    private void UnlockNextLevel()
    {
        int unlocked = PlayerPrefs.GetInt("LevelUnlocked", 1);
        
        // Hanya unlock jika level berikutnya belum terbuka
        if (currentLevel + 1 > unlocked)
        {
            PlayerPrefs.SetInt("LevelUnlocked", currentLevel + 1);
            PlayerPrefs.Save();
            Debug.Log($"Level {currentLevel + 1} Unlocked!");
        }
    }
}

