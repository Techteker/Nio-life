using UnityEngine;
using NeoLife.NPC;

namespace NeoLife.World
{
    public sealed class NeoLifeBusStopInteraction : MonoBehaviour
    {
        [SerializeField] private Transform player;
        [SerializeField] private NeoLifeBusStop busStop;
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
            if (player == null || busStop == null || dialogueUI == null) return;
            if (Vector3.Distance(player.position, busStop.BoardingPoint.position) > interactionDistance) return;
            dialogueUI.Show("Bus Stop", new[] {
                "You are at " + busStop.DisplayName + ".",
                "Public transport routes are not available yet."
            });
        }
    }
}