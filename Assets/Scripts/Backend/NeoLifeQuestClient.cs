using System;
using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

namespace NeoLife.Backend
{
    [Serializable] public class NeoLifeQuestCatalogItem
    {
        public string id;
        public string title;
        public string description;
        public string quest_type;
        public long reward_coins;
        public long reward_xp;
        public string region_id;
        public bool is_available;
    }

    [Serializable] public class NeoLifeQuestProgressData
    {
        public int current;
        public int target;
    }

    [Serializable] public class NeoLifePlayerQuest
    {
        public string id;
        public string quest_id;
        public string status;
        public NeoLifeQuestProgressData progress;
        public string started_at;
        public string completed_at;
    }

    // Mirrors accepted quest/progress to the player's own Supabase rows.
    // Never writes player_wallets, wallet_transactions, XP or inventory rewards.
    public sealed class NeoLifeQuestClient : MonoBehaviour
    {
        [SerializeField] private NeoLifeSupabaseConfig config;
        [SerializeField] private NeoLifeAuthClient auth;

        [Serializable] private class CatalogArray { public NeoLifeQuestCatalogItem[] items; }
        [Serializable] private class PlayerQuestArray { public NeoLifePlayerQuest[] items; }
        [Serializable] private class AcceptPayload
        {
            public string user_id;
            public string quest_id;
            public string status;
            public ProgressPayload progress;
        }
        [Serializable] private class ProgressPayload
        {
            public int current;
            public int target;
        }
        [Serializable] private class ProgressPatch
        {
            public ProgressPayload progress;
            public string status;
            public string completed_at;
        }

        public void LoadCatalog(Action<NeoLifeQuestCatalogItem[]> onSuccess, Action<string> onError = null)
        {
            StartCoroutine(GetRoutine("quest_catalog?select=id,title,description,quest_type,reward_coins,reward_xp,region_id,is_available&is_available=eq.true&order=id.asc",
                json => onSuccess?.Invoke(JsonUtility.FromJson<CatalogArray>("{\"items\":" + json + "}").items), onError));
        }

        public void LoadMyQuests(Action<NeoLifePlayerQuest[]> onSuccess, Action<string> onError = null)
        {
            if (!RequireSession(onError)) return;
            string userId = auth.CurrentSession.user.id;
            StartCoroutine(GetRoutine("player_quests?select=id,quest_id,status,progress,started_at,completed_at&user_id=eq." +
                UnityWebRequest.EscapeURL(userId) + "&order=started_at.desc",
                json => onSuccess?.Invoke(JsonUtility.FromJson<PlayerQuestArray>("{\"items\":" + json + "}").items), onError));
        }

        public void AcceptQuest(string questId, int targetCount = 1, Action onSuccess = null, Action<string> onError = null)
        {
            if (!RequireSession(onError)) return;
            var payload = new AcceptPayload
            {
                user_id = auth.CurrentSession.user.id,
                quest_id = questId,
                status = "active",
                progress = new ProgressPayload { current = 0, target = Mathf.Max(1, targetCount) }
            };
            StartCoroutine(SendRoutine("player_quests?on_conflict=user_id,quest_id", "POST", JsonUtility.ToJson(payload),
                "resolution=ignore-duplicates,return=minimal", onSuccess, onError));
        }

        public void SaveProgress(string questId, int current, int target, bool completed,
            Action onSuccess = null, Action<string> onError = null)
        {
            if (!RequireSession(onError)) return;
            var patch = new ProgressPatch
            {
                progress = new ProgressPayload { current = current, target = target },
                status = completed ? "completed" : "active",
                completed_at = completed ? DateTime.UtcNow.ToString("o") : null
            };
            string filter = "player_quests?user_id=eq." + UnityWebRequest.EscapeURL(auth.CurrentSession.user.id) +
                "&quest_id=eq." + UnityWebRequest.EscapeURL(questId) + "&status=eq.active";
            StartCoroutine(SendRoutine(filter, "PATCH", JsonUtility.ToJson(patch),
                "return=minimal", onSuccess, onError));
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

        private IEnumerator SendRoutine(string path, string method, string body, string prefer,
            Action onSuccess, Action<string> onError)
        {
            if (!ValidateConfig(onError)) yield break;
            using (var req = new UnityWebRequest(config.projectUrl.TrimEnd('/') + "/rest/v1/" + path, method))
            {
                req.uploadHandler = new UploadHandlerRaw(Encoding.UTF8.GetBytes(body));
                req.downloadHandler = new DownloadHandlerBuffer();
                AddHeaders(req);
                req.SetRequestHeader("Content-Type", "application/json");
                req.SetRequestHeader("Prefer", prefer);
                yield return req.SendWebRequest();
                if (req.result != UnityWebRequest.Result.Success) onError?.Invoke(req.downloadHandler.text);
                else onSuccess?.Invoke();
            }
        }

        private bool RequireSession(Action<string> onError)
        {
            if (auth == null || !auth.IsSignedIn || auth.CurrentSession.user == null ||
                string.IsNullOrWhiteSpace(auth.CurrentSession.user.id))
            {
                onError?.Invoke("Sign in before syncing quests.");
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
