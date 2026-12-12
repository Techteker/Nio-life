using System;
using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

namespace NeoLife.Backend
{
    [Serializable] public class NeoLifeWalletSnapshot
    {
        public long coins;
        public long gems;
    }

    public sealed class NeoLifeShopClient : MonoBehaviour
    {
        [SerializeField] private NeoLifeSupabaseConfig config;
        [SerializeField] private NeoLifeAuthClient auth;

        [Serializable] private class CatalogArray { public NeoLifeStoreItem[] items; }
        [Serializable] private class InventoryArray { public NeoLifeInventoryRecord[] items; }
        [Serializable] private class WalletArray { public NeoLifeWalletSnapshot[] items; }
        [Serializable] private class PurchasePayload
        {
            public string itemId;
            public string currency;
            public string eventId;
        }

        public void LoadCatalog(Action<NeoLifeStoreItem[]> success, Action<string> error = null)
        {
            StartCoroutine(GetRoutine("store_catalog?select=id,item_name,item_type,description,price_coins,price_gems,asset_key,is_premium,is_available,is_stackable,max_stack&is_available=eq.true&order=item_name.asc",
                json => success?.Invoke(JsonUtility.FromJson<CatalogArray>("{\"items\":" + json + "}").items), error));
        }

        public void LoadInventory(Action<NeoLifeInventoryRecord[]> success, Action<string> error = null)
        {
            if (!RequireSession(error)) return;
            string userId = auth.CurrentSession.user.id;
            StartCoroutine(GetRoutine("player_inventory?select=id,user_id,item_id,quantity,equipped&user_id=eq." +
                UnityWebRequest.EscapeURL(userId),
                json => success?.Invoke(JsonUtility.FromJson<InventoryArray>("{\"items\":" + json + "}").items), error));
        }

        public void LoadWallet(Action<NeoLifeWalletSnapshot> success, Action<string> error = null)
        {
            if (!RequireSession(error)) return;
            string userId = auth.CurrentSession.user.id;
            StartCoroutine(GetRoutine("player_wallets?select=coins,gems&user_id=eq." +
                UnityWebRequest.EscapeURL(userId),
                json =>
                {
                    var result = JsonUtility.FromJson<WalletArray>("{\"items\":" + json + "}");
                    success?.Invoke(result.items != null && result.items.Length > 0 ? result.items[0] : new NeoLifeWalletSnapshot());
                }, error));
        }

        public void Purchase(string itemId, string currency, Action<string> success = null, Action<string> error = null)
        {
            if (!RequireSession(error)) return;
            if (currency != "coins" && currency != "gems") { error?.Invoke("Choose coins or gems."); return; }
            var payload = new PurchasePayload { itemId = itemId, currency = currency, eventId = Guid.NewGuid().ToString("D") };
            StartCoroutine(PostPurchase(JsonUtility.ToJson(payload), success, error));
        }

        private IEnumerator GetRoutine(string path, Action<string> success, Action<string> error)
        {
            if (!ValidateConfig(error)) yield break;
            using (var req = UnityWebRequest.Get(config.projectUrl.TrimEnd('/') + "/rest/v1/" + path))
            {
                req.downloadHandler = new DownloadHandlerBuffer();
                AddHeaders(req);
                yield return req.SendWebRequest();
                if (req.result != UnityWebRequest.Result.Success) error?.Invoke(req.downloadHandler.text);
                else success?.Invoke(req.downloadHandler.text);
            }
        }

        private IEnumerator PostPurchase(string body, Action<string> success, Action<string> error)
        {
            if (!ValidateConfig(error)) yield break;
            using (var req = new UnityWebRequest(config.projectUrl.TrimEnd('/') + "/functions/v1/shop-purchase", "POST"))
            {
                req.uploadHandler = new UploadHandlerRaw(Encoding.UTF8.GetBytes(body));
                req.downloadHandler = new DownloadHandlerBuffer();
                AddHeaders(req);
                req.SetRequestHeader("Content-Type", "application/json");
                yield return req.SendWebRequest();
                if (req.result != UnityWebRequest.Result.Success) error?.Invoke(req.downloadHandler.text);
                else success?.Invoke(req.downloadHandler.text);
            }
        }

        private bool RequireSession(Action<string> error)
        {
            if (auth == null || !auth.IsSignedIn || auth.CurrentSession.user == null ||
                string.IsNullOrWhiteSpace(auth.CurrentSession.user.id))
            {
                error?.Invoke("Sign in before opening the shop.");
                return false;
            }
            return true;
        }

        private bool ValidateConfig(Action<string> error)
        {
            if (config == null || !config.IsConfigured)
            {
                error?.Invoke("Assign a configured NEO LIFE Supabase config asset.");
                return false;
            }
            return true;
        }

        private void AddHeaders(UnityWebRequest req)
        {
            req.SetRequestHeader("apikey", config.publishableKey);
            if (auth != null && auth.IsSignedIn)
                req.SetRequestHeader("Authorization", "Bearer " + auth.CurrentSession.access_token);
        }
    }
}
