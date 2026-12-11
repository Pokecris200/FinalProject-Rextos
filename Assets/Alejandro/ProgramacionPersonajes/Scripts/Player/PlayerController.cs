using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Reads the InputSystem actions and forwards them to the player components.
/// It contains no gameplay logic of its own.
/// </summary>
[RequireComponent(typeof(PlayerMovement))]
[RequireComponent(typeof(PlayerDragHandler))]
[RequireComponent(typeof(PlayerDisguiseHandler))]
[RequireComponent(typeof(PlayerRoar))]
public class PlayerController : MonoBehaviour
{
    [Header("Input Actions")]
    [SerializeField] private InputActionReference _moveAction;   // Vector2
    [SerializeField] private InputActionReference _dragAction;   // Button (hold to drag)
    [SerializeField] private InputActionReference _disguiseAction;  // Button (hold to change disguise)
    [SerializeField] private InputActionReference _roarAction;  // Button (hold to roar) - pending change into press
    [SerializeField] private InputActionReference _pauseAction; //Button (press to open pause menu)
    private bool _hasTorso, _hasArms;
    private bool isPaused;

    private static readonly int speedHash = Animator.StringToHash("Speed");
    private static readonly int walkHash = Animator.StringToHash("Walk");
    private static readonly int rugirHash = Animator.StringToHash("Rugir");
    private static readonly int roarHash = Animator.StringToHash("Roar");
    private static readonly int posarHash = Animator.StringToHash("Posar");
    private static readonly int poseHash = Animator.StringToHash("Pose");
    private static readonly int pushHash = Animator.StringToHash("Push");

    private PlayerMovement _movement;
    private PlayerDragHandler _dragHandler;
    private PlayerDisguiseHandler _disguiseHandler;
    private PlayerRoar _roar;

    private Animator _activeAnimator;
    private RuntimeAnimatorController _cachedController;
    private readonly HashSet<int> _availableAnimatorParams = new HashSet<int>();


    private void Awake()
    {
        _movement = GetComponent<PlayerMovement>();
        _dragHandler = GetComponent<PlayerDragHandler>();
        _disguiseHandler = GetComponent<PlayerDisguiseHandler>();
        _roar = GetComponent<PlayerRoar>();
    }

    private void Start()
    {
        // Registrar este jugador en el GameManager persistente.
        if (GameManager.Instance != null)
        {
            GameManager.Instance.RegisterPlayer(this);
        }
        else
        {
            Debug.LogError("No se encontro el GameManager.");
        }
    }

    private void Update()
    {
        if (GameManager.Instance == null)
            return;

        if (_roar.IsOnCooldown)
        {
            GameManager.Instance.UpdateUIRoar(_roar.cooldownRemaining);
        }
        else
        {
            GameManager.Instance.UpdateUIRoar(0);
        }

        if (_disguiseHandler.IsOnCooldown)
        {
            GameManager.Instance.UpdateUIDisguise(_disguiseHandler.cooldownRemaining);
        }
        else
        {
            GameManager.Instance.UpdateUIDisguise(0);
        }
    }

    private void OnEnable()
    {
        _moveAction.action.performed += OnMovePerformed;
        _moveAction.action.canceled += OnMoveCanceled;
        _disguiseAction.action.performed += OnDisguisePerformed;
        _disguiseAction.action.canceled += OnDisguiseCanceled;

        _pauseAction.action.performed += OnPausePerformed;


        _moveAction.action.Enable();
        _disguiseAction.action.Enable();
        _pauseAction.action.Enable();
        _roar.RoarEnded += OnRoarEnded;

        if (_hasTorso)
        {
            _roarAction.action.performed -= OnRoarPerformed;
            _roarAction.action.performed += OnRoarPerformed;

            _roarAction.action.Enable();
        }

        if (_hasArms)
        {
            _dragAction.action.performed += OnDragPerformed;
            _dragAction.action.canceled += OnDragCanceled;

            _dragAction.action.Enable();
        }
        isPaused = false;
        if (GameManager.Instance != null)
        {
            GameManager.Instance.pauseStateChanged += OnPauseStateChanged;
            isPaused = GameManager.Instance.isPaused;
        }
        SetGameplayActionsEnabled(!isPaused);

    }

