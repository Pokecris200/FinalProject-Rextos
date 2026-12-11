using UnityEngine;

/// <summary>
/// Per-scene music trigger. Place one in each level or menu scene and assign its AudioClip.
/// Keeps scene music decoupled from AudioManager so each teammate can configure their level independently.
/// </summary>
public class LevelMusic : MonoBehaviour
{
    [SerializeField] private AudioClip levelMusic;
    [SerializeField] private bool restartIfSameTrack;

    private void Start()
    {
        if (AudioManager.Instance == null || levelMusic == null)
        {
            return;
        }

        AudioManager.Instance.PlayMusic(levelMusic, restartIfSameTrack);
    }
}
