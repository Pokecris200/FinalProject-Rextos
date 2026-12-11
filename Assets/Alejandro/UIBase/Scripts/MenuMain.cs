#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuMain : MonoBehaviour
{
    [SerializeField] int startingScene = 1;
    [SerializeField] 
    GameObject menu,credits,settings,controls;

    public void PlayGame()
    {
        AudioManager.Instance?.PlayButtonClick();
        GameManager.Instance?.ResetProgress();

        if (NintendoTransition.Instance != null)
        {
            NintendoTransition.Instance.ChangeScene(startingScene);
        }
        else
        {
            SceneManager.LoadScene(startingScene);
        }
    }

    public void ExitGame()
    {
        AudioManager.Instance?.PlayButtonClick();
#if UNITY_EDITOR
        EditorApplication.ExitPlaymode();
#else
        Application.Quit();
#endif
    }

    public void ReturnToMenu()
    {
        AudioManager.Instance?.PlayButtonClick();
        credits.SetActive(false);
        settings.SetActive(false);
        controls.SetActive(false);
        menu.SetActive(true);
    }

    public void Credits()
    {
        AudioManager.Instance?.PlayButtonClick();
        menu.SetActive(false);
        credits.SetActive(true);
    }

    public void Settings()
    {
        AudioManager.Instance?.PlayButtonClick();
        menu.SetActive(false);
        settings.SetActive(true);
    }

    public void Controls()
    {
        AudioManager.Instance?.PlayButtonClick();
        menu.SetActive(false);
        controls.SetActive(true);
    }

}
