using System;
using UnityEngine;
using UnityEngine.UI;
using NeoLife.Backend;

namespace NeoLife.Shop
{
    public sealed class NeoLifeShopItemRowUI : MonoBehaviour
    {
        [SerializeField] private Text itemNameText;
        [SerializeField] private Text descriptionText;
        [SerializeField] private Text priceText;
        [SerializeField] private Button coinsButton;
        [SerializeField] private Button gemsButton;
        [SerializeField] private Text coinsButtonText;
        [SerializeField] private Text gemsButtonText;
        [SerializeField] private Text ownedText;

        public void Bind(NeoLifeStoreItem item, NeoLifeInventoryRecord owned, NeoLifeShopClient client, Action onPurchased)
        {
            if (itemNameText != null) itemNameText.text = item.item_name;
            if (descriptionText != null) descriptionText.text = item.description ?? item.item_type;
            bool isOwned = owned != null && owned.quantity > 0;
            if (ownedText != null)
            {
                ownedText.gameObject.SetActive(isOwned && !item.is_stackable);
                ownedText.text = "Owned";
            }

            bool canBuyAgain = !isOwned || item.is_stackable;
            if (priceText != null)
                priceText.text = item.price_coins + " coins  •  " + item.price_gems + " gems";

            bool freeItem = item.price_coins == 0 && item.price_gems == 0;
            ConfigureButton(coinsButton, coinsButtonText, item.price_coins, "coins", item, client, canBuyAgain, onPurchased, freeItem);
            ConfigureButton(gemsButton, gemsButtonText, item.price_gems, "gems", item, client, canBuyAgain, onPurchased, false);
        }

        private void ConfigureButton(Button button, Text label, long price, string currency,
            NeoLifeStoreItem item, NeoLifeShopClient client, bool canBuyAgain, Action onPurchased, bool allowFree)
        {
            if (button == null) return;
            bool available = canBuyAgain && (price > 0 || allowFree);
            button.gameObject.SetActive(available);
            if (!available) return;
            if (label != null) label.text = allowFree ? "Get Free" : "Buy " + price + (currency == "coins" ? " Coins" : " Gems");
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(() =>
            {
                button.interactable = false;
                client.Purchase(item.id, currency,
                    _ => { button.interactable = true; onPurchased?.Invoke(); },
                    error => { button.interactable = true; Debug.LogWarning("[NEO LIFE Shop] " + error); });
            });
        }
    }

    public sealed class NeoLifeShopPanel : MonoBehaviour
    {
        [SerializeField] private NeoLifeShopClient client;
        [SerializeField] private Transform rowsRoot;
        [SerializeField] private NeoLifeShopItemRowUI rowPrefab;
        [SerializeField] private Text coinsBalanceText;
        [SerializeField] private Text gemsBalanceText;
        [SerializeField] private Text statusText;

        private NeoLifeStoreItem[] catalog = Array.Empty<NeoLifeStoreItem>();
        private NeoLifeInventoryRecord[] inventory = Array.Empty<NeoLifeInventoryRecord>();
        private NeoLifeWalletSnapshot wallet = new NeoLifeWalletSnapshot();
        private string activeCategory = "all";

        public void Open() { gameObject.SetActive(true); Refresh(); }
        public void Close() => gameObject.SetActive(false);
        public void ShowAll() => SetCategory("all");
        public void ShowOutfits() => SetCategory("outfit");
        public void ShowPets() => SetCategory("pet");
        public void ShowVehicles() => SetCategory("vehicle");
        public void ShowFurniture() => SetCategory("furniture");
        public void ShowDecorations() => SetCategory("decoration");
        public void ShowTools() => SetCategory("tool");
        public void ShowCosmetics() => SetCategory("cosmetic");
        public void ShowConsumables() => SetCategory("consumable");

        private void SetCategory(string category) { activeCategory = category; Rebuild(); }

        public void Refresh()
        {
            if (client == null) { SetStatus("Shop client is not assigned."); return; }
            SetStatus("Loading shop...");
            client.LoadCatalog(items =>
            {
                catalog = items ?? Array.Empty<NeoLifeStoreItem>();
                client.LoadInventory(records =>
                {
                    inventory = records ?? Array.Empty<NeoLifeInventoryRecord>();
                    client.LoadWallet(balance =>
                    {
                        wallet = balance ?? new NeoLifeWalletSnapshot();
                        UpdateWalletLabels();
                        Rebuild();
                        SetStatus(catalog.Length == 0 ? "No items available." : "");
                    }, SetStatus);
                }, SetStatus);
            }, SetStatus);
        }

        private void Rebuild()
        {
            if (rowsRoot == null || rowPrefab == null) { SetStatus("Assign shop row prefab and content root."); return; }
            for (int i = rowsRoot.childCount - 1; i >= 0; i--) Destroy(rowsRoot.GetChild(i).gameObject);
            foreach (var item in catalog)
            {
                if (item == null || (activeCategory != "all" && item.item_type != activeCategory)) continue;
                var owned = Array.Find(inventory, x => x.item_id == item.id);
                var row = Instantiate(rowPrefab, rowsRoot);
                row.Bind(item, owned, client, Refresh);
            }
        }

        private void UpdateWalletLabels()
        {
            if (coinsBalanceText != null) coinsBalanceText.text = wallet.coins.ToString("N0");
            if (gemsBalanceText != null) gemsBalanceText.text = wallet.gems.ToString("N0");
        }

        private void SetStatus(string message) { if (statusText != null) statusText.text = message; }
    }
}
