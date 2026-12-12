using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

namespace NeoLife.Backend
{
    [Serializable]
    public class NeoLifeHomePlacement
    {
        public string placement_id;
        public string item_id;
        public float x;
        public float y;
        public float z;
        public float rotation_y;
    }

    [Serializable]
    public class NeoLifeHomeLayout
    {
        public List<NeoLifeHomePlacement> placements = new List<NeoLifeHomePlacement>();
    }

    [Serializable]
    public class NeoLifeHomeRecord
    {
        public string id;
        public string home_name;
        public string region_id;
        public NeoLifeHomeLayout layout;
        public string updated_at;
    }

    public sealed class NeoLifeHomeClient : MonoBehaviour
    {
        [SerializeField] private NeoLifeSupabaseConfig config;
        [SerializeField] private NeoLifeAuthClient auth;

        [Serializable] private class HomeArray { public NeoLifeHomeRecord[] items; }
        [Serializable] private class SavePayload
        {
            public string regionId;
            public string homeName;
            public NeoLifeHomeLayout layout;
        }

        public void LoadHome(string regionId, Action<NeoLifeHomeRecord> success, Action<string> error = null)
        {
            if (!RequireSession(error)) return;
            if (string.IsNullOrWhiteSpace(regionId)) { error?.Invoke("Choose a home region."); return; }
            string path = "player_homes?select=id,home_name,region_id,layout,updated_at&region_id=eq." +
                UnityWebRequest.EscapeURL(regionId) + "&limit=1";
            StartCoroutine(GetRoutine(path, json =>
            {
                var result = JsonUtility.FromJson<HomeArray>("{\"items\":" + json + "}");
                success?.Invoke(result.items != null && result.items.Length > 0 ? result.items[0] : null);
            }, error));
        }

        public void SaveHome(string regionId, string homeName, NeoLifeHomeLayout layout,
            Action<NeoLifeHomeRecord> success = null, Action<string> error = null)
        {
            if (!RequireSession(error)) return;
            if (layout == null) { error?.Invoke("Home layout is missing."); return; }
            var payload = new SavePayload
            {
                regionId = regionId,
                homeName = homeName,
                layout = layout
            };
            StartCoroutine(SaveRoutine(JsonUtility.ToJson(payload), success, error));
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

        private IEnumerator SaveRoutine(string body, Action<NeoLifeHomeRecord> success, Action<string> error)
        {
            if (!ValidateConfig(error)) yield break;
            using (var req = new UnityWebRequest(config.projectUrl.TrimEnd('/') + "/functions/v1/home-save", "POST"))
            {
                req.uploadHandler = new UploadHandlerRaw(Encoding.UTF8.GetBytes(body));
                req.downloadHandler = new DownloadHandlerBuffer();
                AddHeaders(req);
                req.SetRequestHeader("Content-Type", "application/json");
                yield return req.SendWebRequest();
                if (req.result != UnityWebRequest.Result.Success) { error?.Invoke(req.downloadHandler.text); yield break; }
                var response = JsonUtility.FromJson<SaveResponse>(req.downloadHandler.text);
                success?.Invoke(response != null ? response.home : null);
            }
        }

        private bool RequireSession(Action<string> error)
        {
            if (auth == null || !auth.IsSignedIn || auth.CurrentSession.user == null ||
                string.IsNullOrWhiteSpace(auth.CurrentSession.user.id))
            {
                error?.Invoke("Sign in before saving your home.");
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

        [Serializable] private class SaveResponse { public NeoLifeHomeRecord home; }
    }
}
