using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;

public class PlayerInteraction : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private CameraTransitionManager cameraManager;

    private Camera interactionCamera;

    [SerializeField] private InteractionUI interactionUI;

    [Header("Input")]
    [Tooltip("Accion para interactuar (por defecto E en teclado / A-Cruz en mando).")]
    [SerializeField] private InputActionReference interactAction;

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

    private void OnEnable()
    {
        if (interactAction != null && interactAction.action != null)
        {
            interactAction.action.Enable();
        }
    }

    private void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.isPaused)
        {
            ClearHighlight();
            return;
        }

        Camera activeCamera = cameraManager != null
            ? cameraManager.CurrentCamera
            : Camera.main;

        // Actualizar la camara cuando ocurre una transicion.
        if (interactionCamera != activeCamera)
        {
            ClearHighlight();
            interactionCamera = activeCamera;
        }

        if (interactionUI == null)
        {
            ClearHighlight();
            return;
        }

        bool interactButtonPressed = WasInteractButtonPressedThisFrame();

        // Si el panel ya esta abierto, permitir cerrarlo con el mismo boton de interactuar (E / A-Cruz).
        if (interactionUI.IsOpen)
        {
            ClearHighlight();

            if (interactButtonPressed)
            {
                interactionUI.ClosePanel();
            }

            return;
        }

        bool pointerOverUI = EventSystem.current != null &&
            EventSystem.current.IsPointerOverGameObject();

        // 1) Priorizar el objeto bajo el cursor si existe (para soporte con mouse).
        EnvironmentInteractable hoveredInteractable = (!pointerOverUI && Mouse.current != null && interactionCamera != null)
            ? GetHoveredInteractable()
            : null;

        // 2) Si no hay objeto bajo el cursor, detectar el interactuable mas cercano en rango (para E / mando).
        EnvironmentInteractable targetInteractable = hoveredInteractable != null
            ? hoveredInteractable
            : GetClosestInteractableInRange();

        if (targetInteractable == null)
        {
            ClearHighlight();
            return;
        }

        // Actualizar el contorno del objeto seleccionado.
        UpdateHighlight(targetInteractable);

        bool mouseClickedOnHovered = hoveredInteractable != null
            && Mouse.current != null
            && Mouse.current.leftButton.wasPressedThisFrame;

        // Mostrar informacion al presionar E / A (Cruz) o hacer clic izquierdo sobre el objeto.
        if (interactButtonPressed || mouseClickedOnHovered)
        {
            if (targetInteractable.Data != null)
            {
                AudioManager.Instance?.PlaySFX(SoundId.Voice);
            }

            interactionUI.ShowInformation(targetInteractable.Data);

            ClearHighlight();
        }
    }

    private bool WasInteractButtonPressedThisFrame()
    {
        if (interactAction != null && interactAction.action != null && interactAction.action.WasPressedThisFrame())
        {
            return true;
        }

        bool keyboardE = Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame;
        bool gamepadSouth = Gamepad.current != null && Gamepad.current.buttonSouth.wasPressedThisFrame;
        return keyboardE || gamepadSouth;
    }

    // Detectar objetos interactivos mediante un Raycast desde el mouse.
    private EnvironmentInteractable GetHoveredInteractable()
    {
        Vector2 mousePosition = Mouse.current.position.ReadValue();
        Ray ray = interactionCamera.ScreenPointToRay(mousePosition);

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

    // Buscar el objeto interactivo mas cercano dentro de su distancia de interaccion.
    private EnvironmentInteractable GetClosestInteractableInRange()
    {
        EnvironmentInteractable[] allInteractables =
            FindObjectsByType<EnvironmentInteractable>(FindObjectsSortMode.None);

        EnvironmentInteractable closest = null;
        float closestSqrDistance = float.MaxValue;
        Vector2 playerXZ = new Vector2(transform.position.x, transform.position.z);

        foreach (EnvironmentInteractable interactable in allInteractables)
        {
            if (interactable == null || !interactable.CanInteract(transform.position))
                continue;

            Vector2 objXZ = new Vector2(interactable.transform.position.x, interactable.transform.position.z);
            float sqrDist = (objXZ - playerXZ).sqrMagnitude;

            if (sqrDist < closestSqrDistance)
            {
                closestSqrDistance = sqrDist;
                closest = interactable;
            }
        }

        return closest;
    }

    // Activar el contorno del objeto seleccionado.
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
