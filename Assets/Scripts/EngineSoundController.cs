using UnityEngine; // Mengimpor library Unity Engine

// Kelas EngineSoundController mengatur suara mesin truk berdasarkan kecepatan
public class EngineSoundController : MonoBehaviour
{
    public AudioClip idleSound; // Klip suara saat mesin diam (stasioner)
    public AudioClip driveSound; // Klip suara saat mesin berjalan (menderu)

    private AudioSource audioSource; // Referensi ke komponen AudioSource untuk memutar suara
    private Rigidbody rb; // Referensi ke Rigidbody untuk mengecek kecepatan fisik

    // Dipanggil saat script pertama kali aktif
    void Start()
    {
        audioSource = GetComponent<AudioSource>(); // Mengambil komponen AudioSource
        rb = GetComponent<Rigidbody>(); // Mengambil komponen Rigidbody

        audioSource.loop = true; // Mengatur agar suara berulang terus (looping)
        audioSource.clip = idleSound; // Set suara awal ke idle
        audioSource.Play(); // Mulai memutar suara
    }

    // Dipanggil setiap frame
    void Update()
    {
        // Menghitung kecepatan truk saat ini (magnitude dari vektor kecepatan)
        float speed = rb.linearVelocity.magnitude;

        // Jika kecepatan lebih dari 0.2 (truk bergerak)
        if (speed > 0.2f)
        {
            // Jika suara yang sedang diputar BUKAN suara jalan
            if (audioSource.clip != driveSound)
            {
                audioSource.clip = driveSound; // Ganti klip ke suara jalan
                audioSource.Play(); // Putar suara baru
            }
        }
        // Jika kecepatan kurang dari 0.2 (truk diam/pelan sekali)
        else
        {
            // Jika suara yang sedang diputar BUKAN suara idle
            if (audioSource.clip != idleSound)
            {
                audioSource.clip = idleSound; // Ganti klip ke suara idle
                audioSource.Play(); // Putar suara baru
            }
        }
    }
}
