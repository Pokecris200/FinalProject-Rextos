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
        TrySwitchCamera(other);
    }

    private void OnTriggerStay(Collider other)
    {
        TrySwitchCamera(other);
    }

    private void TrySwitchCamera(Collider other)
    {
        // Verificar que el objeto detectado sea el jugador.
        if (player == null || cameraManager == null)
            return;

        bool isPlayer = other.transform == player
            || other.transform.IsChildOf(player)
            || (other.attachedRigidbody != null && other.attachedRigidbody.transform == player);

        if (isPlayer)
        {
            // Activar la camara correspondiente al nivel.
            cameraManager.SwitchCamera(targetCameraIndex);
        }
    }
}