    private void OnDisable()
    {
        _moveAction.action.performed -= OnMovePerformed;
        _moveAction.action.canceled -= OnMoveCanceled;
        _disguiseAction.action.performed -= OnDisguisePerformed;
        _disguiseAction.action.canceled -= OnDisguiseCanceled;

        _pauseAction.action.performed -= OnPausePerformed;

        _moveAction.action.Disable();
        _disguiseAction.action.Disable();
        _roar.RoarEnded -= OnRoarEnded;

        if (GameManager.Instance != null)
        {
            GameManager.Instance.pauseStateChanged -= OnPauseStateChanged;
        }

        if (_hasTorso)
        {
            _roarAction.action.performed -= OnRoarPerformed;

            _roarAction.action.Disable();
        }

        if (_hasArms)
        {
            _dragAction.action.performed -= OnDragPerformed;
            _dragAction.action.canceled -= OnDragCanceled;

            _dragAction.action.Disable();
        }

        SetGameplayActionsEnabled(false);
        _pauseAction.action.Disable();

    }

    /// <summary>
    /// Enables or disables move, drag and color. Disabling an action that is being held
    /// cancels it, which runs the matching "canceled" handler (stop moving, release, restore color).
    /// </summary>
    private void SetGameplayActionsEnabled(bool isEnabled)
    {
        if (isEnabled)
        {
            _moveAction.action.Enable();
            _disguiseAction.action.Enable();

            if (_hasTorso)
            {
                _roarAction.action.Enable();
            }

            if (_hasArms)
            {
                _dragAction.action.Enable();
            }

        }
        else
        {
            _moveAction.action.Disable();
            _disguiseAction.action.Disable();
            
            if (_hasTorso)
            {
                _roarAction.action.Disable();
            }

            if (_hasArms)
            {
                _dragAction.action.Disable();
            }
        }
    }


    private void OnPauseStateChanged(bool isPaused)
    {
        SetGameplayActionsEnabled(!isPaused);
    }

    private void OnMovePerformed(InputAction.CallbackContext context)
    {
        if (! (_disguiseHandler.isDisguiseActive || _roar.IsRoaring) )
        {
            Vector2 direction = context.ReadValue<Vector2>();
            _movement.SetDirection(direction);
        }
    }

    private void OnMoveCanceled(InputAction.CallbackContext context)
    {
        _movement.SetDirection(Vector2.zero);
    }

    private void OnDragPerformed(InputAction.CallbackContext context)
    {
        if (_hasArms)
        {
            _dragHandler.TryStartDrag();
        }
    }

    private void OnDragCanceled(InputAction.CallbackContext context)
    {
        if (_hasArms)
        {
            _dragHandler.StopDrag();
        }
    }

    private void OnDisguisePerformed(InputAction.CallbackContext context)
    {
        if (!_disguiseHandler.IsOnCooldown) { 
            _movement.SetDirection(Vector2.zero);
            _disguiseHandler.Activate();
        }
    }

    private void OnDisguiseCanceled(InputAction.CallbackContext context)
    {
        if ((!_disguiseHandler.IsOnCooldown) && _disguiseHandler.isDisguiseActive)
        {
            _disguiseHandler.Deactivate();
            if (!_roar.IsRoaring)
            {
                _movement.SetDirection(_moveAction.action.ReadValue<Vector2>());
            }
        }
    }

    private void OnRoarPerformed(InputAction.CallbackContext context)
    {
        if (_hasTorso && !_roar.IsRoaring && !_roar.IsOnCooldown)
        {
            if (_disguiseHandler.isDisguiseActive)
            {
                _disguiseHandler.NotifyOtherInput();
            }

            Debug.Log("Roar activated");
            _movement.SetDirection(Vector2.zero);
            _roar.TryRoar();
        }
    }

