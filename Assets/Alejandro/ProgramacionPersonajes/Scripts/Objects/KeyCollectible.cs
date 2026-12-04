using System;
using UnityEngine;

/// <summary>
/// Collectible key. When collected, every associated target (1 to 3) reacts
/// according to its own type. The key and its targets live in the same scene.
/// </summary>
public class KeyCollectible : CollectibleBase
{
    private const int MinTargets = 1;
    private const int MaxTargets = 3;

    [Tooltip("Objects affected by this key (1 to 3), for example doors.")]
    [SerializeField] private KeyTarget[] _targets;

    protected override void OnValidate()
    {
        base.OnValidate();

        // Keeps the list within the design limit.
        if (_targets != null && _targets.Length > MaxTargets)
        {
            Array.Resize(ref _targets, MaxTargets);
        }

        if (_targets == null || _targets.Length < MinTargets)
        {
            Debug.LogWarning($"{name}: a key needs at least {MinTargets} target.", this);
            return;
        }

        foreach (KeyTarget target in _targets)
        {
            if (target == null)
            {
                Debug.LogWarning($"{name}: a key target is not assigned.", this);
                break;
            }
        }
    }

    private void Start()
    {
        // Only runs if the key was not already collected (otherwise it is deactivated in Awake).
        if (_targets == null || _targets.Length < MinTargets)
        {
            Debug.LogError($"{name}: this key has no targets.", this);
        }
    }

    protected override bool OnCollected(GameObject collector)
    {
        ActivateTargets();
        return true;
    }

    // On reload, the key is gone but its targets must already be in their "unlocked" state.
    protected override void OnAlreadyCollected()
    {
        ActivateTargets();
    }

    /// <summary>Tells every assigned target that its key was collected.</summary>
    private void ActivateTargets()
    {
        if (_targets == null)
        {
            return;
        }

        foreach (KeyTarget target in _targets)
        {
            if (target != null)
            {
                target.OnKeyCollected();
            }
        }
    }
}