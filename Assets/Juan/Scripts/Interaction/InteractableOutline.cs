using UnityEngine;
using UnityEngine.Rendering;

[DisallowMultipleComponent]
[RequireComponent(typeof(MeshFilter))]
public class InteractableOutline : MonoBehaviour
{
    [Header("Material del contorno")]
    [SerializeField] private Material outlineMaterial;

    [Header("Configuracion de pruebas")]
    [SerializeField] private bool showOutlineOnStart = false;

    private GameObject outlineObject;

    private void Awake()
    {
        CreateOutline();
    }

    private void Start()
    {
        SetOutline(showOutlineOnStart);
    }

    private void CreateOutline()
    {
        MeshFilter originalMesh = GetComponent<MeshFilter>();

        // Comprobar que existan la malla y el material.
        if (originalMesh.sharedMesh == null ||
            outlineMaterial == null)
        {
            Debug.LogWarning(
                "No se pudo crear el Outline de " + gameObject.name,
                this
            );

            return;
        }

        // Crear un objeto hijo para el contorno.
        outlineObject = new GameObject("OutlineMesh");

        outlineObject.transform.SetParent(transform, false);

        outlineObject.layer = gameObject.layer;

        // Utilizar la misma geometria del objeto original.
        MeshFilter outlineMeshFilter =
            outlineObject.AddComponent<MeshFilter>();

        outlineMeshFilter.sharedMesh = originalMesh.sharedMesh;

        // Asignar el material del contorno.
        MeshRenderer outlineRenderer =
            outlineObject.AddComponent<MeshRenderer>();

        outlineRenderer.sharedMaterial = outlineMaterial;

        // Evitar que el contorno genere o reciba sombras.
        outlineRenderer.shadowCastingMode =
            ShadowCastingMode.Off;

        outlineRenderer.receiveShadows = false;

        // Mantener el contorno oculto inicialmente.
        outlineObject.SetActive(false);
    }

    // Activar o desactivar el contorno.
    public void SetOutline(bool visible)
    {
        if (outlineObject == null)
            return;

        outlineObject.SetActive(visible);
    }

    private void OnDisable()
    {
        SetOutline(false);
    }
}