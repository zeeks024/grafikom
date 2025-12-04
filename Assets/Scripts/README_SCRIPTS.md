# Dokumentasi Teknis Mendalam - Delivery Mission Game

Dokumen ini adalah referensi teknis lengkap untuk seluruh codebase proyek. Ditujukan untuk keperluan presentasi teknis, code review, dan pemahaman logika algoritma secara mendalam.

---

## 1. Core Architecture (Arsitektur Utama)

### `GameManager.cs`
**Role:** Central Controller (Singleton Pattern)
Script ini adalah pusat orkestrasi seluruh game state. Menggunakan pola Singleton (`Instance`) agar mudah diakses dari mana saja tanpa perlu drag-and-drop reference manual.

**Key Variables:**
*   `villages` (List<Village>): Daftar semua objek desa di level ini.
*   `missionDuration` (float): Durasi misi dalam detik (default 300s / 5 menit).
*   `stockA, stockB, stockC` (int): Inventory truk saat ini.
*   `currentLevel` (int): ID level aktif untuk sistem unlock.

**Core Logic & Algorithms:**
1.  **Scoring Algorithm (`CalculateFinalScore`)**:
    *   Menggunakan sistem *weighted scoring* (bobot nilai).
    *   **Base Score**: `(CorrectPackages * 10) - (WrongPackages * 5)`.
    *   **Completion Bonus**: `(VillagesHelped * 50)`.
    *   **Speed Bonus**: Dihitung proporsional berdasarkan sisa waktu. Rumus: `(TimeRemaining / Duration) * MaxSpeedBonus`.
    *   **Perfect Bonus**: +30 poin per desa jika `isPerfect` masih true (tidak ada salah kirim).
    *   **Star Rating**: Menggunakan persentase dari `MaxPossibleScore`.
        *   > 80% + Zero Waste = ⭐⭐⭐
        *   > 60% = ⭐⭐
        *   > 30% = ⭐
2.  **Delivery Logic (`TryDeliverToCurrentVillage`)**:
    *   Melakukan validasi stok (`stock >= sendAmount`).
    *   Menerapkan *Strict Matching Rule*: Hanya paket yang sesuai tipe desa yang dihitung sebagai `matched`. Sisanya dianggap `mismatched` (terbuang).
    *   Mengupdate UI secara real-time setelah transaksi.

### `GameTypes.cs`
**Role:** Data Definitions
Berisi `enum` untuk standarisasi tipe data, mencegah *magic string* atau *integer flags* yang membingungkan.
*   `VillageType`: `Family` (butuh A), `Worker` (butuh B), `Elderly` (butuh C).
*   `PackageType`: `A`, `B`, `C`.

### `LevelSelectController.cs`
**Role:** Progression Manager
Mengelola persistensi data antar sesi permainan.

**Technical Detail:**
*   Menggunakan `PlayerPrefs` sebagai backend penyimpanan data sederhana.
*   **Key:** `"LevelUnlocked"` (int).
*   **Logic:** Saat `Start()`, script membaca nilai int tersebut.
    *   Jika nilai >= 2, tombol Level 2 diaktifkan (`interactable = true`).
    *   Jika nilai >= 3, tombol Level 3 diaktifkan.
*   **Reset:** Fungsi `DeleteAll()` untuk menghapus semua key saat debugging.

---

## 2. Physics & Simulation (Fisika & Simulasi)

### `TruckController.cs`
**Role:** Player Controller
Mengendalikan input user menjadi gerakan fisik truk.

**Physics Implementation:**
*   Menggunakan `Rigidbody` Unity untuk simulasi berat dan inersia.
*   **Movement:** Mengubah `linearVelocity` (Unity 6 API) berdasarkan vektor `transform.forward`.
*   **Steering:** Menggunakan `transform.Rotate` untuk memutar orientasi truk.
*   **Dependency:** Membutuhkan komponen `FuelSystem`. Jika `!fuel.HasFuel()`, input dimatikan total.

### `FuelSystem.cs`
**Role:** Resource Management
Mensimulasikan konsumsi bahan bakar untuk membatasi pergerakan pemain.

