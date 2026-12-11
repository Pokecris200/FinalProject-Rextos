using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Persistent singleton that keeps the game progress between scenes:
/// which body parts were collected and which collectibles were already picked up.
/// Place one in every scene; duplicates destroy themselves, so any scene can be played on its own.
/// </summary>
///

[DefaultExecutionOrder(-100)] // Runs before other scripts, so collectibles can query it in Awake.
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    // One bool per BodyPartType value, indexed by the enum's integer value. [head(0), torso(1), arms(2), legs(3)]
    private bool[] _hasBodyPart;

    // IDs of every collectible already picked up, so it doesn't reappear in revisited scenes.
    private readonly HashSet<string> _collectedIds = new HashSet<string>();

    /// <summary>Raised when a pause is requested. The pause menu canvas listens to it.</summary>
    public event Action pauseRequested;
       
    /// <summary>True while the game is paused. Changed through SetPaused.</summary>
    public bool isPaused { get; private set; }

    /// <summary>Raised when the paused state changes. The parameter is the new state.</summary>
    public event Action<bool> pauseStateChanged;

    /// <summary>Raised when a new body part is collected.</summary>
    public event Action<BodyPartType> bodyPartCollected;

    /// <summary>Raised when a collectible ID is recorded as collected.</summary>
    public event Action<string> collectibleCollected;

    [SerializeField] private PlayerController _playerController;

    [SerializeField] private CanvasManager _canvasManager;

   

    private void Awake()
    {
        // Keep only the first instance alive.
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        
        // Sized from the enum itself, so no edits are needed if it grows.
        _hasBodyPart = new bool[Enum.GetValues(typeof(BodyPartType)).Length];

        // Head is the default model, so the player always owns it.
        _hasBodyPart[(int)BodyPartType.Head] = true;

        
        
    }

    /// <summary>Returns true if the given body part was already collected.</summary>
    public bool HasBodyPart(BodyPartType partType)
    {
        return _hasBodyPart[(int)partType];
    }

    /// <summary>Marks a body part as collected. Returns false if it was already collected.</summary>
    public bool TryCollectBodyPart(BodyPartType partType)
    {
        int index = (int)partType;
        if (_hasBodyPart[index])
        {
            return false;
        }

        _hasBodyPart[index] = true;
        if (_playerController != null)
        {
            switch (partType)
            {
                case BodyPartType.Torso:
                    _playerController.GainTorso();
                    break;
                case BodyPartType.Arms:
                    _playerController.GainArms();
                    break;
                default:
                    Debug.Log("Body part doesn't provide new ability");
                    break;
            }
        }

        bodyPartCollected?.Invoke(partType);
        return true;
    }

    /// <summary>Finds the most advanced collected part (highest enum value). False if none.</summary>
    public bool TryGetMostAdvancedBodyPart(out BodyPartType partType)
    {
        for (int i = _hasBodyPart.Length - 1; i >= 0; i--)
        {
            if (_hasBodyPart[i])
            {
                partType = (BodyPartType)i;
                return true;
            }
        }

        partType = default;
        return false;
    }

    /// <summary>Returns true if the collectible with this ID was already picked up.</summary>
    public bool IsCollected(string collectibleId)
    {
        return _collectedIds.Contains(collectibleId);
    }

    /// <summary>Records a collectible as picked up.</summary>
    public void MarkCollected(string collectibleId)
    {
        if (_collectedIds.Add(collectibleId))
        {
            collectibleCollected?.Invoke(collectibleId);
        }
    }

    /// <summary>Resets all collected body parts (keeping only Head) and collectible IDs.</summary>
    public void ResetProgress()
    {
        if (_hasBodyPart == null)
        {
            _hasBodyPart = new bool[Enum.GetValues(typeof(BodyPartType)).Length];
        }
        else
        {
            Array.Clear(_hasBodyPart, 0, _hasBodyPart.Length);
        }

        _hasBodyPart[(int)BodyPartType.Head] = true;
        _collectedIds.Clear();
        SetPaused(false);
    }

    public void RequestPause()
    {
        pauseRequested?.Invoke();
    }

    /// <summary>Updates the paused state and notifies listeners (for example, the player's input).</summary>
    public void SetPaused(bool paused)
    {
        if (isPaused == paused)
        {
            return;
        }

        isPaused = paused;
        pauseStateChanged?.Invoke(paused);
    }

    /// <summary>
    /// Registra al jugador de la escena actual y restaura
    /// las habilidades adquiridas anteriormente.
    /// </summary>
    public void RegisterPlayer(PlayerController playerController)
    {
        if (playerController == null)
            return;

        // Actualizar la referencia al jugador de la escena actual.
        _playerController = playerController;

        // Restaurar la habilidad de rugido.
        if (HasBodyPart(BodyPartType.Torso))
        {
            _playerController.GainTorso();
        }

        // Restaurar la habilidad de arrastre.
        if (HasBodyPart(BodyPartType.Arms))
        {
            _playerController.GainArms();
        }

        Debug.Log("Jugador registrado. Progreso restaurado.");
    }

    /// <summary>Registra el CanvasManager de la escena actual.</summary>
    public void RegisterCanvasManager(CanvasManager canvasManager)
    {
        _canvasManager = canvasManager;
    }

    public void UnregisterCanvasManager(CanvasManager canvasManager)
    {
        if (_canvasManager == canvasManager)
        {
            _canvasManager = null;
        }
    }

    public void UpdateUIRoar(float percentRemain)
    {
        if (_canvasManager != null)
        {
            _canvasManager.UpdateUIRoar(percentRemain);
        }
    }

    public void UpdateUIDisguise(float percentRemain)
    {
        if (_canvasManager != null)
        {
            _canvasManager.UpdateUIDisguise(percentRemain);
        }
    }

    public void UpdateReconstruction(BodyPartType bodyPart)
    {
        if (_canvasManager != null)
        {
            _canvasManager.UpdateReconstruction(bodyPart);
        }
    }

    

}