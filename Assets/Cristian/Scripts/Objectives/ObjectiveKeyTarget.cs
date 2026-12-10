using UnityEngine;

/// <summary>
/// Permite conectar cualquier KeyCollectible directamente a un cambio de objetivo
/// añadiendo este componente en la lista "_targets" de la llave (sin depender de IDs en texto).
/// </summary>
public class ObjectiveKeyTarget : KeyTarget
{
    [SerializeField] private ObjectiveManager objectiveManager;
    [SerializeField] private ObjectiveData targetObjective;

    public override void OnKeyCollected()
    {
        if (objectiveManager == null)
        {
            objectiveManager = FindFirstObjectByType<ObjectiveManager>(FindObjectsInactive.Include);
        }

        if (objectiveManager == null)
        {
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
    }
}
