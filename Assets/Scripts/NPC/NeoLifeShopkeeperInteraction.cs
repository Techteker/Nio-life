using UnityEngine;
using NeoLife.Shop;
using NeoLife.World;

namespace NeoLife.NPC
{
    /// <summary>Opens the in-game shop only while the player is nearby and the shop is open.</summary>
    public sealed class NeoLifeShopkeeperInteraction : MonoBehaviour
    {
        [SerializeField] private Transform player;
        [SerializeField] private NeoLifeShopPanel shopPanel;
        [SerializeField] private NeoLifeDialogueUI dialogueUI;
        [SerializeField] private NeoLifeWorldClock worldClock;
        [SerializeField] private string shopkeeperName = "Neo City Shopkeeper";
        [SerializeField, Min(0.5f)] private float interactionDistance = 2.5f;
        [SerializeField, Range(0, 23)] private int openingHour = 8;
        [SerializeField, Range(0, 23)] private int closingHour = 21;
        [SerializeField] private bool allowShoppingWhenClosed;

        private bool dialogueOpen;

        private void Awake()
        {
            if (player == null)
            {
                GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
                if (playerObject != null) player = playerObject.transform;
            }
            if (worldClock == null) worldClock = FindObjectOfType<NeoLifeWorldClock>();
        }

        private void Update()
        {
            if (!dialogueOpen && Input.GetKeyDown(KeyCode.E)) Interact();
        }

        public void Interact()
        {
            if (dialogueOpen || player == null || !IsPlayerNear()) return;
            if (IsShopOpen() || allowShoppingWhenClosed)
            {
                if (shopPanel != null) shopPanel.Open();
                else ShowMessage("The shop is temporarily unavailable.");
                return;
            }
            ShowMessage("Sorry, the shop is closed. Please visit during opening hours.");
        }

        private bool IsShopOpen()
        {
            if (worldClock == null) return true;
            int hour = worldClock.WholeHour;
            return openingHour <= closingHour
                ? hour >= openingHour && hour < closingHour
                : hour >= openingHour || hour < closingHour;
        }

        private bool IsPlayerNear()
        {
            Vector3 a = player.position;
            Vector3 b = transform.position;
            a.y = 0f;
            b.y = 0f;
            return Vector3.Distance(a, b) <= interactionDistance;
        }

        private void ShowMessage(string line)
        {
            if (dialogueUI == null) return;
            dialogueOpen = true;
            dialogueUI.Show(shopkeeperName, new[] { line }, () => dialogueOpen = false);
        }
    }
}