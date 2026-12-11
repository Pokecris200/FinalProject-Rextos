using UnityEngine;

/// <summary>
/// Controls the luminous particle beacon placed on the level exit doorway.
/// Subtly marks the exit from the start and intensifies once the required body part is collected.
/// </summary>
public class ExitDoorBeacon : MonoBehaviour
{
    [Header("Requisitos de Salida")]
    [SerializeField] private BodyPartType _requiredBodyPart = BodyPartType.Torso;
    [Tooltip("Si es true, las particulas permanecen apagadas hasta recoger la parte del cuerpo requerida.")]
    [SerializeField] private bool _onlyWhenUnlocked = false;

    [Header("Intensidad Bloqueada vs Desbloqueada")]
    [SerializeField] private float _lockedEmissionRate = 16f;
    [SerializeField] private float _unlockedEmissionRate = 45f;
    [SerializeField] private float _lockedLightIntensity = 2.5f;
    [SerializeField] private float _unlockedLightIntensity = 6.5f;

    [Header("Referencias")]
    [SerializeField] private ParticleSystem _mainParticles;
    [SerializeField] private ParticleSystem _sparkleParticles;
    [SerializeField] private Light _beaconLight;

    private float _baseLightIntensity;

    private void Awake()
    {
        if (_mainParticles == null)
        {
            _mainParticles = GetComponent<ParticleSystem>();
        }

        if (_beaconLight == null)
        {
            _beaconLight = GetComponentInChildren<Light>(true);
        }
    }

    private void OnEnable()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.bodyPartCollected += OnBodyPartCollected;
        }
    }

    private void OnDisable()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.bodyPartCollected -= OnBodyPartCollected;
        }
    }

    private void Start()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.bodyPartCollected -= OnBodyPartCollected;
            GameManager.Instance.bodyPartCollected += OnBodyPartCollected;
        }

        bool unlocked = GameManager.Instance != null
            && GameManager.Instance.HasBodyPart(_requiredBodyPart);

        ApplyState(unlocked);
    }

    private void Update()
    {
        if (_beaconLight != null && _beaconLight.enabled)
        {
            // Subtle breathing pulse so the doorway clearly reads as interactive/exit.
            float pulse = 1f + Mathf.Sin(Time.time * 2.5f) * 0.18f;
            _beaconLight.intensity = _baseLightIntensity * pulse;
        }
    }

    private void OnBodyPartCollected(BodyPartType partType)
    {
        if (partType == _requiredBodyPart)
        {
            ApplyState(true);
        }
    }

    public void ApplyState(bool unlocked)
    {
        bool visible = unlocked || !_onlyWhenUnlocked;

        if (_mainParticles != null)
        {
            var emission = _mainParticles.emission;
            emission.enabled = visible;
            emission.rateOverTime = unlocked ? _unlockedEmissionRate : _lockedEmissionRate;

            if (visible && !_mainParticles.isPlaying)
            {
                _mainParticles.Play();
            }
            else if (!visible && _mainParticles.isPlaying)
            {
                _mainParticles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            }
        }

        if (_sparkleParticles != null)
        {
            var emission = _sparkleParticles.emission;
            emission.enabled = visible;
            emission.rateOverTime = unlocked ? (_unlockedEmissionRate * 0.45f) : (_lockedEmissionRate * 0.35f);

            if (visible && !_sparkleParticles.isPlaying)
            {
                _sparkleParticles.Play();
            }
            else if (!visible && _sparkleParticles.isPlaying)
            {
                _sparkleParticles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            }
        }

        if (_beaconLight != null)
        {
            _beaconLight.enabled = visible;
            _baseLightIntensity = unlocked ? _unlockedLightIntensity : _lockedLightIntensity;
            _beaconLight.intensity = _baseLightIntensity;
        }
    }
}
