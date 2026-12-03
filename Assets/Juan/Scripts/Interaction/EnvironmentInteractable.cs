using UnityEngine;

[DisallowMultipleComponent]
public class EnvironmentInteractable : MonoBehaviour
{
    [Header("Informacion del objeto")]
    [SerializeField] private InteractableData data;

    [Header("Configuracion de interaccion")]
    [SerializeField] private bool interactionEnabled = true;

    [SerializeField, Min(0.1f)]
    private float interactionDistance = 3f;

    // Propiedades de lectura.
    public InteractableData Data => data;
    public float InteractionDistance => interactionDistance;

    // Comprueba si el jugador puede interactuar.
    public bool CanInteract(Vector3 playerPosition)
    {
        if (!isActiveAndEnabled ||
            !interactionEnabled ||
            data == null)
        {
            return false;
        }

        // Posicion horizontal del jugador.
        Vector2 playerXZ = new Vector2(
            playerPosition.x,
            playerPosition.z
        );

        // Posicion horizontal del objeto interactivo.
        Vector2 objectXZ = new Vector2(
            transform.position.x,
            transform.position.z
        );

        // Calcular la distancia sin considerar la altura.
        float distance = Vector2.Distance(playerXZ, objectXZ);

        return distance <= interactionDistance;
    }
}   