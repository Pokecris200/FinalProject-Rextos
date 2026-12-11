using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

/// <summary>
/// Persistent audio service that routes music and SFX through the project's AudioMixer.
/// Place one in any scene (or use its prefab); duplicates destroy themselves so any scene
/// can be tested standalone.
/// </summary>
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Serializable]
    public struct SoundEntry
    {
        public SoundId id;
        public AudioClip clip;
        [Range(0f, 1f)] public float volume;
        [Tooltip("0 = reproducir completo. Mayor a 0 = cortar exactamente a esa duracion en segundos.")]
        [Min(0f)] public float maxDuration;
    }

    private const string MusicPrefKey = "ValueMusic";
    private const string SfxPrefKey = "ValueSFX";

    [Header("Audio Mixer")]
    [SerializeField] private AudioMixer audioMixer;
    [SerializeField] private AudioMixerGroup musicMixerGroup;
    [SerializeField] private AudioMixerGroup sfxMixerGroup;

    [Header("Musica")]
    [SerializeField, Range(0f, 1f)] private float musicBaseVolume = 1f;
    [SerializeField, Min(0f)] private float musicFadeDuration = 0.5f;
    [SerializeField, Range(0f, 1f)] private float gameOverMusicMultiplier = 0.2f;
    [SerializeField, Min(0f)] private float gameOverFadeDuration = 0.4f;

    [Header("Biblioteca de SFX")]
    [SerializeField] private SoundEntry[] soundEntries;

    private AudioSource _musicSource;
    private AudioSource _sfxSource;
    private AudioSource _trimmedSfxSource;

    private readonly Dictionary<SoundId, SoundEntry> _soundMap = new Dictionary<SoundId, SoundEntry>();
    private readonly Dictionary<SoundId, AudioSource> _loopedSources = new Dictionary<SoundId, AudioSource>();

    private Coroutine _musicFadeCoroutine;
    private float _currentMusicMultiplier = 1f;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        BuildSoundMap();
        CreateAudioSources();
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += HandleSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= HandleSceneLoaded;
    }

    private void Start()
    {
        ApplySavedMixerVolumes();
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    private void BuildSoundMap()
    {
        _soundMap.Clear();
        if (soundEntries == null)
        {
            return;
        }

        foreach (SoundEntry entry in soundEntries)
        {
            _soundMap[entry.id] = entry;
        }
    }

    private void CreateAudioSources()
    {
        _musicSource = CreateChannelSource("MusicChannel", musicMixerGroup, true);
        _musicSource.volume = musicBaseVolume;

        _sfxSource = CreateChannelSource("SFXChannel", sfxMixerGroup, false);
        _trimmedSfxSource = CreateChannelSource("TrimmedSFXChannel", sfxMixerGroup, false);
    }

    private AudioSource CreateChannelSource(string channelName, AudioMixerGroup outputGroup, bool loop)
    {
        GameObject child = new GameObject(channelName);
        child.transform.SetParent(transform, false);

        AudioSource source = child.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.loop = loop;
        source.spatialBlend = 0f;
        source.outputAudioMixerGroup = outputGroup;
        return source;
    }

    private void ApplySavedMixerVolumes()
    {
        if (audioMixer == null)
        {
            return;
        }

        ApplyMixerParameter(MusicPrefKey, PlayerPrefs.GetFloat(MusicPrefKey, 1f));
        ApplyMixerParameter(SfxPrefKey, PlayerPrefs.GetFloat(SfxPrefKey, 1f));
    }

    private void ApplyMixerParameter(string parameterName, float normalizedValue)
    {
        float decibels = normalizedValue <= 0.0001f
            ? -80f
            : Mathf.Log10(normalizedValue) * 20f;

        audioMixer.SetFloat(parameterName, decibels);
    }

    private void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        StopAllLoops();
    }

    #region Music

    /// <summary>
    /// Plays level music routed through the Music mixer group.
    /// Keeps the current track playing smoothly if it is already active unless forceRestart is true.
    /// </summary>
    public void PlayMusic(AudioClip clip, bool forceRestart = false)
    {
        if (clip == null)
        {
            StopMusic();
            return;
        }

        if (_musicSource.clip == clip && _musicSource.isPlaying && !forceRestart)
        {
            RestoreMusicVolume();
            return;
        }

        StartMusicTransition(clip, musicFadeDuration);
    }

    /// <summary>Stops the active music track with an optional fade-out.</summary>
    public void StopMusic(float fadeDuration = -1f)
    {
        float duration = fadeDuration < 0f ? musicFadeDuration : fadeDuration;
        StartMusicTransition(null, duration);
    }

    /// <summary>Lowers music volume smoothly (works even when Time.timeScale is 0).</summary>
    public void DuckMusic(float targetMultiplier = -1f, float fadeDuration = -1f)
    {
        float multiplier = targetMultiplier < 0f ? gameOverMusicMultiplier : Mathf.Clamp01(targetMultiplier);
        float duration = fadeDuration < 0f ? gameOverFadeDuration : fadeDuration;

        if (_musicFadeCoroutine != null)
        {
            StopCoroutine(_musicFadeCoroutine);
        }

        _musicFadeCoroutine = StartCoroutine(FadeMusicVolumeRoutine(multiplier, duration));
    }

    /// <summary>Restores music volume back to its normal level.</summary>
    public void RestoreMusicVolume(float fadeDuration = -1f)
    {
        float duration = fadeDuration < 0f ? gameOverFadeDuration : fadeDuration;

        if (_musicFadeCoroutine != null)
        {
            StopCoroutine(_musicFadeCoroutine);
        }

        _musicFadeCoroutine = StartCoroutine(FadeMusicVolumeRoutine(1f, duration));
    }

    private void StartMusicTransition(AudioClip nextClip, float fadeDuration)
    {
        if (_musicFadeCoroutine != null)
        {
            StopCoroutine(_musicFadeCoroutine);
        }

        _musicFadeCoroutine = StartCoroutine(SwitchMusicRoutine(nextClip, fadeDuration));
    }

    private IEnumerator SwitchMusicRoutine(AudioClip nextClip, float fadeDuration)
    {
        float halfFade = fadeDuration * 0.5f;

        if (_musicSource.isPlaying && halfFade > 0f)
        {
            float startVolume = _musicSource.volume;
            float elapsed = 0f;
            while (elapsed < halfFade)
            {
                elapsed += Time.unscaledDeltaTime;
                _musicSource.volume = Mathf.Lerp(startVolume, 0f, elapsed / halfFade);
                yield return null;
            }
        }

        if (nextClip == null)
        {
            _musicSource.Stop();
            _musicSource.clip = null;
            _musicSource.volume = 0f;
            _musicFadeCoroutine = null;
            yield break;
        }

        _currentMusicMultiplier = 1f;
        _musicSource.clip = nextClip;
        _musicSource.Play();

        float targetVolume = musicBaseVolume * _currentMusicMultiplier;
        if (halfFade > 0f)
        {
            float elapsed = 0f;
            _musicSource.volume = 0f;
            while (elapsed < halfFade)
            {
                elapsed += Time.unscaledDeltaTime;
                _musicSource.volume = Mathf.Lerp(0f, targetVolume, elapsed / halfFade);
                yield return null;
            }
        }

        _musicSource.volume = targetVolume;
        _musicFadeCoroutine = null;
    }

    private IEnumerator FadeMusicVolumeRoutine(float targetMultiplier, float duration)
    {
        _currentMusicMultiplier = Mathf.Clamp01(targetMultiplier);
        float startVolume = _musicSource.volume;
        float targetVolume = musicBaseVolume * _currentMusicMultiplier;

        if (duration > 0f)
        {
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                _musicSource.volume = Mathf.Lerp(startVolume, targetVolume, elapsed / duration);
                yield return null;
            }
        }

        _musicSource.volume = targetVolume;
        _musicFadeCoroutine = null;
    }

    #endregion

    #region SFX

    /// <summary>Plays a registered sound effect once.</summary>
    public void PlaySFX(SoundId id)
    {
        if (!_soundMap.TryGetValue(id, out SoundEntry entry) || entry.clip == null)
        {
            Debug.LogWarning($"AudioManager: no hay AudioClip asignado para {id}.", this);
            return;
        }

        float volume = entry.volume > 0f ? entry.volume : 1f;

        if (entry.maxDuration > 0f && entry.maxDuration < entry.clip.length)
        {
            PlayTrimmedClip(entry.clip, volume, entry.maxDuration);
            return;
        }

        _sfxSource.PlayOneShot(entry.clip, volume);
    }

    /// <summary>Plays an arbitrary AudioClip once through the SFX mixer group.</summary>
    public void PlaySFX(AudioClip clip, float volume = 1f)
    {
        if (clip == null)
        {
            return;
        }

        _sfxSource.PlayOneShot(clip, Mathf.Clamp01(volume));
    }

    /// <summary>Convenience method for Unity UI Button onClick events.</summary>
    public void PlayButtonClick()
    {
        PlaySFX(SoundId.Button);
    }

    /// <summary>Stops active loops, ducks the music, and plays the Game Over sound.</summary>
    public void PlayGameOver()
    {
        StopAllLoops();
        DuckMusic(gameOverMusicMultiplier, gameOverFadeDuration);
        PlaySFX(SoundId.GameOver);
    }

    /// <summary>Starts or resumes a looping sound effect (e.g., moving an object).</summary>
    public void StartLoop(SoundId id)
    {
        if (!_soundMap.TryGetValue(id, out SoundEntry entry) || entry.clip == null)
        {
            Debug.LogWarning($"AudioManager: no hay AudioClip asignado para el loop {id}.", this);
            return;
        }

        if (!_loopedSources.TryGetValue(id, out AudioSource source) || source == null)
        {
            source = CreateChannelSource($"Loop_{id}", sfxMixerGroup, true);
            _loopedSources[id] = source;
        }

        source.clip = entry.clip;
        source.volume = entry.volume > 0f ? entry.volume : 1f;

        if (!source.isPlaying)
        {
            source.Play();
        }
    }

    /// <summary>Stops a looping sound effect cleanly.</summary>
    public void StopLoop(SoundId id)
    {
        if (_loopedSources.TryGetValue(id, out AudioSource source) && source != null && source.isPlaying)
        {
            source.Stop();
        }
    }

    /// <summary>Stops all active looping sound effects.</summary>
    public void StopAllLoops()
    {
        foreach (AudioSource source in _loopedSources.Values)
        {
            if (source != null && source.isPlaying)
            {
                source.Stop();
            }
        }
    }

    private void PlayTrimmedClip(AudioClip clip, float volume, float maxDuration)
    {
        _trimmedSfxSource.Stop();
        _trimmedSfxSource.clip = clip;
        _trimmedSfxSource.volume = Mathf.Clamp01(volume);

        double startTime = AudioSettings.dspTime;
        _trimmedSfxSource.PlayScheduled(startTime);
        _trimmedSfxSource.SetScheduledEndTime(startTime + maxDuration);
    }

    #endregion
}
