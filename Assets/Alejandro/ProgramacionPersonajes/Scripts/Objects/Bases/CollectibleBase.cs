using UnityEngine;

/// <summary>
/// Base class for every collectible. It handles the shared flow:
/// disappear if already collected, apply the specific effect, record it and destroy itself.
/// </summary>
public abstract class CollectibleBase : MonoBehaviour, ICollectible
{
    // Must be unique across all scenes (for example "torso_scene1").
    [SerializeField] private string _collectibleId;

    private bool _isCollected;

    protected virtual void Awake()
    {
        // If it was collected in a previous visit to this scene, it must not reappear.
        bool alreadyCollected = !string.IsNullOrEmpty(_collectibleId)
            && GameManager.Instance != null
            && GameManager.Instance.IsCollected(_collectibleId);

        if (!alreadyCollected) //if the object hasn't been collected already, finish the process early
        {
            return;
        }

        // Lets subclasses restore the effect of a collectible taken in a previous visit.
        OnAlreadyCollected();

        // Deactivate first so nothing else on this object runs, then remove it.
        gameObject.SetActive(false);
        Destroy(gameObject);

    }

    protected virtual void OnValidate()
    {
        // An empty ID would make this collectible impossible to track between scenes.
        if (string.IsNullOrEmpty(_collectibleId))
        {
            Debug.LogWarning($"{name}: collectible ID is empty.", this);
            return;
        }

        // Prefab assets are not in a scene, so there is nothing to compare against.
        if (!gameObject.scene.IsValid())
        {
            Debug.LogWarning($"{name}: is a prefab, not an object in scene", this);
            return;
        }

        // Two collectibles with the same ID would share their collected state.
        CollectibleBase[] others = FindObjectsByType<CollectibleBase>(
            FindObjectsInactive.Include, FindObjectsSortMode.None);

        foreach (CollectibleBase other in others)
        {
            if (other != this && other._collectibleId == _collectibleId)
            {
                Debug.LogError(
                    $"Duplicate collectible ID \"{_collectibleId}\" on {name} and {other.name}.", this);
                break;
            }
        }

    }

    /// <summary>Shared pickup flow. Subclasses only implement OnCollected.</summary>
    public void Collect(GameObject collector)
    {
        // Guards against two colliders triggering the pickup in the same frame.
        if (_isCollected)
        {
            return;
        }

        // The subclass decides whether the pickup actually happened.
        if (!OnCollected(collector))
        {
            return;
        }

        _isCollected = true;

        if (GameManager.Instance != null && !string.IsNullOrEmpty(_collectibleId))
        {
            GameManager.Instance.MarkCollected(_collectibleId);
        }

        AudioManager.Instance?.PlaySFX(SoundId.Collectible);

        Destroy(gameObject);
    }

    /// <summary>Applies the collectible's effect. Returns true if it was consumed.</summary>
    protected abstract bool OnCollected(GameObject collector);

    /// <summary>
    /// Called in Awake when the scene loads and this collectible was already collected.
    /// Empty by default. It runs before other objects' Awake, so it must not rely on them.
    /// Not needed to be implemented for all subclasses, but each one that does must have its own implementation
    /// </summary>
    protected virtual void OnAlreadyCollected() { }
}