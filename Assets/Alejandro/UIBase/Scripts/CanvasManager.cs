using System;
using UnityEngine;

public class CanvasManager : MonoBehaviour
{
    [SerializeField] private ChangeReconstruction _reconstructionDisplay;
    [SerializeField] private MenuLevel _pauseManager;
    [SerializeField] private HUDController _HUDManager;

    [SerializeField] private GameObject _pauseMenu, _gameHUD, _interactionCanvas;

    private bool _isPaused;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        _pauseMenu.SetActive(false);
        _gameHUD.SetActive(true);
        // Keep InteractionCanvas active so InteractionUI can toggle InteractionPanel on/off.
        _interactionCanvas.SetActive(true);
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
        GameManager.Instance?.SetPaused(false);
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
        GameManager.Instance?.SetPaused(true);
    }

    public void UIRoarUpdate(float percentRemain)
    {
        _HUDManager.UpdateRoarCooldownDisplay(1f - percentRemain);
    }

    public void UIDisguiseUpdate(float percentRemain)
    {
        Debug.Log($"Disguise-CanvasManagerReceives:{percentRemain}");
        _HUDManager.UpdatePoseCooldownDisplay(1f-percentRemain);
    }

    public void ReconstructionUpdate(BodyPartType bodyPart)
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
}
