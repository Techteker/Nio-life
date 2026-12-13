using UnityEngine;
using NeoLife.NPC;
using NeoLife.Player;

namespace NeoLife.World
{
    public sealed class NeoLifeAirportInteraction : MonoBehaviour
    {
        [SerializeField] private Transform player;
        [SerializeField] private NeoLifeAirportTerminal airport;
        [SerializeField] private NeoLifeFlightService flightService;
        [SerializeField, Min(0.5f)] private float interactionDistance = 4f;
        [SerializeField] private NeoLifeDialogueUI dialogueUI;

        private void Awake()
        {
            if (airport == null) airport = GetComponent<NeoLifeAirportTerminal>();
            if (player == null)
            {
                GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
                if (playerObject != null) player = playerObject.transform;
            }
        }

        public void Interact()
        {
            if (!CanInteract()) return;
            if (flightService == null)
            {
                dialogueUI.Show("Airport", new[] { "No flight service is assigned." });
                return;
            }

            if (!flightService.IsAtAirport(airport))
            {
                dialogueUI.Show("Airport Check-in", new[] {
                    airport.DisplayName,
                    "Your aircraft is not at this terminal yet. Please wait."
                });
                return;
            }

            dialogueUI.Show("Airport Check-in", new[] {
                airport.DisplayName,
                "Flight is ready. Select a destination to board."
            });
        }

        public void RequestFlightToAirport(int destinationIndex)
        {
            if (!CanInteract() || flightService == null) return;
            NeoLifeAirportTerminal destination = flightService.GetAirport(destinationIndex);
            NeoLifeThirdPersonController controller = player.GetComponent<NeoLifeThirdPersonController>();
            bool boarded = destination != null && controller != null &&
                flightService.TryBoard(controller, airport, destination);

            dialogueUI.Show("Flight Boarding", new[] {
                boarded ? "Boarded flight to " + destination.DisplayName + "." :
                "Flight is not ready, or this destination is unavailable."
            });
        }

        private bool CanInteract()
        {
            return player != null && airport != null && dialogueUI != null &&
                Vector3.Distance(player.position, airport.BoardingPoint.position) <= interactionDistance;
        }
    }
}