using UnityEngine;
using TMPro;

public class InteractionUI : MonoBehaviour
{
    [Header("Panel de informacion")]
    [SerializeField] private GameObject interactionPanel;

    [Header("Elementos de texto")]
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text authorText;
    [SerializeField] private TMP_Text yearText;
    [SerializeField] private TMP_Text descriptionText;

    // Indica si el panel esta abierto.
    public bool IsOpen => interactionPanel.activeSelf;

    private void Start()
    {
        // Ocultar el panel al iniciar la partida.
        ClosePanel();
    }

    public void ShowInformation(InteractableData data)
    {
        if (data == null)
            return;

        // Actualizar los textos con los datos del objeto.
        titleText.text = data.ObjectName;
        authorText.text = "Autor: " + data.Author;
        yearText.text = "Año: " + data.Year;
        descriptionText.text = data.Description;

        // Mostrar el panel de informacion.
        interactionPanel.SetActive(true);
    }

    public void ClosePanel()
    {
        // Ocultar el panel de informacion.
        interactionPanel.SetActive(false);
    }
}