using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(BoxCollider))]
public class LevelTransitionTrigger : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private Transform player;
    [SerializeField] private CanvasManager canvasManager;

    [Header("Escena de destino")]
    [SerializeField] private string nextSceneName = "Nivel 2Ka";

    [Header("Requisitos de acceso")]
    [SerializeField] private BodyPartType requiredBodyPart = BodyPartType.Torso;

    [Header("Pantalla de Victoria")]
    [SerializeField] private bool showVictoryScreen = true;
    [SerializeField] private bool isFinalLevel = false;

    // Evita activar la salida varias veces.
    private bool isLoading = false;

    private void OnTriggerEnter(Collider other)
    {
        if (isLoading)
            return;

        if (player == null)
        {
            PlayerController pc = other.GetComponentInParent<PlayerController>();
            if (pc != null)
            {
                player = pc.transform;
            }
            else
            {
                return;
            }
        }

        // Comprobar que el objeto detectado sea el jugador.
        bool isPlayer =
            other.transform == player ||
            other.transform.IsChildOf(player) ||
            (other.attachedRigidbody != null &&
             other.attachedRigidbody.transform == player);

        if (!isPlayer)
            return;

        // Verificar que exista el GameManager.
        if (GameManager.Instance == null)
        {
            Debug.LogError("No se encontro el GameManager.");
            return;
        }

        // Comprobar las partes del cuerpo requeridas.
        bool hasHead = GameManager.Instance.HasBodyPart(
            BodyPartType.Head);

        bool hasRequiredPart = GameManager.Instance.HasBodyPart(
            requiredBodyPart);

        if (!hasHead || !hasRequiredPart)
        {
            Debug.Log("Salida bloqueada. Falta adquirir: "
                + requiredBodyPart);

            return;
        }

        if (showVictoryScreen)
        {
            if (canvasManager == null)
            {
                canvasManager = FindFirstObjectByType<CanvasManager>(FindObjectsInactive.Include);
            }

            if (canvasManager != null)
            {
                isLoading = true;
                AudioManager.Instance?.StopAllLoops();

                if (isFinalLevel)
                {
                    Debug.Log("Nivel final completado: mostrando pantalla de Victoria Total.");
                    canvasManager.FinishDemo();
                }
                else
                {
                    Debug.Log("Nivel completado: mostrando pantalla de Victoria.");
                    canvasManager.FinishLevel1(nextSceneName);
                }

                return;
            }
        }

        // Fallback directo si no hay pantalla de victoria configurada.
        if (!Application.CanStreamedLevelBeLoaded(nextSceneName))
        {
            Debug.LogError("Escena no disponible: " + nextSceneName);
            return;
        }

        isLoading = true;

        Debug.Log("Cargando siguiente nivel: " + nextSceneName);

        if (NintendoTransition.Instance != null && NintendoTransition.Instance.transitionMaterial != null)
        {
            NintendoTransition.Instance.ChangeScene(nextSceneName);
        }
        else
        {
            SceneManager.LoadScene(nextSceneName);
        }
    }
}