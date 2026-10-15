using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager instance; // Singleton accessible depuis tous les scripts

    [Header("UI")]
    public TextMeshProUGUI scoreText;           // Texte du score en jeu
    public TextMeshProUGUI bestScoreText;       // Texte du meilleur score en jeu
    public GameObject gameOverPanel;            // Panel affiché au Game Over
    public TextMeshProUGUI gameOverScoreText;   // Score affiché sur le panel Game Over
    public TextMeshProUGUI gameOverBestScoreText; // Meilleur score affiché sur le panel Game Over

    [Header("Sounds")]
    public AudioClip backgroundMusic; // Musique de fond pendant le jeu
    public AudioClip gameOverSound;   // Son joué au Game Over

    private AudioSource audioSource;
    private float score = 0f;      // Score actuel (float pour l'incrément par deltaTime)
    private int bestScore = 0;     // Meilleur score sauvegardé
    private bool isGameOver = false;

    void Awake()
    {
        // Initialise le singleton
        instance = this;
        audioSource = GetComponent<AudioSource>();

        // Charge le meilleur score depuis les PlayerPrefs (persistant entre les sessions)
        bestScore = PlayerPrefs.GetInt("BestScore", 0);
        Debug.Log("Best Score chargé : " + bestScore);

        // Cache le panel Game Over au démarrage
        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);
    }

    void Start()
    {
        // Lance la musique de fond en boucle
        if (audioSource != null && backgroundMusic != null)
        {
            audioSource.clip = backgroundMusic;
            audioSource.loop = true;
            audioSource.Play();
        }

        // Affiche le meilleur score initial
        if (bestScoreText != null)
            bestScoreText.text = "Best Score : " + bestScore;
    }

    void Update()
    {
        if (isGameOver) return;

        // Incrémente le score automatiquement avec le temps (10 points/seconde)
        score += Time.deltaTime * 10f;

        if (scoreText != null)
            scoreText.text = "Score: " + Mathf.FloorToInt(score);

        // Met à jour et sauvegarde le meilleur score en temps réel
        if (score > bestScore)
        {
            bestScore = Mathf.FloorToInt(score);
            PlayerPrefs.SetInt("BestScore", bestScore);
            PlayerPrefs.Save();
        }

        if (bestScoreText != null)
            bestScoreText.text = "Best Score: " + bestScore;
    }

    // Appelé par le PlayerController quand le joueur touche un obstacle
    public void TriggerGameOver()
    {
        isGameOver = true;

        int currentScore = Mathf.FloorToInt(score);

        // Sauvegarde le meilleur score une dernière fois
        if (currentScore > bestScore)
        {
            bestScore = currentScore;
            PlayerPrefs.SetInt("BestScore", bestScore);
            PlayerPrefs.Save();
        }

        // Affiche le panel Game Over avec les scores finaux
        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);
        if (gameOverScoreText != null)
            gameOverScoreText.text = "Score: " + currentScore;
        if (gameOverBestScoreText != null)
            gameOverBestScoreText.text = "Best: " + bestScore;

        // Arrête la musique et joue le son de Game Over
        if (audioSource != null)
        {
            audioSource.Stop();
            if (gameOverSound != null)
                audioSource.PlayOneShot(gameOverSound);
        }
    }

    // Appelé par CoinCollect quand le joueur ramasse une pièce (+50 points)
    public void AddCoin()
    {
        score += 50f;
        if (scoreText != null)
            scoreText.text = "Score: " + Mathf.FloorToInt(score);
    }

    // Recharge la scène actuelle pour recommencer une partie
    public void RestartGame()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().name
        );
    }
}