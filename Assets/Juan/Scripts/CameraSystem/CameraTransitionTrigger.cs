using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class CameraTransitionTrigger : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private CameraTransitionManager cameraManager;
    [SerializeField] private Transform player;

    [Header("Camara de destino")]
    [SerializeField] private int targetCameraIndex = 1;

    private void OnTriggerEnter(Collider other)
    {
        // Verificar que el objeto detectado sea el jugador.
        if (player == null || cameraManager == null)
            return;

        if (other.transform == player ||
            other.transform.IsChildOf(player))
        {
            // Activar la camara correspondiente al nivel.
            cameraManager.SwitchCamera(targetCameraIndex);
        }
    }
}