    private void OnRoarEnded()
    {
        if (!isPaused && !_disguiseHandler.isDisguiseActive)
        {
            _movement.SetDirection(_moveAction.action.ReadValue<Vector2>());
        }
    }

    private void LateUpdate()
    {
        UpdateActiveModelAnimator();
    }

    private void UpdateActiveModelAnimator()
    {
        if (_activeAnimator == null || !_activeAnimator.gameObject.activeInHierarchy)
        {
            _activeAnimator = GetComponentInChildren<Animator>(false);
            _cachedController = null;
        }

        if (_activeAnimator == null || _activeAnimator.runtimeAnimatorController == null)
        {
            return;
        }

        if (_cachedController != _activeAnimator.runtimeAnimatorController)
        {
            _cachedController = _activeAnimator.runtimeAnimatorController;
            _availableAnimatorParams.Clear();

            foreach (AnimatorControllerParameter param in _activeAnimator.parameters)
            {
                _availableAnimatorParams.Add(param.nameHash);
            }
        }

        bool isDisguised = _disguiseHandler.isDisguiseActive;
        bool isRoaring = _roar.IsRoaring;
        bool isDragging = _dragHandler.isDragging;
        bool isMoving = _movement.isMoving && !isDisguised && !isRoaring;
        float speed = isMoving ? _movement.currentSpeed : 0f;

        if (_availableAnimatorParams.Contains(speedHash)) _activeAnimator.SetFloat(speedHash, speed);
        if (_availableAnimatorParams.Contains(walkHash)) _activeAnimator.SetBool(walkHash, isMoving);
        if (_availableAnimatorParams.Contains(rugirHash)) _activeAnimator.SetBool(rugirHash, isRoaring);
        if (_availableAnimatorParams.Contains(roarHash)) _activeAnimator.SetBool(roarHash, isRoaring);
        if (_availableAnimatorParams.Contains(posarHash)) _activeAnimator.SetBool(posarHash, isDisguised);
        if (_availableAnimatorParams.Contains(poseHash)) _activeAnimator.SetBool(poseHash, isDisguised);
        if (_availableAnimatorParams.Contains(pushHash)) _activeAnimator.SetBool(pushHash, isDragging);
    }

    public bool IsDisguised()
    {
        return _disguiseHandler.isDisguiseActive;
    }

    public void GainTorso()
    {
        // Evita desbloquear la habilidad más de una vez.
        if (_hasTorso)
            return;

        _hasTorso = true;

        // Si el controlador está activo, habilita el rugido inmediatamente.
        // Si está desactivado, OnEnable se encargará de habilitarlo.
        if (isActiveAndEnabled)
        {
            _roarAction.action.performed -= OnRoarPerformed;
            _roarAction.action.performed += OnRoarPerformed;

            if (!isPaused)
            {
                _roarAction.action.Enable();
            }
        }

        Debug.Log("Torso adquirido: habilidad de rugido desbloqueada.");
    }

    public void GainArms()
    {
        // Evitar desbloqueos y suscripciones duplicadas.
        if (_hasArms)
            return;

        _hasArms = true;

        // Habilitar la habilidad si el controlador esta activo.
        if (isActiveAndEnabled)
        {
            _dragAction.action.performed += OnDragPerformed;
            _dragAction.action.canceled += OnDragCanceled;

            _dragAction.action.Enable();
        }

        Debug.Log("Brazos adquiridos: habilidad de arrastre desbloqueada.");
    }

    private void OnPausePerformed(InputAction.CallbackContext context)
    {
        // The manager sends the message; the pause menu decides what to show.
        if (GameManager.Instance != null)
        {
            GameManager.Instance.RequestPause();
        }
    }
}
