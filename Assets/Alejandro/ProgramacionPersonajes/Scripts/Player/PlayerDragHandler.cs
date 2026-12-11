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

    private CharacterController _characterController;
    private IDraggable _currentDraggable;
    private Vector3 _dragOffset; // World-space offset from the player to the object at grab time.

    public bool isDragging => _currentDraggable != null; 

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
        Vector3 targetPosition = transform.position + _dragOffset;
        

        // Correction that closes the gap to the target. It is clamped so a blocked object
        // (wall, slope mismatch) never builds up a huge velocity.Using fixedDeltaTime for
        // physics simulation purposes
        Vector3 correction = (targetPosition - draggedBody.position) / Time.fixedDeltaTime;
        correction = Vector3.ClampMagnitude(correction, _maxFollowSpeed);

        

        // Match the player's velocity and add the clamped correction.
        draggedBody.linearVelocity = _characterController.velocity + correction;
    }
}
