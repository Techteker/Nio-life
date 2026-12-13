using UnityEngine;
using NeoLife.NPC;
using NeoLife.Player;
using NeoLife.Vehicles;

namespace NeoLife.World
{
    public sealed class NeoLifeWatercraftDockInteraction : MonoBehaviour
    {
        [SerializeField] private Transform player;
        [SerializeField] private NeoLifeWatercraftDock dock;
        [SerializeField] private NeoLifeWatercraftEnterExit[] availableCraft;
        [SerializeField, Min(0.5f)] private float interactionDistance = 3f;
        [SerializeField] private NeoLifeDialogueUI dialogueUI;

        private void Awake()
        {
            if (dock == null) dock = GetComponent<NeoLifeWatercraftDock>();
            if (player == null)
            {
                GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
                if (playerObject != null) player = playerObject.transform;
            }
        }

        public void Interact()
        {
            if (!CanInteract()) return;
            if (availableCraft == null || availableCraft.Length == 0)
            {
                dialogueUI.Show("Marina", new[] { dock.DisplayName, "No watercraft is available at this dock." });
                return;
            }

            dialogueUI.Show("Marina", new[] {
                dock.DisplayName,
                "Select a nearby boat or speedboat to board."
            });
        }

        public void BoardWatercraft(int craftIndex)
        {
            if (!CanInteract() || availableCraft == null ||
                craftIndex < 0 || craftIndex >= availableCraft.Length) return;

            NeoLifeWatercraftEnterExit selected = availableCraft[craftIndex];
            NeoLifeThirdPersonController controller = player.GetComponent<NeoLifeThirdPersonController>();
            bool boarded = selected != null && controller != null && selected.TryEnter(controller);
            if (dialogueUI != null)
                dialogueUI.Show("Marina", new[] {
                    boarded ? "You boarded the watercraft." : "This watercraft is unavailable or too far away."
                });
        }

        private bool CanInteract()
        {
            return player != null && dock != null && dialogueUI != null &&
                Vector3.Distance(player.position, dock.BoardingPoint.position) <= interactionDistance;
        }
    }
}