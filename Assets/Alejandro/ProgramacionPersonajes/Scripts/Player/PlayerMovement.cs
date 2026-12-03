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

    // Ground surface touched during the last Move(), used to detect slopes that are too steep.
    private Vector3 _groundNormal = Vector3.up;
    private bool _isGrounded;

    private CharacterController _characterController;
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

    private void Awake()
    {
        _characterController = GetComponent<CharacterController>();

        // Default to 0f to prevent "erasure" of small movements.
        _characterController.minMoveDistance = 0f;

        // Permitir el movimiento vertical y la gravedad.
        _rigidbody.constraints &=
            ~RigidbodyConstraints.FreezePositionY;

        // Evitar que el personaje se vuelque.
        _rigidbody.constraints |=
            RigidbodyConstraints.FreezeRotationX |
            RigidbodyConstraints.FreezeRotationZ;
    }

    private void OnValidate()
    {
        _speed = Mathf.Max(0f, _speed);
        _gravity = Mathf.Max(0f, _gravity);
        _slideSpeed = Mathf.Max(0f, _slideSpeed);
    }

    //Sets the movement direction. X will be mapped to world X, Y will be mapped to world Z
    public void SetDirection(Vector2 direction)
    {
        _direction = Vector2.ClampMagnitude(direction, 1f);
    }

    private void Update()
    {
        // Convert the 2D input to the horizontal plane (Y stays at 0).
        Vector3 horizontalVelocity = new Vector3(_direction.x, 0f, _direction.y) * speed;
        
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

}
