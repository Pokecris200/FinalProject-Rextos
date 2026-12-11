using UnityEngine;

[CreateAssetMenu(
    fileName = "NewInteractableData",
    menuName = "Rextos/Interaction/Interactable Data"
)]
public class InteractableData : ScriptableObject
{
    [Header("Informacion general")]

    [SerializeField] private string objectName;

    [SerializeField] private string author;

    [SerializeField] private string year;

    [Header("Descripcion del objeto")]

    [SerializeField, TextArea(3, 10)]
    private string description;

    [Header("Recursos visuales")]

    [SerializeField] private Sprite previewImage;

    // Propiedades de lectura para otros sistemas.
    public string ObjectName => objectName;
    public string Author => author;
    public string Year => year;
    public string Description => description;
    public Sprite PreviewImage => previewImage;
}