using UnityEngine;

/// <summary>
/// Zona trigger que actualiza el objetivo actual cuando el jugador se acerca por primera vez
/// (por ejemplo, al acercarse a su parte del cuerpo en Nivel 0 o Nivel 2).
/// </summary>
[RequireComponent(typeof(Collider))]
public class ObjectiveZoneTrigger : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private ObjectiveManager objectiveManager;

    [Header("Objetivo a activar")]
    [SerializeField] private ObjectiveData targetObjective;

    [Header("Comportamiento")]
    [SerializeField] private bool triggerOnce = true;

    private bool _hasTriggered;

    private void Reset()
    {
        Collider col = GetComponent<Collider>();
        if (col != null)
        {
            col.isTrigger = true;
        }
    }

    private void Awake()
    {
        if (objectiveManager == null)
        {
            objectiveManager = FindFirstObjectByType<ObjectiveManager>(FindObjectsInactive.Include);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (_hasTriggered && triggerOnce)
        {
            return;
        }

        bool isPlayer = other.CompareTag("Player")
            || other.GetComponentInParent<PlayerController>() != null;

        if (!isPlayer)
        {
            return;
        }

        if (objectiveManager == null)
        {
            objectiveManager = FindFirstObjectByType<ObjectiveManager>(FindObjectsInactive.Include);
        }

        if (objectiveManager == null)
        {
            Debug.LogWarning($"{name}: No se encontró ObjectiveManager en la escena.", this);
            return;
        }

        if (targetObjective != null)
        {
            objectiveManager.SetObjective(targetObjective);
        }
        else
        {
            objectiveManager.AdvanceToNextObjective();
        }

        _hasTriggered = true;

        if (triggerOnce)
        {
            gameObject.SetActive(false);
        }
    }
}
