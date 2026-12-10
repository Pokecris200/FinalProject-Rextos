#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuLevel : MonoBehaviour
{
    [Tooltip("Scene to load when returning to main menu. In case main menu scene changes")]
    [SerializeField] private int _mainMenu = 0;
    private int _currentScene;
    [SerializeField]
    private GameObject _pauseMenu, _settings, _controls;
    private ChangeReconstruction _reconstructionDisplay;

    private void Awake()
    {
        _currentScene = SceneManager.GetActiveScene().buildIndex;
        _reconstructionDisplay = GetComponent<ChangeReconstruction>();
    }

    public void ReturnToPauseMenu()
    {
        _pauseMenu.SetActive(true);
        _settings.SetActive(false);
        _controls.SetActive(false);
    }

    public void RestartLevel()
    {
        _pauseMenu.SetActive(false);
        SceneManager.LoadScene(_currentScene);
    }

    public void Controls()
    {
        _pauseMenu.SetActive(false);
        _controls.SetActive(true);
    }

    public void Settings()
    {
        _pauseMenu.SetActive(false);
        _settings.SetActive(true);
    }

    public void ReturnMainMenu()
    {

        SceneManager.LoadScene(_mainMenu);

    }

    public void UpdateReconstructionDisplay(BodyPartType bodyPart)
    {
        _reconstructionDisplay.ObtainBodyPart(bodyPart);
    }
    
}
