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
        public string objective_type;
        public string objective_target_id;
        public int target_count;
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

    // Quest writes go through authenticated Edge Functions. Never writes wallet or inventory directly.
    public sealed class NeoLifeQuestClient : MonoBehaviour
    {
        [SerializeField] private NeoLifeSupabaseConfig config;
        [SerializeField] private NeoLifeAuthClient auth;

        [Serializable] private class CatalogArray { public NeoLifeQuestCatalogItem[] items; }
        [Serializable] private class PlayerQuestArray { public NeoLifePlayerQuest[] items; }
        [Serializable] private class QuestActionPayload
        {
            public string action;
            public string questId;
            public string eventId;
            public string objectiveType;
            public string targetId;
            public int amount;
        }
        [Serializable] private class ClaimPayload { public string questId; }

        public void LoadCatalog(Action<NeoLifeQuestCatalogItem[]> onSuccess, Action<string> onError = null)
        {
            StartCoroutine(GetRoutine("quest_catalog?select=id,title,description,quest_type,reward_coins,reward_xp,region_id,is_available,objective_type,objective_target_id,target_count&is_available=eq.true&order=id.asc",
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
            var payload = new QuestActionPayload { action = "accept", questId = questId };
            StartCoroutine(FunctionRoutine("quest-action", JsonUtility.ToJson(payload), _ => onSuccess?.Invoke(), onError));
        }

        public void SaveProgress(string questId, string objectiveType, string targetId, int amount = 1,
            Action<string> onSuccess = null, Action<string> onError = null)
        {
            if (!RequireSession(onError)) return;
            var payload = new QuestActionPayload
            {
                action = "progress",
                questId = questId,
                eventId = Guid.NewGuid().ToString("D"),
                objectiveType = objectiveType,
                targetId = targetId,
                amount = Mathf.Clamp(amount, 1, 5)
            };
            StartCoroutine(FunctionRoutine("quest-action", JsonUtility.ToJson(payload), onSuccess, onError));
        }

        public void ClaimQuestReward(string questId, Action<string> onSuccess = null, Action<string> onError = null)
        {
            if (!RequireSession(onError)) return;
            StartCoroutine(FunctionRoutine("claim-quest-reward",
                JsonUtility.ToJson(new ClaimPayload { questId = questId }), onSuccess, onError));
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

        private IEnumerator FunctionRoutine(string functionName, string body, Action<string> onSuccess, Action<string> onError)
        {
            if (!ValidateConfig(onError)) yield break;
            using (var req = new UnityWebRequest(config.projectUrl.TrimEnd('/') + "/functions/v1/" + functionName, "POST"))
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
