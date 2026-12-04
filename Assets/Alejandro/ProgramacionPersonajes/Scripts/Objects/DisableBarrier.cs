using UnityEngine;

/// <summary>
/// A barrier that is removed (disabled) when its "key" is collected.
/// </summary>
public class DisableBarrier : KeyTarget
{
    /// <summary>Disables the barrier, which removes its visuals and collider instantly.</summary>
    public override void OnKeyCollected()
    {
        gameObject.SetActive(false);
    }
}
