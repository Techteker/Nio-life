using System;
using UnityEngine;
using UnityEngine.UI;
using NeoLife.Backend;

namespace NeoLife.Homes
{
    public sealed class NeoLifeFurniturePickerRowUI : MonoBehaviour
    {
        [SerializeField] private Text itemNameText;
        [SerializeField] private Text ownedCountText;
        [SerializeField] private Button selectButton;

        public void Bind(NeoLifeStoreItem item, int owned, NeoLifeFurniturePlacementController placementController)
        {
            if (itemNameText != null) itemNameText.text = item.item_name;
            if (ownedCountText != null) ownedCountText.text = "Owned: " + owned;
            if (selectButton == null) return;
            selectButton.interactable = owned > 0;
            selectButton.onClick.RemoveAllListeners();
            selectButton.onClick.AddListener(() => placementController.BeginPlacement(item.id));
        }
    }

    public sealed class NeoLifeHomeBuildingUI : MonoBehaviour
    {
        [SerializeField] private NeoLifeInventoryClient inventoryClient;
        [SerializeField] private NeoLifeFurniturePlacementController placementController;
        [SerializeField] private Transform listRoot;
        [SerializeField] private NeoLifeFurniturePickerRowUI rowPrefab;
        [SerializeField] private Text statusText;

        public void Open()
        {
            gameObject.SetActive(true);
            placementController.LoadHome(RefreshFurnitureList);
        }

        public void Close()
        {
            placementController.CancelPlacement();
            gameObject.SetActive(false);
        }

        public void RefreshFurnitureList()
        {
            if (inventoryClient == null || placementController == null || listRoot == null || rowPrefab == null)
            {
                SetStatus("Assign inventory client, placement controller, list content and row prefab.");
                return;
            }

            SetStatus("Loading owned furniture...");
            inventoryClient.LoadCatalog(catalog =>
            {
                catalog = catalog ?? Array.Empty<NeoLifeStoreItem>();
                inventoryClient.LoadInventory(inventory =>
                {
                    inventory = inventory ?? Array.Empty<NeoLifeInventoryRecord>();
                    for (int i = listRoot.childCount - 1; i >= 0; i--) Destroy(listRoot.GetChild(i).gameObject);
                    int count = 0;
                    foreach (var item in catalog)
                    {
                        if (item == null || (item.item_type != "furniture" && item.item_type != "decoration")) continue;
                        var ownedRecord = Array.Find(inventory, x => x.item_id == item.id);
                        int owned = ownedRecord != null ? ownedRecord.quantity : 0;
                        if (owned <= 0) continue;
                        var row = Instantiate(rowPrefab, listRoot);
                        row.Bind(item, owned, placementController);
                        count++;
                    }
                    SetStatus(count == 0 ? "Buy furniture in the Shop before decorating your home." : "");
                }, SetStatus);
            }, SetStatus);
        }

        public void ConfirmPlacement() => placementController.ConfirmPlacement();
        public void RotateFurniture() => placementController.RotatePreview();
        public void CancelPlacement() => placementController.CancelPlacement();
        public void RemoveLastFurniture() => placementController.RemoveLastPlacement();
        public void SaveHome() => placementController.SaveHome();
        public void LoadHome() => placementController.LoadHome();

        private void SetStatus(string message)
        {
            if (statusText != null) statusText.text = message;
        }
    }
}
