using UnityEngine;
using System.Collections; // Wajib ditambahkan agar bisa menggunakan IEnumerator/Coroutine

public class Player : MonoBehaviour
{
    public Sprite[] sprites;
    public float strength = 5f;
    public float gravity = -9.81f;
    public float tilt = 5f;

    private SpriteRenderer spriteRenderer;
    private Vector3 direction;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        // InvokeRepeating dihapus karena kita tidak ingin animasinya berjalan terus-menerus
    }

    private void OnEnable()
    {
        Vector3 position = transform.position;
        position.y = 0f;
        transform.position = position;
        direction = Vector3.zero;

        // Set sprite ke frame pertama saat burung baru muncul
        if (sprites.Length > 0) spriteRenderer.sprite = sprites[0];
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
        {
            direction = Vector3.up * strength;

            // Hentikan animasi yang mungkin masih berjalan, lalu mulai animasi kepakan baru
            StopCoroutine(nameof(AnimateFlap));
            StartCoroutine(nameof(AnimateFlap));
        }

        // Apply gravity and update the position
        direction.y += gravity * Time.deltaTime;
        transform.position += direction * Time.deltaTime;

        // Tilt the bird based on the direction
        Vector3 rotation = transform.eulerAngles;
        rotation.z = direction.y * tilt;
        transform.eulerAngles = rotation;
    }

    // Fungsi Coroutine untuk memutar animasi 1 kali setiap dipanggil
    private IEnumerator AnimateFlap()
    {
        // Loop melalui semua frame sprite yang ada
        for (int i = 0; i < sprites.Length; i++)
        {
            spriteRenderer.sprite = sprites[i];
            yield return new WaitForSeconds(0.1f); // Kecepatan pergantian frame (bisa kamu sesuaikan)
        }

        // Setelah animasi kepakan selesai, kembali ke sprite pertama (frame jatuh/diam)
        if (sprites.Length > 0)
        {
            spriteRenderer.sprite = sprites[0];
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Obstacle"))
        {
            GameManager.Instance.GameOver();
        }
        else if (other.gameObject.CompareTag("Scoring"))
        {
            GameManager.Instance.IncreaseScore();
        }
    }
}