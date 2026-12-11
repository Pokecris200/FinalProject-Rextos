using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CanvasManager : MonoBehaviour
{
    [SerializeField] private ChangeReconstruction _reconstructionDisplay;
    [SerializeField] private MenuLevel _pauseManager;
    [SerializeField] private HUDController _HUDManager;

    [SerializeField] private GameObject _pauseMenu, _gameHUD, _interactionCanvas, _gameOverMenu, _victory1Menu, _victoryTotalDemoMenu;

    private bool _isPaused;
    private bool _isEndScreenActive;

    [SerializeField] private int _mainMenu = 0;

    private int _currentScene;
    private string _nextSceneOverride;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        if (_pauseMenu != null) _pauseMenu.SetActive(false);
        if (_gameHUD != null) _gameHUD.SetActive(true);
        // Keep InteractionCanvas active so InteractionUI can toggle InteractionPanel on/off.
        if (_interactionCanvas != null) _interactionCanvas.SetActive(true);
        if (_gameOverMenu != null) _gameOverMenu.SetActive(false);
        if (_victory1Menu != null) _victory1Menu.SetActive(false);
        if (_victoryTotalDemoMenu != null) _victoryTotalDemoMenu.SetActive(false);

        // Obtains current scene for restart function
        _currentScene = SceneManager.GetActiveScene().buildIndex;
    }

    private void OnEnable()
    {
        // The GameManager runs first (execution order), so the instance exists here.
        if (GameManager.Instance != null)
        {
            GameManager.Instance.RegisterCanvasManager(this);
            GameManager.Instance.pauseRequested += OnPauseRequested;
        }
    }

    private void OnDisable()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.pauseRequested -= OnPauseRequested;
            GameManager.Instance.UnregisterCanvasManager(this);
        }

        // Never leave the game frozen if this menu is disabled or the scene changes while paused or on an end screen.
        if (_isPaused || _isEndScreenActive)
        {
            _isPaused = false;
            _isEndScreenActive = false;
            Time.timeScale = 1f;
            GameManager.Instance?.SetPaused(false);
        }
    }

    /// <summary>Hides the menu and restores time. Meant to be called by a UI button.</summary>
    public void Resume()
    {
        if (!_isPaused)
        {
            return;
        }

        AudioManager.Instance?.PlayButtonClick();
        _isPaused = false;
        if (_pauseMenu != null) _pauseMenu.SetActive(false);
        if (_gameHUD != null) _gameHUD.SetActive(true);
        Time.timeScale = 1f;
        GameManager.Instance?.SetPaused(false);
    }

    // Reacts to the message sent by the GameManager. The pause input only opens the menu.
    private void OnPauseRequested()
    {
        if (_isPaused || _isEndScreenActive)
        {
            return;
        }

        _isPaused = true;
        if (_gameHUD != null) _gameHUD.SetActive(false);
        if (_pauseMenu != null) _pauseMenu.SetActive(true);
        Time.timeScale = 0f;
        GameManager.Instance?.SetPaused(true);
    }

    public void RestartLevel()
    {
        AudioManager.Instance?.PlayButtonClick();
        AudioManager.Instance?.RestoreMusicVolume();
        PrepareExit();
        GameManager.Instance?.ResetProgress();
        LoadSceneWithTransition(_currentScene);
    }

    public void ProgressToNextLevel()
    {
        AudioManager.Instance?.PlayButtonClick();
        AudioManager.Instance?.RestoreMusicVolume();
        PrepareExit();

        if (!string.IsNullOrEmpty(_nextSceneOverride) && Application.CanStreamedLevelBeLoaded(_nextSceneOverride))
        {
            LoadSceneWithTransition(_nextSceneOverride);
            return;
        }

        int nextBuildIndex = _currentScene + 1;
        if (nextBuildIndex >= 0 && nextBuildIndex < SceneManager.sceneCountInBuildSettings)
        {
            LoadSceneWithTransition(nextBuildIndex);
        }
        else
        {
            Debug.LogWarning($"CanvasManager: no hay siguiente escena en Build Settings (indice {nextBuildIndex}). Volviendo al menu principal.");
            GameManager.Instance?.ResetProgress();
            LoadSceneWithTransition(_mainMenu);
        }
    }

    public void ReturnMainMenu()
    {
        AudioManager.Instance?.PlayButtonClick();
        AudioManager.Instance?.RestoreMusicVolume();
        PrepareExit();
        GameManager.Instance?.ResetProgress();
        LoadSceneWithTransition(_mainMenu);
    }

    private void PrepareExit()
    {
        _isPaused = false;
        _isEndScreenActive = false;
        Time.timeScale = 1f;
        GameManager.Instance?.SetPaused(false);

        if (_pauseMenu != null) _pauseMenu.SetActive(false);
        if (_gameHUD != null) _gameHUD.SetActive(false);
        if (_interactionCanvas != null) _interactionCanvas.SetActive(false);
        if (_gameOverMenu != null) _gameOverMenu.SetActive(false);
        if (_victory1Menu != null) _victory1Menu.SetActive(false);
        if (_victoryTotalDemoMenu != null) _victoryTotalDemoMenu.SetActive(false);
    }

    private void LoadSceneWithTransition(int buildIndex)
    {
        if (NintendoTransition.Instance != null && NintendoTransition.Instance.transitionMaterial != null)
        {
            NintendoTransition.Instance.ChangeScene(buildIndex);
        }
        else
        {
            SceneManager.LoadScene(buildIndex);
        }
    }

    private void LoadSceneWithTransition(string sceneName)
    {
        if (NintendoTransition.Instance != null && NintendoTransition.Instance.transitionMaterial != null)
        {
            NintendoTransition.Instance.ChangeScene(sceneName);
        }
        else
        {
            SceneManager.LoadScene(sceneName);
        }
    }

    public void UpdateUIRoar(float percentRemain)
    {
        if (_HUDManager != null)
        {
            _HUDManager.UpdateRoarCooldownDisplay(1f - percentRemain);
        }
    }

    public void UpdateUIDisguise(float percentRemain)
    {
        Debug.Log($"Disguise-CanvasManagerReceives:{percentRemain}");
        if (_HUDManager != null)
        {
            _HUDManager.UpdatePoseCooldownDisplay(1f - percentRemain);
        }
    }

    public void UpdateReconstruction(BodyPartType bodyPart)
    {
        if (_reconstructionDisplay != null)
        {
            _reconstructionDisplay.ObtainBodyPart(bodyPart);
        }
        if (_HUDManager != null)
        {
            _HUDManager.ObtainBodyPart(bodyPart);
        }
    }

    public void FinishGameOver()
    {
        ShowEndScreen(_gameOverMenu);
    }

    public void FinishLevel1()
    {
        FinishLevel1(null);
    }

    public void FinishLevel1(string nextSceneName)
    {
        _nextSceneOverride = nextSceneName;
        ShowEndScreen(_victory1Menu);
    }

    public void FinishDemo()
    {
        _nextSceneOverride = null;
        ShowEndScreen(_victoryTotalDemoMenu);
    }

    private void ShowEndScreen(GameObject targetScreen)
    {
        if (_isEndScreenActive)
        {
            return;
        }

        _isEndScreenActive = true;
        _isPaused = false;

        if (_pauseMenu != null) _pauseMenu.SetActive(false);
        if (_gameHUD != null) _gameHUD.SetActive(false);
        if (_interactionCanvas != null) _interactionCanvas.SetActive(false);

        if (targetScreen != null)
        {
            targetScreen.SetActive(true);
        }

        Time.timeScale = 0f;
        GameManager.Instance?.SetPaused(true);
    }

}
