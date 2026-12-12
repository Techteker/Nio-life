using System;
using UnityEngine;
using UnityEngine.UI;
using NeoLife.Backend;

namespace NeoLife.Inventory
{
    public sealed class NeoLifeInventoryRowUI : MonoBehaviour
    {
        [SerializeField] private Text itemNameText;
        [SerializeField] private Text detailText;
        [SerializeField] private Button actionButton;
        [SerializeField] private Text actionButtonText;

        public void Bind(NeoLifeStoreItem item, NeoLifeInventoryRecord record, NeoLifeInventoryClient client, Action onChanged)
        {
            if (itemNameText != null) itemNameText.text = item.item_name;
            if (detailText != null) detailText.text = item.item_type + "  •  x" + record.quantity +
                (record.equipped ? "  •  Equipped" : "");
            bool equipable = item.item_type == "outfit" || item.item_type == "cosmetic" || item.item_type == "tool";
            bool consumable = item.item_type == "consumable";
            if (actionButton == null) return;
            actionButton.gameObject.SetActive(equipable || consumable);
            if (!equipable && !consumable) return;
            if (actionButtonText != null) actionButtonText.text = consumable ? "Use" : (record.equipped ? "Unequip" : "Equip");
            actionButton.onClick.RemoveAllListeners();
            actionButton.onClick.AddListener(() =>
            {
                Action<string> success = _ => onChanged?.Invoke();
                Action<string> failure = error => Debug.LogWarning("[NEO LIFE Inventory] " + error);
                if (consumable) client.Use(item.id, success, failure);
                else if (record.equipped) client.Unequip(item.id, success, failure);
                else client.Equip(item.id, success, failure);
            });
        }
    }

    public sealed class NeoLifeInventoryPanel : MonoBehaviour
    {
        [SerializeField] private NeoLifeInventoryClient client;
        [SerializeField] private Transform rowsRoot;
        [SerializeField] private NeoLifeInventoryRowUI rowPrefab;
        [SerializeField] private Text statusText;
        private NeoLifeStoreItem[] catalog = Array.Empty<NeoLifeStoreItem>();
        private NeoLifeInventoryRecord[] inventory = Array.Empty<NeoLifeInventoryRecord>();
        private string activeCategory = "all";

        public void Open()
        {
            gameObject.SetActive(true);
            Refresh();
        }

        public void Close() => gameObject.SetActive(false);

        public void ShowAll() { SetCategory("all"); }
        public void ShowOutfits() { SetCategory("outfit"); }
        public void ShowPets() { SetCategory("pet"); }
        public void ShowVehicles() { SetCategory("vehicle"); }
        public void ShowFurniture() { SetCategory("furniture"); }
        public void ShowDecorations() { SetCategory("decoration"); }
        public void ShowTools() { SetCategory("tool"); }
        public void ShowCosmetics() { SetCategory("cosmetic"); }
        public void ShowConsumables() { SetCategory("consumable"); }

        private void SetCategory(string category)
        {
            activeCategory = category;
            Rebuild();
        }

        public void Refresh()
        {
            if (client == null) { SetStatus("Inventory client is not assigned."); return; }
            SetStatus("Loading inventory...");
            client.LoadCatalog(items =>
            {
                catalog = items ?? Array.Empty<NeoLifeStoreItem>();
                client.LoadInventory(records =>
                {
                    inventory = records ?? Array.Empty<NeoLifeInventoryRecord>();
                    Rebuild();
                    SetStatus(inventory.Length == 0 ? "Your inventory is empty." : "");
                }, SetStatus);
            }, SetStatus);
        }

        private void Rebuild()
        {
            if (rowsRoot == null || rowPrefab == null) { SetStatus("Assign inventory row prefab and content root."); return; }
            for (int i = rowsRoot.childCount - 1; i >= 0; i--) Destroy(rowsRoot.GetChild(i).gameObject);
            foreach (var record in inventory)
            {
                var item = Array.Find(catalog, x => x.id == record.item_id);
                if (item == null) continue;
                if (activeCategory != "all" && item.item_type != activeCategory) continue;
                var row = Instantiate(rowPrefab, rowsRoot);
                row.Bind(item, record, client, Refresh);
            }
        }

        private void SetStatus(string message)
        {
            if (statusText != null) statusText.text = message;
        }
    }
}
