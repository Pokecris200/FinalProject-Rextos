#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuLevel : MonoBehaviour
{
    [SerializeField]
    private GameObject _pauseMenu, _settings, _controls;
    private ChangeReconstruction _reconstructionDisplay;

    private void Awake()
    {
        _reconstructionDisplay = GetComponent<ChangeReconstruction>();
    }

    public void ReturnToPauseMenu()
    {
        AudioManager.Instance?.PlayButtonClick();
        _pauseMenu.SetActive(true);
        _settings.SetActive(false);
        _controls.SetActive(false);
    }

    public void Controls()
    {
        AudioManager.Instance?.PlayButtonClick();
        _pauseMenu.SetActive(false);
        _controls.SetActive(true);
    }

    public void Settings()
    {
        AudioManager.Instance?.PlayButtonClick();
        _pauseMenu.SetActive(false);
        _settings.SetActive(true);
    }

    public void UpdateReconstructionDisplay(BodyPartType bodyPart)
    {
        _reconstructionDisplay.ObtainBodyPart(bodyPart);
    }
    
}
