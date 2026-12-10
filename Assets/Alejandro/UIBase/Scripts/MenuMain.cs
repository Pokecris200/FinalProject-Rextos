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
        SceneManager.LoadScene(startingScene);
    }

    public void ExitGame()
    {
#if UNITY_EDITOR
        EditorApplication.ExitPlaymode();
#else
        Application.Quit();
#endif
    }

    public void ReturnToMenu()
    {
        credits.SetActive(false);
        settings.SetActive(false);
        controls.SetActive(false);
        menu.SetActive(true);
    }

    public void Credits()
    {
        menu.SetActive(false);
        credits.SetActive(true);
    }

    public void Settings()
    {
        menu.SetActive(false);
        settings.SetActive(true);
    }

    public void Controls()
    {
        menu.SetActive(false);
        controls.SetActive(true);
    }

}
