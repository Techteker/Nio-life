using System;
using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

namespace NeoLife.Backend
{
    [Serializable] public class NeoLifeStoreItem
    {
        public string id;
        public string item_name;
        public string item_type;
        public string description;
        public long price_coins;
        public long price_gems;
        public string asset_key;
        public bool is_premium;
        public bool is_available;
        public bool is_stackable;
        public int max_stack;
    }

    [Serializable] public class NeoLifeInventoryRecord
    {
        public string id;
        public string user_id;
        public string item_id;
        public int quantity;
        public bool equipped;
        public string acquired_at;
    }

    public sealed class NeoLifeInventoryClient : MonoBehaviour
    {
        [SerializeField] private NeoLifeSupabaseConfig config;
        [SerializeField] private NeoLifeAuthClient auth;

        [Serializable] private class StoreArray { public NeoLifeStoreItem[] items; }
        [Serializable] private class InventoryArray { public NeoLifeInventoryRecord[] items; }
        [Serializable] private class ActionPayload
        {
            public string action;
            public string itemId;
            public string pickupId;
            public string eventId;
        }

        public void LoadCatalog(Action<NeoLifeStoreItem[]> onSuccess, Action<string> onError = null)
        {
            StartCoroutine(GetRoutine("store_catalog?select=id,item_name,item_type,description,price_coins,price_gems,asset_key,is_premium,is_available,is_stackable,max_stack&is_available=eq.true&order=item_name.asc",
                json => onSuccess?.Invoke(JsonUtility.FromJson<StoreArray>("{\"items\":" + json + "}").items), onError));
        }

        public void LoadInventory(Action<NeoLifeInventoryRecord[]> onSuccess, Action<string> onError = null)
        {
            if (!RequireSession(onError)) return;
            string userId = auth.CurrentSession.user.id;
            StartCoroutine(GetRoutine("player_inventory?select=id,user_id,item_id,quantity,equipped,acquired_at&user_id=eq." +
                UnityWebRequest.EscapeURL(userId) + "&order=acquired_at.desc",
                json => onSuccess?.Invoke(JsonUtility.FromJson<InventoryArray>("{\"items\":" + json + "}").items), onError));
        }

        public void Pickup(string pickupId, Action<string> onSuccess = null, Action<string> onError = null)
            => SendAction("pickup", null, pickupId, onSuccess, onError);

        public void Equip(string itemId, Action<string> onSuccess = null, Action<string> onError = null)
            => SendAction("equip", itemId, null, onSuccess, onError);

        public void Unequip(string itemId, Action<string> onSuccess = null, Action<string> onError = null)
            => SendAction("unequip", itemId, null, onSuccess, onError);

        public void Use(string itemId, Action<string> onSuccess = null, Action<string> onError = null)
            => SendAction("use", itemId, null, onSuccess, onError);

        private void SendAction(string action, string itemId, string pickupId, Action<string> onSuccess, Action<string> onError)
        {
            if (!RequireSession(onError)) return;
            var payload = new ActionPayload {
                action = action, itemId = itemId, pickupId = pickupId, eventId = Guid.NewGuid().ToString("D")
            };
            StartCoroutine(FunctionRoutine(JsonUtility.ToJson(payload), onSuccess, onError));
        }

        private IEnumerator GetRoutine(string path, Action<string> onSuccess, Action<string> onError)
        {
            if (!ValidateConfig(onError)) yield break;
            using (var req = UnityWebRequest.Get(config.projectUrl.TrimEnd('/') + "/rest/v1/" + path))
            {
                req.downloadHandler = new DownloadHandlerBuffer();
                AddHeaders(req);
                yield return req.SendWebRequest();
                if (req.result != UnityWebRequest.Result.Success) onError?.Invoke(req.downloadHandler.text);
                else onSuccess?.Invoke(req.downloadHandler.text);
            }
        }

        private IEnumerator FunctionRoutine(string body, Action<string> onSuccess, Action<string> onError)
        {
            if (!ValidateConfig(onError)) yield break;
            using (var req = new UnityWebRequest(config.projectUrl.TrimEnd('/') + "/functions/v1/inventory-action", "POST"))
            {
                req.uploadHandler = new UploadHandlerRaw(Encoding.UTF8.GetBytes(body));
                req.downloadHandler = new DownloadHandlerBuffer();
                AddHeaders(req);
                req.SetRequestHeader("Content-Type", "application/json");
                yield return req.SendWebRequest();
                if (req.result != UnityWebRequest.Result.Success) onError?.Invoke(req.downloadHandler.text);
                else onSuccess?.Invoke(req.downloadHandler.text);
            }
        }

        private bool RequireSession(Action<string> onError)
        {
            if (auth == null || !auth.IsSignedIn || auth.CurrentSession.user == null ||
                string.IsNullOrWhiteSpace(auth.CurrentSession.user.id))
            {
                onError?.Invoke("Sign in before syncing inventory.");
                return false;
            }
            return true;
        }

        private bool ValidateConfig(Action<string> onError)
        {
            if (config == null || !config.IsConfigured)
            {
                onError?.Invoke("Assign a configured NEO LIFE Supabase config asset.");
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
