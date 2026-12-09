#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuLevel : MonoBehaviour
{
    [Tooltip("Scene to load when returning to main menu. In case main menu scene changes")]
    [SerializeField] private int mainMenu = 0;
    private int currentScene;
    [SerializeField]
    private GameObject pauseMenu, settings, controls;

    private void Awake()
    {
        currentScene = SceneManager.GetActiveScene().buildIndex;
    }

    public void OpenPauseMenu()
    {
        pauseMenu.SetActive(true);
        Time.timeScale = 0;
    }

    public void ClosePauseMenu()
    {
        pauseMenu.SetActive(false);
        Time.timeScale = 1;
    }

    public void ReturnToPauseMenu()
    {
        pauseMenu.SetActive(true);
        settings.SetActive(false);
        controls.SetActive(false);
    }

    public void RestartLevel()
    {
        pauseMenu.SetActive(false);
        SceneManager.LoadScene(currentScene);
    }

    public void Controls()
    {
        pauseMenu.SetActive(false);
        controls.SetActive(true);
    }

    public void Settings()
    {
        pauseMenu.SetActive(false);
        settings.SetActive(true);
    }

    public void ReturnMainMenu()
    {

        SceneManager.LoadScene(mainMenu);

    }

    
}
