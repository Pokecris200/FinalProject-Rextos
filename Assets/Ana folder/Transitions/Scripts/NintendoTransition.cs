using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class NintendoTransition : MonoBehaviour
{
    public static NintendoTransition Instance;

    [Header("Configuracion")]
    public Material transitionMaterial;
    public string nextScene;

    [Header("Duracion de la transicion")]
    public float closeDuration = 0.6f;
    public float openDuration = 1.2f;
    public float blackDuration = 0.15f;

    [Header("Pruebas")]
    [Tooltip("Solo para pruebas: permite disparar la transicion con la barra espaciadora.")]
    [SerializeField] private bool allowSpacebarDebug = false;

    private bool isTransitioning = false;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        if (transitionMaterial != null)
            transitionMaterial.SetFloat("_P", 1f);
    }

    private void Update()
    {
        if (!allowSpacebarDebug)
            return;

        bool pressed = false;

#if ENABLE_INPUT_SYSTEM
        pressed = UnityEngine.InputSystem.Keyboard.current != null
            && UnityEngine.InputSystem.Keyboard.current.spaceKey.wasPressedThisFrame;
#elif ENABLE_LEGACY_INPUT_MANAGER
        pressed = Input.GetKeyDown(KeyCode.Space);
#endif

        if (pressed)
        {
            ChangeScene(nextScene);
        }
    }

    public void ChangeScene(string sceneName)
    {
        if (isTransitioning || transitionMaterial == null)
            return;

        if (string.IsNullOrEmpty(sceneName) ||
            !Application.CanStreamedLevelBeLoaded(sceneName))
        {
            Debug.LogError("Escena no encontrada: " + sceneName);
            return;
        }

        StartCoroutine(TransitionByName(sceneName));
    }

    public void ChangeScene(int sceneBuildIndex)
    {
        if (isTransitioning || transitionMaterial == null)
            return;

        if (sceneBuildIndex < 0 || sceneBuildIndex >= SceneManager.sceneCountInBuildSettings)
        {
            Debug.LogError("Indice de escena fuera de rango en Build Settings: " + sceneBuildIndex);
            return;
        }

        StartCoroutine(TransitionByIndex(sceneBuildIndex));
    }

    private IEnumerator TransitionByName(string sceneName)
    {
        isTransitioning = true;

        // Cerrar la escena actual.
        yield return AnimateProgress(1f, 0f, closeDuration);

        // Mantener la pantalla negra.
        yield return new WaitForSecondsRealtime(blackDuration);

        // Cargar la siguiente escena.
        yield return SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Single);

        yield return null;

        // Abrir la nueva escena.
        yield return AnimateProgress(0f, 1f, openDuration);

        isTransitioning = false;
    }

    private IEnumerator TransitionByIndex(int sceneBuildIndex)
    {
        isTransitioning = true;

        // Cerrar la escena actual.
        yield return AnimateProgress(1f, 0f, closeDuration);

        // Mantener la pantalla negra.
        yield return new WaitForSecondsRealtime(blackDuration);

        // Cargar la siguiente escena.
        yield return SceneManager.LoadSceneAsync(sceneBuildIndex, LoadSceneMode.Single);

        yield return null;

        // Abrir la nueva escena.
        yield return AnimateProgress(0f, 1f, openDuration);

        isTransitioning = false;
    }

    private IEnumerator AnimateProgress(float start, float end, float duration)
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;

            float t = Mathf.Clamp01(elapsed / duration);
            float progress = Mathf.Lerp(start, end, t);

            transitionMaterial.SetFloat("_P", progress);

            yield return null;
        }

        transitionMaterial.SetFloat("_P", end);
    }

    private void OnApplicationQuit()
    {
        if (transitionMaterial != null)
            transitionMaterial.SetFloat("_P", 1f);
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            if (transitionMaterial != null)
                transitionMaterial.SetFloat("_P", 1f);

            Instance = null;
        }
    }
}
