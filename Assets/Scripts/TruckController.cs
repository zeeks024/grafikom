using UnityEngine; // Mengimpor library Unity Engine

// Memastikan komponen Rigidbody ada di objek ini
[RequireComponent(typeof(Rigidbody))]
public class TruckController : MonoBehaviour
{
    public float moveSpeed = 10f; // Kecepatan gerak maju/mundur
    public float turnSpeed = 80f; // Kecepatan putar (belok)

    private Rigidbody rb; // Referensi ke komponen fisik Rigidbody
    private FuelSystem fuel; // Referensi ke sistem bahan bakar

    // Dipanggil saat script dimuat
    private void Awake()
    {
        rb = GetComponent<Rigidbody>(); // Ambil komponen Rigidbody
        fuel = GetComponent<FuelSystem>(); // Ambil komponen FuelSystem
    }

    // Dipanggil setiap frame fisika (stabil untuk pergerakan fisik)
    private void FixedUpdate()
    {
        // Cek apakah bahan bakar habis. Jika ya, truk tidak bisa bergerak.
        if (fuel != null && !fuel.HasFuel()) return;

        float moveInput = Input.GetAxis("Vertical");   // Input W/S atau Panah Atas/Bawah (-1 s/d 1)
        float turnInput = Input.GetAxis("Horizontal"); // Input A/D atau Panah Kiri/Kanan (-1 s/d 1)

        // Hitung vektor gerakan maju berdasarkan arah hadap truk
        Vector3 move = transform.forward * moveInput * moveSpeed;
        
        // Terapkan kecepatan ke Rigidbody (pertahankan kecepatan Y/gravitasi)
        rb.linearVelocity = new Vector3(move.x, rb.linearVelocity.y, move.z);

        // Jika ada input gerak (sedikit saja), izinkan berbelok
        if (Mathf.Abs(moveInput) > 0.1f)
        {
            // Hitung rotasi berdasarkan input dan waktu
            float turn = turnInput * turnSpeed * Time.fixedDeltaTime;
            // Putar truk pada sumbu Y (atas)
            transform.Rotate(0f, turn, 0f);
        }
    }

    // Dipanggil setiap frame render
    private void Update()
    {
        if (GameManager.Instance == null) return; // Safety check

        // DEBUG / CHEAT: Tombol cepat untuk testing tanpa UI
        
        // Tombol L: Isi muatan default (4 A, 3 B, 3 C) jika di gudang
        if (Input.GetKeyDown(KeyCode.L) && GameManager.Instance.isAtWarehouse)
        {
            GameManager.Instance.TryLoadPackages(4, 3, 3);
        }

        // Tombol K: Kirim 1 paket A ke desa saat ini (jika di desa)
        if (Input.GetKeyDown(KeyCode.K) && GameManager.Instance.isAtVillage)
        {
            GameManager.Instance.TryDeliverToCurrentVillage(1, 0, 0);
        }
    }
}
