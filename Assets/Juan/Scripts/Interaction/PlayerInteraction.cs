using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;

public class PlayerInteraction : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private CameraTransitionManager cameraManager;

    private Camera interactionCamera;

    [SerializeField] private InteractionUI interactionUI;

    [Header("Configuracion del Raycast")]
    [SerializeField, Min(1f)] private float raycastDistance = 100f;
    [SerializeField] private LayerMask raycastMask = ~0;

    // Contorno del objeto actualmente seleccionado.
    private InteractableOutline currentOutline;

    private void Awake()
    {
        if (cameraManager == null)
            cameraManager = FindFirstObjectByType<CameraTransitionManager>();

        if (interactionUI == null)
            interactionUI = FindFirstObjectByType<InteractionUI>();
    }

    private void Update()
    {
        Camera activeCamera = cameraManager != null
        ? cameraManager.CurrentCamera
        : Camera.main;

    // Actualizar la camara cuando ocurre una transicion.
    if (interactionCamera != activeCamera)
    {
        ClearHighlight();
        interactionCamera = activeCamera;
    }
        // Validar las referencias necesarias.
        if (Mouse.current == null ||
            interactionCamera == null ||
            interactionUI == null)
        {
            ClearHighlight();
            return;
        }

        // No resaltar objetos mientras el panel este abierto.
        if (interactionUI.IsOpen)
        {
            ClearHighlight();
            return;
        }

        // Evitar interacciones a traves de la interfaz.
        if (EventSystem.current != null &&
            EventSystem.current.IsPointerOverGameObject())
        {
            ClearHighlight();
            return;
        }

        // Detectar el objeto debajo del cursor.
        EnvironmentInteractable interactable =
            GetHoveredInteractable();

        // Si no existe un objeto valido, eliminar el contorno.
        if (interactable == null)
        {
            ClearHighlight();
            return;
        }

        // Actualizar el contorno del objeto seleccionado.
        UpdateHighlight(interactable);

        // Mostrar informacion al hacer clic izquierdo.
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            if (interactable.Data != null)
            {
                AudioManager.Instance?.PlaySFX(SoundId.Voice);
            }

            interactionUI.ShowInformation(interactable.Data);

            ClearHighlight();
        }
    }

    // Detectar objetos interactivos mediante un Raycast.
    private EnvironmentInteractable GetHoveredInteractable()
    {
        Vector2 mousePosition =
            Mouse.current.position.ReadValue();

        Ray ray =
            interactionCamera.ScreenPointToRay(mousePosition);

        if (!Physics.Raycast(
            ray,
            out RaycastHit hit,
            raycastDistance,
            raycastMask,
            QueryTriggerInteraction.Ignore))
        {
            return null;
        }

        EnvironmentInteractable interactable =
            hit.collider.GetComponentInParent<EnvironmentInteractable>();

        if (interactable == null)
            return null;

        // Comprobar la distancia entre el jugador y el objeto.
        if (!interactable.CanInteract(transform.position))
            return null;

        return interactable;
    }

    // Activar el contorno del objeto debajo del cursor.
    private void UpdateHighlight(EnvironmentInteractable interactable)
    {
        InteractableOutline newOutline =
            interactable.GetComponent<InteractableOutline>();

        // Evitar activar repetidamente el mismo contorno.
        if (currentOutline == newOutline)
            return;

        // Desactivar el contorno del objeto anterior.
        ClearHighlight();

        currentOutline = newOutline;

        if (currentOutline != null)
            currentOutline.SetOutline(true);
    }

    // Desactivar el contorno actual.
    private void ClearHighlight()
    {
        if (currentOutline != null)
            currentOutline.SetOutline(false);

        currentOutline = null;
    }

    // Limpiar el contorno si se deshabilita el componente.
    private void OnDisable()
    {
        ClearHighlight();
    }
}