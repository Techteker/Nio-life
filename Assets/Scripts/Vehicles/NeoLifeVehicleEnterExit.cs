using UnityEngine;
using NeoLife.Player;

namespace NeoLife.Vehicles
{
    [RequireComponent(typeof(NeoLifeVehicleDriveController))]
    public sealed class NeoLifeVehicleEnterExit : MonoBehaviour
    {
        [SerializeField] private Transform driverSeat;
        [SerializeField] private Transform exitPoint;
        [SerializeField, Min(0.5f)] private float interactionDistance = 3f;
        [SerializeField] private NeoLifeVehicleCameraController vehicleCamera;
        [SerializeField] private NeoLifeCameraFollow playerCamera;

        private NeoLifeVehicleDriveController drive;
        private NeoLifeThirdPersonController currentPlayer;
        private CharacterController playerCollider;
        private Renderer[] playerRenderers;
        private bool playerControllerWasEnabled;

        public bool HasDriver => currentPlayer != null;

        private void Awake()
        {
            drive = GetComponent<NeoLifeVehicleDriveController>();
            if (Camera.main != null)
            {
                if (vehicleCamera == null) vehicleCamera = Camera.main.GetComponent<NeoLifeVehicleCameraController>();
                if (playerCamera == null) playerCamera = Camera.main.GetComponent<NeoLifeCameraFollow>();
            }
        }

        public bool TryEnter(NeoLifeThirdPersonController player)
        {
            if (player == null || HasDriver ||
                Vector3.Distance(player.transform.position, transform.position) > interactionDistance)
                return false;

            currentPlayer = player;
            playerCollider = player.GetComponent<CharacterController>();
            playerRenderers = player.GetComponentsInChildren<Renderer>(true);
            playerControllerWasEnabled = player.enabled;
            player.enabled = false;
            if (playerCollider != null) playerCollider.enabled = false;
            foreach (Renderer renderer in playerRenderers)
                if (renderer != null) renderer.enabled = false;

            player.transform.SetParent(driverSeat != null ? driverSeat : transform, false);
            player.transform.localPosition = Vector3.zero;
            player.transform.localRotation = Quaternion.identity;
            drive.SetDriverPresent(true);

            if (playerCamera != null) playerCamera.enabled = false;
            if (vehicleCamera != null) vehicleCamera.EnterVehicle(transform);
            return true;
        }

        public void Exit()
        {
            if (currentPlayer == null) return;
            drive.SetDriverPresent(false);
            currentPlayer.transform.SetParent(null, true);
            currentPlayer.transform.SetPositionAndRotation(
                exitPoint != null ? exitPoint.position : transform.position + transform.right * 2f,
                Quaternion.Euler(0f, transform.eulerAngles.y, 0f));

            if (playerCollider != null) playerCollider.enabled = true;
            if (playerRenderers != null)
                foreach (Renderer renderer in playerRenderers)
                    if (renderer != null) renderer.enabled = true;
            currentPlayer.enabled = playerControllerWasEnabled;

            if (vehicleCamera != null) vehicleCamera.ExitVehicle(currentPlayer.transform);
            if (playerCamera != null)
            {
                playerCamera.SetTarget(currentPlayer.transform);
                playerCamera.enabled = true;
            }
            currentPlayer = null;
        }
    }
}