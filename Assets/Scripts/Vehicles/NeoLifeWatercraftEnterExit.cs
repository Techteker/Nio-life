using UnityEngine;
using NeoLife.Player;

namespace NeoLife.Vehicles
{
    [RequireComponent(typeof(NeoLifeWatercraftController))]
    public sealed class NeoLifeWatercraftEnterExit : MonoBehaviour
    {
        [SerializeField] private Transform driverSeat;
        [SerializeField] private Transform exitPoint;
        [SerializeField, Min(0.5f)] private float interactionDistance = 3.5f;
        [SerializeField] private NeoLifeVehicleCameraController vehicleCamera;
        [SerializeField] private NeoLifeCameraFollow playerCamera;

        private NeoLifeWatercraftController craft;
        private NeoLifeThirdPersonController currentPlayer;
        private CharacterController playerCollider;
        private Renderer[] playerRenderers;
        private bool playerControllerWasEnabled;

        public bool HasDriver => currentPlayer != null;

        private void Awake()
        {
            craft = GetComponent<NeoLifeWatercraftController>();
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
            craft.SetDriverPresent(true);

            if (playerCamera != null) playerCamera.enabled = false;
            if (vehicleCamera != null) vehicleCamera.EnterVehicle(transform);
            return true;
        }

        public void SetThrottle(float value) { if (craft != null) craft.SetThrottle(value); }
        public void SetSteering(float value) { if (craft != null) craft.SetSteering(value); }

        public void Exit()
        {
            if (currentPlayer == null) return;
            craft.SetDriverPresent(false);
            currentPlayer.transform.SetParent(null, true);
            Vector3 position = exitPoint != null ? exitPoint.position : transform.position + transform.right * 2f;
            currentPlayer.transform.SetPositionAndRotation(position, Quaternion.Euler(0f, transform.eulerAngles.y, 0f));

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

        private void OnDisable()
        {
            if (currentPlayer != null) Exit();
        }
    }
}