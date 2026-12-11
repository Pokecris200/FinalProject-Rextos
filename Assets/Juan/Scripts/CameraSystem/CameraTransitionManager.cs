using UnityEngine;

public class CameraTransitionManager : MonoBehaviour
{
    [Header("Camaras de los niveles")]
    [SerializeField] private Camera[] levelCameras;

    [Header("Camara inicial")]
    [SerializeField] private int initialCameraIndex = 0;

    public Camera CurrentCamera { get; private set; }

    private void Start()
    {
        SwitchCamera(initialCameraIndex);
    }

    // Activa la camara solicitada y desactiva las demas.
    public void SwitchCamera(int cameraIndex)
    {
        if (levelCameras == null ||
            cameraIndex < 0 ||
            cameraIndex >= levelCameras.Length ||
            levelCameras[cameraIndex] == null)
        {
            Debug.LogWarning("Camara no valida.");
            return;
        }

        if (CurrentCamera == levelCameras[cameraIndex])
            return;

        foreach (Camera levelCamera in levelCameras)
        {
            if (levelCamera != null)
                levelCamera.gameObject.SetActive(false);
        }

        CurrentCamera = levelCameras[cameraIndex];
        CurrentCamera.gameObject.SetActive(true);
    }
}