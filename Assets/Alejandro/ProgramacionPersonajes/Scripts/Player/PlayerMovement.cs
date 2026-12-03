using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float _speed = 5f;

    private Rigidbody _rigidbody;
    private Vector2 _direction;

    public float Speed
    {
        get => _speed;
        set => _speed = Mathf.Max(0f, value);
    }

    public bool IsMoving => _direction.sqrMagnitude > 0f;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();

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
    }

    public void SetDirection(Vector2 direction)
    {
        _direction = Vector2.ClampMagnitude(direction, 1f);
    }

    private void FixedUpdate()
    {
        // Conservar la velocidad vertical del Rigidbody.
        Vector3 velocity = _rigidbody.linearVelocity;

        // Controlar solamente el movimiento horizontal.
        velocity.x = _direction.x * Speed;
        velocity.z = _direction.y * Speed;

        _rigidbody.linearVelocity = velocity;
    }
}