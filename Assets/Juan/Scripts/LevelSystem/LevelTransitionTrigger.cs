using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(BoxCollider))]
public class LevelTransitionTrigger : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private Transform player;

    [Header("Escena de destino")]
    [SerializeField] private string nextSceneName = "Nivel 2Ka";

    [Header("Requisitos de acceso")]
    [SerializeField] private BodyPartType requiredBodyPart = BodyPartType.Torso;

    // Evita cargar la escena varias veces.
    private bool isLoading = false;

    private void OnTriggerEnter(Collider other)
    {
        if (isLoading || player == null)
            return;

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

        // Verificar que la escena este disponible.
        if (!Application.CanStreamedLevelBeLoaded(nextSceneName))
        {
            Debug.LogError("Escena no disponible: " + nextSceneName);
            return;
        }

        // Cargar el siguiente nivel.
        isLoading = true;

        Debug.Log("Cargando siguiente nivel: " + nextSceneName);

        SceneManager.LoadScene(nextSceneName);
    }
}