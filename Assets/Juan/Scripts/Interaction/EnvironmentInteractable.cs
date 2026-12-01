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
        if (!isActiveAndEnabled || !interactionEnabled || data == null)
            return false;

        float distance = Vector3.Distance(
            playerPosition,
            transform.position
        );

        return distance <= interactionDistance;
    }
}   