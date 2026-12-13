using UnityEngine;
using NeoLife.NPC;
using NeoLife.Player;

namespace NeoLife.World
{
    public sealed class NeoLifeBusStopInteraction : MonoBehaviour
    {
        [SerializeField] private Transform player;
        [SerializeField] private NeoLifeBusStop busStop;
        [SerializeField] private NeoLifePublicBusService busService;
        [SerializeField, Min(0.5f)] private float interactionDistance = 2.5f;
        [SerializeField] private NeoLifeDialogueUI dialogueUI;

        private void Awake()
        {
            if (busStop == null) busStop = GetComponent<NeoLifeBusStop>();
            if (player == null)
            {
                GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
                if (playerObject != null) player = playerObject.transform;
            }
        }

        public void Interact()
        {
            if (player == null || busStop == null || dialogueUI == null ||
                Vector3.Distance(player.position, busStop.BoardingPoint.position) > interactionDistance)
                return;

            if (busService == null)
            {
                dialogueUI.Show("Bus Stop", new[] { "Bus service is not available right now." });
                return;
            }

            if (!busService.IsAtStop(busStop))
            {
                dialogueUI.Show("Bus Stop", new[] {
                    busStop.DisplayName,
                    "The bus has not arrived yet. Please wait for the next shuttle."
                });
                return;
            }

            dialogueUI.Show("Bus Stop", new[] {
                busStop.DisplayName,
                "The bus is here. Choose a destination using the destination buttons."
            });
        }

        // Connect destination UI buttons to this method and pass the route stop index.
        public void RequestRideToStop(int destinationRouteIndex)
        {
            if (player == null || busStop == null || busService == null ||
                Vector3.Distance(player.position, busStop.BoardingPoint.position) > interactionDistance)
                return;

            NeoLifeBusStop destination = busService.GetStop(destinationRouteIndex);
            NeoLifeThirdPersonController controller = player.GetComponent<NeoLifeThirdPersonController>();
            if (destination == null || controller == null) return;

            bool boarded = busService.TryBoard(controller, busStop, destination);
            if (dialogueUI != null)
                dialogueUI.Show("Public Transport", new[] {
                    boarded ? "You boarded the bus to " + destination.DisplayName + "." :
                    "The bus is not ready for boarding or this destination is unavailable."
                });
        }
    }
}