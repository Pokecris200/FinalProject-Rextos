using System;
using System.Collections.Generic;
using UnityEngine;

public class PlayerRoar : MonoBehaviour
{
    [Header("Rugido")]
    [SerializeField] private float _roarDuration = 1.0f;
    [SerializeField] private float _cooldownDuration = 5f;
    [SerializeField] private float _detectionRadius = 6f;
    [SerializeField] private LayerMask _roarLayers = ~0;

    [Header("VFX de Onda Expansiva")]
    [SerializeField] private RoarShockwaveVFX _shockwavePrefab;
    [SerializeField] private Vector3 _shockwaveOffset = new Vector3(0f, 0.25f, 0f);
    [SerializeField] private float _shockwaveDuration = 0.55f;

    public event Action RoarEnded;

    private float _roarTimer;
    private float _cooldownTimer;

    public float cooldownRemaining
    {
        get => _cooldownDuration > 0f ? Mathf.Clamp01(_cooldownTimer / _cooldownDuration) : 0f;
    }

    private bool _isRoaring;

    public bool IsRoaring => _isRoaring;

    public bool IsOnCooldown { get; private set; }

    private void OnValidate()
    {
        _roarDuration = Mathf.Max(0.1f, _roarDuration);
        _detectionRadius = Mathf.Max(0f, _detectionRadius);
        _cooldownDuration = Mathf.Max(0f, _cooldownDuration);
        _shockwaveDuration = Mathf.Max(0.1f, _shockwaveDuration);
    }

    private void Update()
    {
        if (_isRoaring)
        {
            _roarTimer -= Time.deltaTime;
            if (_roarTimer <= 0f)
            {
                StopRoaring();
            }
        }

        if (!IsOnCooldown)
        {
            return;
        }

        // Count down; the flag stays true until the cooldown time has passed.
        _cooldownTimer -= Time.deltaTime;
        if (_cooldownTimer <= 0f)
        {
            _cooldownTimer = 0f;
            IsOnCooldown = false;
        }
    }

    /// <summary>Plays roar SFX + shockwave VFX, starts cooldown, and stuns enemies in range.</summary>
    public bool TryRoar()
    {
        if (_isRoaring || IsOnCooldown)
        {
            return false;
        }

        _isRoaring = true;
        _roarTimer = _roarDuration;

        if (_cooldownDuration > 0f)
        {
            IsOnCooldown = true;
            _cooldownTimer = _cooldownDuration;
        }

        AudioManager.Instance?.PlaySFX(SoundId.Roar);
        SpawnShockwave();

        Collider[] hits = Physics.OverlapSphere(
            transform.position, _detectionRadius, _roarLayers, QueryTriggerInteraction.Ignore);

        if (hits == null || hits.Length == 0)
        {
            Debug.Log("No enemy in range for roar");
            return false;
        }

        // Stuns each unique enemy in range of the roar.
        HashSet<EnemyAI> scaredEnemies = new HashSet<EnemyAI>();
        foreach (Collider hit in hits)
        {
            EnemyAI candidate = hit.GetComponentInParent<EnemyAI>();
            if (candidate == null || !scaredEnemies.Add(candidate))
            {
                continue;
            }

            Debug.Log($"Rugido: aturdiendo a {candidate.name}");
            candidate.GetScared();
        }

        return scaredEnemies.Count > 0;
    }

    private void SpawnShockwave()
    {
        if (_shockwavePrefab == null)
        {
            return;
        }

        RoarShockwaveVFX wave = Instantiate(
            _shockwavePrefab,
            transform.position + _shockwaveOffset,
            Quaternion.identity);
        wave.Initialize(_detectionRadius, _shockwaveDuration);
    }

    /// <summary>Ends the active roar state and notifies listeners.</summary>
    public void StopRoaring()
    {
        if (!_isRoaring)
        {
            return;
        }

        _isRoaring = false;
        _roarTimer = 0f;
        RoarEnded?.Invoke();
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1f, 0.78f, 0.25f, 0.45f);
        Gizmos.DrawWireSphere(transform.position, _detectionRadius);
    }
}
