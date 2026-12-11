using System;
using System.Collections.Generic;
using UnityEngine;

public enum ObjectiveAdvanceCondition
{
    ManualOrTriggerZone,
    CollectibleById,
    SpecificBodyPart,
    AnyBodyPart
}

[Serializable]
public class ObjectiveStep
{
    [Tooltip("Objetivo que se muestra en el HUD mientras este paso está activo.")]
    public ObjectiveData objective;

    [Tooltip("Qué evento completa este paso y avanza al siguiente objetivo de la lista.")]
    public ObjectiveAdvanceCondition advanceOn = ObjectiveAdvanceCondition.ManualOrTriggerZone;

    [Tooltip("Usado cuando Advance On = CollectibleById (debe coincidir con el _collectibleId del coleccionable).")]
    public string requiredCollectibleId;

    [Tooltip("Usado cuando Advance On = SpecificBodyPart.")]
    public BodyPartType requiredBodyPart = BodyPartType.Torso;
}

/// <summary>
/// Administra la secuencia de objetivos actuales de una escena y actualiza el HUDController.
/// </summary>
public class ObjectiveManager : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private HUDController hudController;

    [Header("Secuencia de objetivos del nivel")]
    [SerializeField] private List<ObjectiveStep> steps = new List<ObjectiveStep>();

    private int _currentStepIndex = -1;
    private ObjectiveData _currentObjective;

    public ObjectiveData CurrentObjective => _currentObjective;
    public int CurrentStepIndex => _currentStepIndex;

    private void Awake()
    {
        if (hudController == null)
        {
            hudController = FindFirstObjectByType<HUDController>(FindObjectsInactive.Include);
        }
    }

    private void OnEnable()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.collectibleCollected += OnCollectibleCollected;
            GameManager.Instance.bodyPartCollected += OnBodyPartCollected;
        }
    }

    private void OnDisable()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.collectibleCollected -= OnCollectibleCollected;
            GameManager.Instance.bodyPartCollected -= OnBodyPartCollected;
        }
    }

    private void Start()
    {
        if (hudController == null)
        {
            hudController = FindFirstObjectByType<HUDController>(FindObjectsInactive.Include);
        }

        // Suscribirse aquí también por si GameManager se inicializó después.
        if (GameManager.Instance != null)
        {
            GameManager.Instance.collectibleCollected -= OnCollectibleCollected;
            GameManager.Instance.collectibleCollected += OnCollectibleCollected;
            GameManager.Instance.bodyPartCollected -= OnBodyPartCollected;
            GameManager.Instance.bodyPartCollected += OnBodyPartCollected;
        }

        if (steps.Count == 0)
        {
            return;
        }

        // Si algún paso ya fue cumplido en una visita previa a la escena, avanzamos hasta el actual.
        int startIndex = 0;
        while (startIndex < steps.Count - 1 && IsStepAlreadyCompleted(steps[startIndex]))
        {
            startIndex++;
        }

        // Respetar si un KeyTarget (OnAlreadyCollected) ya adelantó el objetivo antes de Start.
        if (_currentStepIndex < startIndex)
        {
            ApplyStep(startIndex);
        }
        else if (_currentObjective != null)
        {
            PushToHUD(_currentObjective);
        }
    }

    /// <summary>
    /// Activa directamente un objetivo específico. Si pertenece a la lista de pasos,
    /// sincroniza el índice actual (sin retroceder salvo que allowBackward sea true).
    /// </summary>
    public void SetObjective(ObjectiveData objective, bool allowBackward = false)
    {
        if (objective == null)
        {
            return;
        }

        int foundIndex = FindStepIndex(objective);
        if (foundIndex >= 0)
        {
            if (!allowBackward && foundIndex <= _currentStepIndex)
            {
                return;
            }

            ApplyStep(foundIndex);
            return;
        }

        _currentObjective = objective;
        PushToHUD(objective);
    }

    /// <summary>
    /// Marca como completado un objetivo específico y avanza al siguiente paso si coincide con el actual.
    /// </summary>
    public void CompleteObjective(ObjectiveData completedObjective)
    {
        if (completedObjective == null)
        {
            return;
        }

        int index = FindStepIndex(completedObjective);
        if (index >= 0 && index == _currentStepIndex)
        {
            AdvanceToNextObjective();
        }
    }

    /// <summary>Avanza al siguiente objetivo de la secuencia del nivel.</summary>
    public void AdvanceToNextObjective()
    {
        if (steps.Count == 0)
        {
            return;
        }

        int nextIndex = _currentStepIndex + 1;
        if (nextIndex < steps.Count)
        {
            ApplyStep(nextIndex);
        }
    }

    private void OnCollectibleCollected(string collectibleId)
    {
        if (!HasValidCurrentStep())
        {
            return;
        }

        ObjectiveStep current = steps[_currentStepIndex];
        if (current.advanceOn == ObjectiveAdvanceCondition.CollectibleById
            && !string.IsNullOrEmpty(current.requiredCollectibleId)
            && string.Equals(current.requiredCollectibleId, collectibleId, StringComparison.Ordinal))
        {
            AdvanceToNextObjective();
        }
    }

    private void OnBodyPartCollected(BodyPartType partType)
    {
        if (!HasValidCurrentStep())
        {
            return;
        }

        ObjectiveStep current = steps[_currentStepIndex];
        if (current.advanceOn == ObjectiveAdvanceCondition.AnyBodyPart
            || (current.advanceOn == ObjectiveAdvanceCondition.SpecificBodyPart && current.requiredBodyPart == partType))
        {
            AdvanceToNextObjective();
        }
    }

    private bool IsStepAlreadyCompleted(ObjectiveStep step)
    {
        if (GameManager.Instance == null || step == null)
        {
            return false;
        }

        switch (step.advanceOn)
        {
            case ObjectiveAdvanceCondition.CollectibleById:
                return !string.IsNullOrEmpty(step.requiredCollectibleId)
                    && GameManager.Instance.IsCollected(step.requiredCollectibleId);

            case ObjectiveAdvanceCondition.SpecificBodyPart:
                return GameManager.Instance.HasBodyPart(step.requiredBodyPart);

            default:
                return false;
        }
    }

    private void ApplyStep(int index)
    {
        if (index < 0 || index >= steps.Count)
        {
            return;
        }

        _currentStepIndex = index;
        _currentObjective = steps[index].objective;

        if (_currentObjective != null)
        {
            PushToHUD(_currentObjective);
        }
    }

    private void PushToHUD(ObjectiveData objective)
    {
        if (hudController == null)
        {
            hudController = FindFirstObjectByType<HUDController>(FindObjectsInactive.Include);
        }

        if (hudController != null && objective != null)
        {
            hudController.UpdateObjectiveDisplayDescription(objective.Description);
        }
    }

    private int FindStepIndex(ObjectiveData objective)
    {
        for (int i = 0; i < steps.Count; i++)
        {
            if (steps[i].objective == objective)
            {
                return i;
            }
        }
        return -1;
    }

    private bool HasValidCurrentStep()
    {
        return _currentStepIndex >= 0 && _currentStepIndex < steps.Count;
    }
}
