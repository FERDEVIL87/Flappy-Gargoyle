using UnityEngine;
using UnityEngine.UI;

[DefaultExecutionOrder(-1)]
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] private Player player;
    [SerializeField] private Spawner spawner;
    [SerializeField] private Text scoreText;

    [Header("UI GameObjects")]
    [SerializeField] private GameObject playButton;
    [SerializeField] private GameObject gameOver;
    [SerializeField] private GameObject getReady; // Tambahkan slot untuk Get Ready
    [SerializeField] private GameObject quitButton;

    public int score { get; private set; } = 0;

    private void Awake()
    {
        if (Instance != null)
        {
            DestroyImmediate(gameObject);
        }
        else
        {
            Instance = this;
        }
    }

    private void Start()
    {
        // Kondisi saat pertama kali aplikasi dibuka
        PrepareGame();
    }

    public void PrepareGame()
    {
        score = 0;
        scoreText.text = score.ToString();

        // Atur UI
        playButton.SetActive(true);
        getReady.SetActive(true);
        gameOver.SetActive(false);
        quitButton.SetActive(true);

        Pause();
    }

    public void Pause()
    {
        Time.timeScale = 0f;
        player.enabled = false;

        // PENTING: Matikan spawner supaya pipa tidak muncul saat pause
        if (spawner != null) spawner.enabled = false;
    }

    public void Play()
    {
        score = 0;
        scoreText.text = score.ToString();

        // Sembunyikan UI menu
        playButton.SetActive(false);
        gameOver.SetActive(false);
        getReady.SetActive(false);
        quitButton.SetActive(false);

        Time.timeScale = 1f;
        player.enabled = true;

        // Jalankan spawner saat mulai main
        if (spawner != null) spawner.enabled = true;

        // Bersihkan sisa pipa dari game sebelumnya
        Pipes[] pipes = FindObjectsOfType<Pipes>();
        for (int i = 0; i < pipes.Length; i++)
        {
            Destroy(pipes[i].gameObject);
        }
    }

    // Tambahkan fungsi ini di dalam class GameManager
    public void QuitGame()
    {
        Debug.Log("Game is quitting..."); // Pesan untuk memastikan tombol bekerja di Editor

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    public void GameOver()
    {
        // Munculkan Game Over dan tombol Play
        gameOver.SetActive(true);
        playButton.SetActive(true);
        quitButton.SetActive(true);

        // Pastikan Get Ready tidak muncul saat kalah
        getReady.SetActive(false);

        Pause();
    }

    public void IncreaseScore()
    {
        score++;
        scoreText.text = score.ToString();
    }
}