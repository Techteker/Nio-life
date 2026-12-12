using UnityEngine;

namespace NeoLife.NPC
{
    public sealed class NeoLifeNPCInteraction : MonoBehaviour
    {
        [SerializeField] private Transform player;
        [SerializeField] private NeoLifeDialogueUI dialogueUI;
        [SerializeField] private string npcName = "Neo City Resident";
        [SerializeField, Min(0.5f)] private float interactionDistance = 2.5f;
        [TextArea(2, 4)]
        [SerializeField] private string[] dialogueLines =
        {
            "Welcome to Neo City!",
            "Explore the city and meet more residents."
        };

        private bool dialogueOpen;

        private void Awake()
        {
            if (player == null)
            {
                GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
                if (playerObject != null) player = playerObject.transform;
            }
        }

        private void Update()
        {
            if (dialogueOpen || player == null || dialogueUI == null) return;
            if (Input.GetKeyDown(KeyCode.E) && IsPlayerNear())
                Interact();
        }

        // Connect this public method to the mobile Interact button.
        public void Interact()
        {
            if (dialogueOpen || player == null || dialogueUI == null || !IsPlayerNear()) return;
            dialogueOpen = true;
            dialogueUI.Show(npcName, dialogueLines, () => dialogueOpen = false);
        }

        private bool IsPlayerNear()
        {
            Vector3 a = player.position;
            Vector3 b = transform.position;
            a.y = 0f;
            b.y = 0f;
            return Vector3.Distance(a, b) <= interactionDistance;
        }
    }
}