using UnityEngine;
using NeoLife.NPC;
using NeoLife.Player;

namespace NeoLife.World
{
    public sealed class NeoLifeTrainStationInteraction : MonoBehaviour
    {
        [SerializeField] private Transform player;
        [SerializeField] private NeoLifeTrainStation station;
        [SerializeField] private NeoLifeTrainService trainService;
        [SerializeField, Min(0.5f)] private float interactionDistance = 3f;
        [SerializeField] private NeoLifeDialogueUI dialogueUI;

        private void Awake()
        {
            if (station == null) station = GetComponent<NeoLifeTrainStation>();
            if (player == null)
            {
                GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
                if (playerObject != null) player = playerObject.transform;
            }
        }

        public void Interact()
        {
            if (!CanInteract()) return;
            if (trainService == null)
            {
                dialogueUI.Show("Railway Station", new[] { "Train service is unavailable." });
                return;
            }

            if (!trainService.IsAtStation(station))
            {
                dialogueUI.Show("Railway Station", new[] {
                    station.DisplayName,
                    "The train has not arrived. Please wait for the next train."
                });
                return;
            }

            dialogueUI.Show("Railway Station", new[] {
                station.DisplayName,
                "The train is at the platform. Select your destination."
            });
        }

        public void RequestRideToStation(int destinationIndex)
        {
            if (!CanInteract() || trainService == null) return;
            NeoLifeTrainStation destination = trainService.GetStation(destinationIndex);
            NeoLifeThirdPersonController controller = player.GetComponent<NeoLifeThirdPersonController>();
            bool boarded = destination != null && controller != null &&
                trainService.TryBoard(controller, station, destination);

            dialogueUI.Show("Railway Ticket", new[] {
                boarded ? "Boarded train to " + destination.DisplayName + "." :
                "Train is not ready for boarding or this destination is unavailable."
            });
        }

        private bool CanInteract()
        {
            return player != null && station != null && dialogueUI != null &&
                Vector3.Distance(player.position, station.BoardingPoint.position) <= interactionDistance;
        }
    }
}