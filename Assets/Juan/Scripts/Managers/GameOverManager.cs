using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverManager : MonoBehaviour
{
    public static GameOverManager Instance { get; private set; }

    [Header("Interfaz")]
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private CanvasManager canvasManager;

    [Header("Estado de partida - Debug")]
    [SerializeField] private bool isGameOver;

    public bool IsGameOver => isGameOver;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }

        if (canvasManager == null)
        {
            canvasManager = FindFirstObjectByType<CanvasManager>(FindObjectsInactive.Include);
        }
    }

    // Finalizar la partida
    public void TriggerGameOver()
    {
        if (isGameOver)
            return;

        isGameOver = true;

        AudioManager.Instance?.PlayGameOver();

        if (canvasManager == null)
        {
            canvasManager = FindFirstObjectByType<CanvasManager>(FindObjectsInactive.Include);
        }

        if (canvasManager != null)
        {
            canvasManager.FinishGameOver();
        }
        else
        {
            if (gameOverPanel != null)
            {
                gameOverPanel.SetActive(true);
            }

            Time.timeScale = 0f;
            GameManager.Instance?.SetPaused(true);
        }

        Debug.Log("GAME OVER - Jugador atrapado");
    }

    // Reiniciar la partida actual
    public void RestartGame()
    {
        if (canvasManager != null)
        {
            canvasManager.RestartLevel();
            return;
        }

        Time.timeScale = 1f;
        GameManager.Instance?.ResetProgress();
        AudioManager.Instance?.RestoreMusicVolume();

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().name);
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }
}