**Logic:**
*   **Consumption Rate:** Bensin berkurang `x` unit per detik.
*   **Movement Check:** Script mengecek `rb.linearVelocity.magnitude`. Jika > 0.2 (truk bergerak), bensin dikurangi. Ini mencegah bensin habis saat truk diam (idle).
*   **Fail State:** Jika `currentFuel <= 0`, memanggil `GameManager.EndMission()` dengan status gagal.

### `RandomFoodSpoilage.cs`
**Role:** RNG (Random Number Generator) Event System
Menambahkan elemen ketidakpastian (uncertainty) ke dalam gameplay.

**Algorithm:**
*   **Timer Loop:** Menggunakan akumulator waktu (`timer += Time.deltaTime`). Setiap `checkInterval` (30 detik), fungsi trigger dijalankan.
*   **Probability Check:** `Random.value` (0.0 - 1.0) dibandingkan dengan `spoilChance` (0.3).
*   **Loss Calculation:** Jika event terjadi, script menghitung 10-30% dari total stok saat ini, lalu mengurangi stok A/B/C secara acak sampai jumlah loss terpenuhi.

---

## 3. Environment & Interaction (Lingkungan & Interaksi)

### `Village.cs`
**Role:** Entity Data Model
Menyimpan state lokal untuk setiap objek desa.

**State Management:**
*   `requiredFood` (int): Target paket yang dibutuhkan.
*   `currentFoodReceived` (int): Progress saat ini.
*   `isHelped` (bool): Flag penanda desa selesai.
*   `isPerfect` (bool): Flag validasi bonus. Default `true`, berubah jadi `false` begitu ada satu paket salah masuk.

### `VillageTrigger.cs` & `WarehouseTrigger.cs`
**Role:** Spatial Detection
Menggunakan sistem *Collider Trigger* Unity.
*   `OnTriggerEnter`: Mendeteksi tag "Player". Mengubah state `GameManager.isAtVillage` atau `isAtWarehouse` menjadi true. Membuka UI panel terkait.
*   `OnTriggerExit`: Mengembalikan state ke false dan menutup UI panel.

---

## 4. UI Architecture (Arsitektur Antarmuka)

### `MissionBriefingUIController.cs`
**Role:** Dynamic UI Generator
Membuat tampilan briefing secara prosedural berdasarkan data level.

**Technique:**
*   **Object Pooling/Instancing:** Tidak membuat UI manual satu per satu. Script melakukan *looping* pada list `GameManager.villages`.
*   Untuk setiap desa, script meng-instantiate prefab `VillageCardUI` dan mengisi datanya. Ini membuat UI fleksibel berapapun jumlah desanya.

### `WarehouseUIController.cs`
**Role:** Input Interface
Menangani logika input user saat memuat barang.

**Validation Logic:**
*   Setiap kali tombol Plus (+) ditekan, script menghitung `(currentA + currentB + currentC + 1)`.
*   Jika hasil > `GameManager.maxCapacity`, input dibatalkan dan pesan error ditampilkan.
*   Ini mencegah user membawa muatan melebihi batas fisik truk.

### `ResultUIController.cs`
**Role:** Data Visualization
Menampilkan hasil akhir statistik permainan.

**Features:**
*   Menerima raw data (int/float) dari GameManager.
*   **Star Visualization:** Mengubah alpha channel gambar bintang (transparan vs solid) berdasarkan jumlah bintang yang didapat.
*   **Time Formatting:** Mengkonversi float detik (misal 125.5) menjadi string format jam digital ("02:05").

---

## 5. Audio System

### `EngineSoundController.cs`
**Role:** Adaptive Audio Feedback
Mengubah parameter audio berdasarkan kondisi fisik kendaraan.

**Logic:**
*   Memonitor `Rigidbody.linearVelocity`.
*   **State Machine Sederhana:**
    *   Speed < 0.2 -> Play `idleSound` (Loop).
    *   Speed > 0.2 -> Play `driveSound` (Loop).
*   Script memastikan `Play()` hanya dipanggil sekali saat transisi state, bukan setiap frame, untuk mencegah audio glitching.
