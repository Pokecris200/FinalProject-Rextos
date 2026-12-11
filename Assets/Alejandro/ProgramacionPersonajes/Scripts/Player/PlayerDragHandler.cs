using UnityEngine;


// Finds a nearby IDraggable and moves it along with the player,
// keeping the offset (direction and distance) it had when the drag started.

[RequireComponent(typeof(CharacterController))]
public class PlayerDragHandler : MonoBehaviour
{
    [SerializeField] private float _detectionRadius = 2f;
    [SerializeField] private LayerMask _draggableLayers = ~0;

    [Tooltip("Maximum speed used to close the gap between the object and its target position.")]
    [SerializeField] private float _maxFollowSpeed = 10f;

    [Tooltip("Minimum horizontal movement speed required for the object drag sound to play.")]
    [SerializeField, Min(0f)] private float _moveSoundSpeedThreshold = 0.1f;

    private CharacterController _characterController;
    private IDraggable _currentDraggable;
    private Vector3 _dragOffset; // World-space offset from the player to the object at grab time.
    private Vector3 _lastDraggedPosition;
    private bool _isDragSoundPlaying;

    public bool isDragging => _currentDraggable != null;

    private void OnDisable()
    {
        StopDragSound();
    }

    private void Awake()
    {
        _characterController = GetComponent<CharacterController>();
    }

    private void OnValidate()
    {
        _detectionRadius = Mathf.Max(0f, _detectionRadius);
        _maxFollowSpeed = Mathf.Max(0f, _maxFollowSpeed);

    }

    // Grabs the closest draggable in range. Returns true if one was grabbed.
    public bool TryStartDrag()
    {
        if (isDragging)
        {
            return false;
        }

        //Looks for draggable objects within reach
        Collider[] hits = Physics.OverlapSphere(
            transform.position, _detectionRadius, _draggableLayers, QueryTriggerInteraction.Ignore);

        IDraggable closest = null;
        float closestSqrDistance = float.MaxValue; //Used to check closest draggable object.

        foreach (Collider hit in hits)
        {
            IDraggable candidate = hit.GetComponentInParent<IDraggable>();
            if (candidate == null)
            {
                continue;
            }

            //Calculates distance to each draggable object within the reach...
            float sqrDistance = (candidate.DragRigidbody.position - transform.position).sqrMagnitude;
            // and stores the shortest distance among all of them to drag that object
            if (sqrDistance < closestSqrDistance) 
            {
                closestSqrDistance = sqrDistance;
                closest = candidate;
            }
        }
        // If no draggable object is within reach, exits early
        if (closest == null)
        {
            return false;
        }

        // Store the offset once; it is never recalculated while dragging.
        _dragOffset = closest.DragRigidbody.position - transform.position;
        _currentDraggable = closest;
        _lastDraggedPosition = closest.DragRigidbody.position;
        _isDragSoundPlaying = false;
        _currentDraggable.OnDragStarted();
        Physics.IgnoreCollision(_characterController, _currentDraggable.DragCollider, true);
        return true;
    }

    //Releases the current object (it stays frozen where it is).
    public void StopDrag()
    {
        if (!isDragging)
        {
            return;
        }

        StopDragSound();
        _currentDraggable.OnDragEnded();
        Physics.IgnoreCollision(_characterController, _currentDraggable.DragCollider, false);
        _currentDraggable = null;
    }

    private void FixedUpdate()
    {
        if (!isDragging)
        {
            return;
        }

        Rigidbody draggedBody = _currentDraggable.DragRigidbody;
        Vector3 currentPosition = draggedBody.position;
        Vector3 targetPosition = transform.position + _dragOffset;
        

        // Correction that closes the gap to the target. It is clamped so a blocked object
        // (wall, slope mismatch) never builds up a huge velocity.Using fixedDeltaTime for
        // physics simulation purposes
        Vector3 correction = (targetPosition - currentPosition) / Time.fixedDeltaTime;
        correction = Vector3.ClampMagnitude(correction, _maxFollowSpeed);

        

        // Match the player's velocity and add the clamped correction.
        draggedBody.linearVelocity = _characterController.velocity + correction;

        float horizontalSpeed = new Vector2(
            currentPosition.x - _lastDraggedPosition.x,
            currentPosition.z - _lastDraggedPosition.z).magnitude / Time.fixedDeltaTime;
        _lastDraggedPosition = currentPosition;

        UpdateDragSound(horizontalSpeed > _moveSoundSpeedThreshold);
    }

    private void UpdateDragSound(bool isMovingObject)
    {
        if (isMovingObject == _isDragSoundPlaying)
        {
            return;
        }

        _isDragSoundPlaying = isMovingObject;
        if (_isDragSoundPlaying)
        {
            AudioManager.Instance?.StartLoop(SoundId.MoveObject);
        }
        else
        {
            AudioManager.Instance?.StopLoop(SoundId.MoveObject);
        }
    }

    private void StopDragSound()
    {
        if (!_isDragSoundPlaying)
        {
            return;
        }

        _isDragSoundPlaying = false;
        AudioManager.Instance?.StopLoop(SoundId.MoveObject);
    }
}
