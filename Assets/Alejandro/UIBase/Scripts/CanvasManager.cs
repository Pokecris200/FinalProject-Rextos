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

    [SerializeField] private int _mainMenu = 0;

    
    private int _currentScene;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        _pauseMenu.SetActive(false);
        _gameHUD.SetActive(true);
        _interactionCanvas.SetActive(false);
        _gameOverMenu.SetActive(false);
        _victory1Menu.SetActive(false);
        _victoryTotalDemoMenu.SetActive(false);

        // Obtains current scene for restart function
        _currentScene = SceneManager.GetActiveScene().buildIndex;
    }

    private void OnEnable()
    {
        // The GameManager runs first (execution order), so the instance exists here.
        if (GameManager.Instance != null)
        {
            GameManager.Instance.pauseRequested += OnPauseRequested;
        }
    }

    private void OnDisable()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.pauseRequested -= OnPauseRequested;
        }

        // Never leave the game frozen if this menu is disabled or the scene changes while paused.
        if (_isPaused)
        {
            Resume();
        }
    }

    /// <summary>Hides the menu and restores time. Meant to be called by a UI button.</summary>
    public void Resume()
    {
        if (!_isPaused)
        {
            return;
        }

        _isPaused = false;
        _pauseMenu.SetActive(false);
        _gameHUD.SetActive(true);
        Time.timeScale = 1f;
    }

    // Reacts to the message sent by the GameManager. The pause input only opens the menu.
    private void OnPauseRequested()
    {
        if (_isPaused)
        {
            return;
        }

        _isPaused = true;
        _gameHUD.SetActive(false);
        _pauseMenu.SetActive(true);
        Time.timeScale = 0f;
    }

    public void RestartLevel()
    {
        PrepareExit();
        _gameOverMenu.SetActive(false);
        SceneManager.LoadScene(_currentScene);
    }

    public void ProgressToNextLevel()
    {
        SceneManager.LoadScene(_currentScene + 1);
    }

    public void ReturnMainMenu()
    {
        PrepareExit();
        _victory1Menu.SetActive(false);
        _victoryTotalDemoMenu.SetActive(false);
        SceneManager.LoadScene(_mainMenu);

    }

    private void PrepareExit()
    {
        _pauseMenu.SetActive(false);
        _gameHUD.SetActive(false);
        _interactionCanvas.SetActive(false);
        
    }  

    public void UpdateUIRoar(float percentRemain)
    {
        _HUDManager.UpdateRoarCooldownDisplay(1f - percentRemain);
    }

    public void UpdateUIDisguise(float percentRemain)
    {
        Debug.Log($"Disguise-CanvasManagerReceives:{percentRemain}");
        _HUDManager.UpdatePoseCooldownDisplay(1f-percentRemain);
    }

    public void UpdateReconstruction(BodyPartType bodyPart)
    {
        _reconstructionDisplay.ObtainBodyPart(bodyPart);

    }

    public void FinishGameOver()
    {
        _gameHUD.SetActive(false);
        _gameOverMenu.SetActive(true);
    }

    public void FinishLevel1()
    {
        _gameHUD.SetActive(false);
        _victory1Menu.SetActive(true);
    }

    public void FinishDemo()
    {
        _gameHUD.SetActive(false);
        _victoryTotalDemoMenu.SetActive(true);
    }

}
