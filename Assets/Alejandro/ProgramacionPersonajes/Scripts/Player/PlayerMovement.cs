using UnityEngine;

/// <summary>
/// Moves the character on the horizontal plane with a CharacterController.
/// Vertical movement only comes from gravity, slopes and steps.
/// The player slides down slopes steeper than the controller's slope limit.
[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    // Small downward velocity kept while grounded so the controller stays glued to the ground
    // (going downhill, and keeping isGrounded stable).
    private const float groundingVelocity = -2f;
    
    [SerializeField] private float _speed = 5f;

    [Tooltip("Gravity strength in m/s². Used as a positive value.")]
    [SerializeField] private float _gravity = 20f;

    [Tooltip("Speed at which the player slides down slopes above the slope limit.")]
    [SerializeField] private float _slideSpeed = 6f;

    [Tooltip("Rotation speed in degrees per second when turning toward movement input.")]
    [SerializeField] private float _rotationSpeed = 720f;

    // Ground surface touched during the last Move(), used to detect slopes that are too steep.
    private Vector3 _groundNormal = Vector3.up;
    private bool _isGrounded;

    private CharacterController _characterController;
    private CameraTransitionManager _cameraManager;
    private Vector2 _direction;
    private float _verticalVelocity;

    // Movement speed. Negative values are clamped to zero
    public float speed
    {
        get => _speed;
        set => _speed = Mathf.Max(0f, value);
    }

    // Note: True while the movement input is not zero.
    public bool isMoving => _direction.sqrMagnitude > 0f;

    // Current commanded horizontal speed (0 when idle).
    public float currentSpeed => _direction.magnitude * speed;

    private void Awake()
    {
        _characterController = GetComponent<CharacterController>();
        _cameraManager = FindFirstObjectByType<CameraTransitionManager>();

        // Default to 0f to prevent "erasure" of small movements.
        _characterController.minMoveDistance = 0f;
    }

    private void OnValidate()
    {
        _speed = Mathf.Max(0f, _speed);
        _gravity = Mathf.Max(0f, _gravity);
        _slideSpeed = Mathf.Max(0f, _slideSpeed);
        _rotationSpeed = Mathf.Max(0f, _rotationSpeed);
    }

    //Sets the movement direction. 
    public void SetDirection(Vector2 direction)
    {
        _direction = Vector2.ClampMagnitude(direction, 1f);
    }

    private void Update()
    {
        // Convert the 2D input to the horizontal plane relative to the active camera.
        Vector3 moveDirection = GetHorizontalMoveDirection();
        Vector3 horizontalVelocity = moveDirection * speed;

        if (moveDirection.sqrMagnitude > 0.0001f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(moveDirection, Vector3.up);
            transform.rotation = Quaternion.RotateTowards(
                transform.rotation,
                targetRotation,
                _rotationSpeed * Time.deltaTime
            );
        }
        
        // Gravity, with a small constant push while grounded.
        if (_characterController.isGrounded && _verticalVelocity < 0f)
        {
            _verticalVelocity = groundingVelocity;
        }
        _verticalVelocity -= _gravity * Time.deltaTime;

        // Slide down when the ground touched last frame is steeper than the slope limit.
        Vector3 slideVelocity = Vector3.zero;
        if (_isGrounded && Vector3.Angle(Vector3.up, _groundNormal) > _characterController.slopeLimit)
        {
            // Direction that points down along the slope surface.
            Vector3 downSlope = Vector3.ProjectOnPlane(Vector3.down, _groundNormal).normalized;
            slideVelocity = downSlope * _slideSpeed;
        }

        // Reset; OnControllerColliderHit refills it during Move for the next frame.
        _isGrounded = false;

        Vector3 velocity = horizontalVelocity + slideVelocity + Vector3.up * _verticalVelocity;
        _characterController.Move(velocity * Time.deltaTime);
    }

    // Called by Unity for every surface the controller touches while moving.
    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        // Only upward-facing surfaces count as ground (ignores walls and ceilings).
        if (hit.normal.y > 0.1f)
        {
            _groundNormal = hit.normal;
            _isGrounded = true;
        }
    }

    //Calculates the orientation for movement calculations, based on camera perspective
    private Vector3 GetHorizontalMoveDirection()
    {
        //Identifies current camera. Defaults to Camera.main if there is no CameraManager or it loses track of the current camera.
        Camera activeCamera = (_cameraManager != null && _cameraManager.CurrentCamera != null)
            ? _cameraManager.CurrentCamera
            : Camera.main;

        //Returns the current movement orientations if no camera is found as active camera
        if (activeCamera == null)
        {
            return new Vector3(_direction.x, 0f, _direction.y);
        }


        Vector3 forward = activeCamera.transform.forward;
        forward.y = 0f;
        if (forward.sqrMagnitude < 0.0001f)
        {
            forward = activeCamera.transform.up;
            forward.y = 0f;
        }
        forward.Normalize();

        Vector3 right = activeCamera.transform.right;
        right.y = 0f;
        right.Normalize();

        return right * _direction.x + forward * _direction.y;
    }

}
