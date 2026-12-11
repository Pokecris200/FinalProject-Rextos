using UnityEngine;

/// <summary>
/// Base class for anything a key can affect (doors, bridges, platforms...).
/// Each target type decides what happens when its key is collected.
/// </summary>
public abstract class KeyTarget : MonoBehaviour
{
    /// <summary>
    /// Called when the key is collected, and also when the scene loads with the key already collected.
    /// It can run before this object's own Awake, so it must not depend on it.
    /// </summary>
    public abstract void OnKeyCollected();
}
