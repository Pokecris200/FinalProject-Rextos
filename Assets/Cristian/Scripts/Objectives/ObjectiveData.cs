using UnityEngine;

[CreateAssetMenu(
    fileName = "NewObjectiveData",
    menuName = "Rextos/Objectives/Objective Data"
)]
public class ObjectiveData : ScriptableObject
{
    [Header("Identificador clave")]
    [SerializeField] private string objectiveId;

    [Header("Texto que se muestra en el HUD")]
    [SerializeField, TextArea(2, 5)]
    private string description;

    public string ObjectiveId => objectiveId;
    public string Description => description;
}
