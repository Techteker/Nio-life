using System;
using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

namespace NeoLife.Backend
{
    [Serializable] public class NeoLifeOwnedVehicle
    {
        public string id;
        public string user_id;
        public string vehicle_item_id;
        public string nickname;
        public string customization;
        public bool is_active;
        public string acquired_at;
    }

    public sealed class NeoLifeGarageClient : MonoBehaviour
    {
        [SerializeField] private NeoLifeSupabaseConfig config;
        [SerializeField] private NeoLifeAuthClient auth;

        [Serializable] private class VehicleArray { public NeoLifeOwnedVehicle[] items; }
        [Serializable] private class ActionPayload
        {
            public string action;
            public string vehicleId;
            public string itemId;
            public string nickname;
            public string eventId;
            public string customization;
        }

        public void LoadVehicles(Action<NeoLifeOwnedVehicle[]> success, Action<string> error = null)
        {
            if (!RequireSession(error)) return;
            string userId = UnityWebRequest.EscapeURL(auth.CurrentSession.user.id);
            string path = "player_vehicles?select=id,user_id,vehicle_item_id,nickname,customization,is_active,acquired_at&user_id=eq." +
                userId + "&order=acquired_at.desc";
            StartCoroutine(GetRoutine(path, json =>
                success?.Invoke(JsonUtility.FromJson<VehicleArray>("{\"items\":" + json + "}").items), error));
        }

        public void RegisterPurchasedVehicle(string itemId, Action<string> success = null, Action<string> error = null)
            => SendAction("register", null, itemId, null, "{}", success, error);

        public void Activate(string vehicleId, Action<string> success = null, Action<string> error = null)
            => SendAction("activate", vehicleId, null, null, "{}", success, error);

        public void Park(string vehicleId, Action<string> success = null, Action<string> error = null)
            => SendAction("park", vehicleId, null, null, "{}", success, error);

        public void Rename(string vehicleId, string nickname, Action<string> success = null, Action<string> error = null)
            => SendAction("rename", vehicleId, null, nickname, "{}", success, error);

        public void Customize(string vehicleId, string customizationJson, Action<string> success = null, Action<string> error = null)
            => SendAction("customize", vehicleId, null, null, customizationJson, success, error);

        private void SendAction(string action, string vehicleId, string itemId, string nickname, string customization,
            Action<string> success, Action<string> error)
        {
            if (!RequireSession(error)) return;
            var payload = new ActionPayload {
                action = action, vehicleId = vehicleId, itemId = itemId, nickname = nickname,
                eventId = Guid.NewGuid().ToString("D"), customization = customization
            };
            StartCoroutine(PostRoutine(JsonUtility.ToJson(payload), success, error));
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

        private IEnumerator PostRoutine(string body, Action<string> success, Action<string> error)
        {
            if (!ValidateConfig(error)) yield break;
            using (var req = new UnityWebRequest(config.projectUrl.TrimEnd('/') + "/functions/v1/garage-action", "POST"))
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
                error?.Invoke("Sign in to open your garage.");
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