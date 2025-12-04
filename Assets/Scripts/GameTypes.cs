using UnityEngine; // Mengimpor library Unity Engine

// Enum untuk tipe desa
public enum VillageType
{
    Family,   // Banyak keluarga & anak (Butuh Paket A)
    Worker,   // Banyak pekerja/buruh (Butuh Paket B)
    Elderly   // Banyak lansia / balita (Butuh Paket C)
}

// Enum untuk tipe paket (tidak selalu dipakai jika pakai int/string, tapi bagus untuk referensi)
public enum PackageType
{
    A, // Paket Sehat (Cocok untuk Family)
    B, // Paket Energi (Cocok untuk Worker)
    C  // Paket Lembut (Cocok untuk Elderly)
}
