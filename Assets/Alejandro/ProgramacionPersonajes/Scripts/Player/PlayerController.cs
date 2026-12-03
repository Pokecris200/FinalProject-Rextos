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
[RequireComponent(typeof(PlayerColorChanger))]
[RequireComponent(typeof(PlayerRoar))]
public class PlayerController : MonoBehaviour
{
    [Header("Input Actions")]
    [SerializeField] private InputActionReference _moveAction;   // Vector2
    [SerializeField] private InputActionReference _dragAction;   // Button (hold to drag)
    [SerializeField] private InputActionReference _disguiseAction;  // Button (hold to change disguise)
    [SerializeField] private InputActionReference _roarAction;  // Button (hold to change disguise)

    private static readonly int SpeedHash = Animator.StringToHash("Speed");
    private static readonly int WalkHash = Animator.StringToHash("Walk");
    private static readonly int RugirHash = Animator.StringToHash("Rugir");
    private static readonly int RoarHash = Animator.StringToHash("Roar");
    private static readonly int PosarHash = Animator.StringToHash("Posar");
    private static readonly int PoseHash = Animator.StringToHash("Pose");
    private static readonly int PushHash = Animator.StringToHash("Push");

    private PlayerMovement _movement;
    private PlayerDragHandler _dragHandler;
    private PlayerDisguiseHandler _disguiseHandler;
    private PlayerColorChanger _colorChanger;
    private PlayerRoar _roar;

    private Animator _activeAnimator;
    private RuntimeAnimatorController _cachedController;
    private readonly HashSet<int> _availableAnimatorParams = new HashSet<int>();


    private void Awake()
    {
        _movement = GetComponent<PlayerMovement>();
        _dragHandler = GetComponent<PlayerDragHandler>();
        _disguiseHandler = GetComponent<PlayerDisguiseHandler>();
        _colorChanger = GetComponent<PlayerColorChanger>();
        _roar = GetComponent<PlayerRoar>();
    }

    private void OnEnable()
    {
        _moveAction.action.performed += OnMovePerformed;
        _moveAction.action.canceled += OnMoveCanceled;
        _dragAction.action.performed += OnDragPerformed;
        _dragAction.action.canceled += OnDragCanceled;
        _disguiseAction.action.performed += OnDisguisePerformed;
        _disguiseAction.action.canceled += OnDisguiseCanceled;
        _roarAction.action.performed += OnRoarPerformed;
        _roarAction.action.canceled += OnRoarCanceled;


        _moveAction.action.Enable();
        _dragAction.action.Enable();
        _disguiseAction.action.Enable();
        _roarAction.action.Enable();
        
    }

    private void OnDisable()
    {
        _moveAction.action.performed -= OnMovePerformed;
        _moveAction.action.canceled -= OnMoveCanceled;
        _dragAction.action.performed -= OnDragPerformed;
        _dragAction.action.canceled -= OnDragCanceled;
        _disguiseAction.action.performed -= OnDisguisePerformed;
        _disguiseAction.action.canceled -= OnDisguiseCanceled;
        _roarAction.action.performed -= OnRoarPerformed;
        _roarAction.action.canceled -= OnRoarCanceled;



        _moveAction.action.Disable();
        _dragAction.action.Disable();
        _disguiseAction.action.Disable();
        _roarAction.action.Disable();
        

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
        // Starting a drag counts as a different input for the disguise action
        _dragHandler.TryStartDrag();
    }

    private void OnDragCanceled(InputAction.CallbackContext context)
    {
        _dragHandler.StopDrag();
    }

    private void OnDisguisePerformed(InputAction.CallbackContext context)
    {
        _movement.SetDirection(Vector2.zero);
        _disguiseHandler.Activate();
    }

    private void OnDisguiseCanceled(InputAction.CallbackContext context)
    {
        _disguiseHandler.Deactivate();
        if (!_roar.IsRoaring)
        {
            _movement.SetDirection(_moveAction.action.ReadValue<Vector2>());
        }
    }

    private void OnRoarPerformed(InputAction.CallbackContext context)
    {
        Debug.Log("Roar activated");
        _movement.SetDirection(Vector2.zero);
        _roar.TryRoar();
    }

    private void OnRoarCanceled(InputAction.CallbackContext context)
    {
        _roar.StopRoaring();
        if (!_disguiseHandler.isDisguiseActive)
        {
            _movement.SetDirection(_moveAction.action.ReadValue<Vector2>());
        }
        Debug.Log("Roar Button released");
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

        if (_availableAnimatorParams.Contains(SpeedHash)) _activeAnimator.SetFloat(SpeedHash, speed);
        if (_availableAnimatorParams.Contains(WalkHash)) _activeAnimator.SetBool(WalkHash, isMoving);
        if (_availableAnimatorParams.Contains(RugirHash)) _activeAnimator.SetBool(RugirHash, isRoaring);
        if (_availableAnimatorParams.Contains(RoarHash)) _activeAnimator.SetBool(RoarHash, isRoaring);
        if (_availableAnimatorParams.Contains(PosarHash)) _activeAnimator.SetBool(PosarHash, isDisguised);
        if (_availableAnimatorParams.Contains(PoseHash)) _activeAnimator.SetBool(PoseHash, isDisguised);
        if (_availableAnimatorParams.Contains(PushHash)) _activeAnimator.SetBool(PushHash, isDragging);
    }

    public bool IsDisguised()
    {
        return _disguiseHandler.isDisguiseActive;
    }

}
