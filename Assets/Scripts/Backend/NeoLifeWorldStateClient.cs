using System;
using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

namespace NeoLife.Backend
{
    [Serializable]
    public class WorldCheckpointData
    {
        public string checkpoint_id;
        public float spawn_x;
        public float spawn_y;
        public float spawn_z;
    }

    [Serializable]
    public class PlayerWorldState
    {
        public string user_id;
        public string current_region_id;
        public float position_x;
        public float position_y;
        public float position_z;
        public string active_form = "human";
        public WorldCheckpointData last_checkpoint = new WorldCheckpointData();
        public string updated_at;
    }

    // Saves and loads only the signed-in player's world state. Database RLS is the security boundary.
    public class NeoLifeWorldStateClient : MonoBehaviour
    {
        [SerializeField] private NeoLifeSupabaseConfig config;
        [SerializeField] private NeoLifeAuthClient auth;

        public void LoadMyWorldState(Action<PlayerWorldState> onSuccess, Action<string> onError = null)
        {
            if (!HasSession(onError)) return;
            StartCoroutine(LoadRoutine(onSuccess, onError));
        }

        public void SaveMyWorldState(PlayerWorldState state, Action onSuccess = null, Action<string> onError = null)
        {
            if (!HasSession(onError)) return;
            if (state == null) { onError?.Invoke("World state is missing."); return; }
            if (!IsFinite(state.position_x) || !IsFinite(state.position_y) || !IsFinite(state.position_z))
            {
                onError?.Invoke("World position contains an invalid number.");
                return;
            }
            if (state.active_form != "human" && state.active_form != "snake" && state.active_form != "dragon")
            {
                onError?.Invoke("Unknown player form.");
                return;
            }

            // Never accept a user ID supplied by gameplay/UI code.
            state.user_id = auth.CurrentSession.user.id;
            state.updated_at = DateTime.UtcNow.ToString("o");
            if (state.last_checkpoint == null) state.last_checkpoint = new WorldCheckpointData();
            StartCoroutine(SaveRoutine(state, onSuccess, onError));
        }

        private IEnumerator LoadRoutine(Action<PlayerWorldState> onSuccess, Action<string> onError)
        {
            var userId = UnityWebRequest.EscapeURL(auth.CurrentSession.user.id);
            var url = config.projectUrl.TrimEnd('/') +
                "/rest/v1/player_world_state?select=user_id,current_region_id,position_x,position_y,position_z,active_form,last_checkpoint,updated_at&user_id=eq." +
                userId + "&limit=1";

            using (var req = UnityWebRequest.Get(url))
            {
                req.downloadHandler = new DownloadHandlerBuffer();
                auth.AddPublicHeaders(req);
                req.SetRequestHeader("Authorization", "Bearer " + auth.CurrentSession.access_token);
                yield return req.SendWebRequest();

                if (req.result != UnityWebRequest.Result.Success)
                {
                    onError?.Invoke(req.downloadHandler.text);
                    yield break;
                }

                var parsed = JsonUtility.FromJson<WorldStateArray>("{\"items\":" + req.downloadHandler.text + "}");
                if (parsed != null && parsed.items != null && parsed.items.Length > 0)
                    onSuccess?.Invoke(parsed.items[0]);
                else
                    onError?.Invoke("No saved world state yet. Save the player's first checkpoint after entering Neo City.");
            }
        }

        private IEnumerator SaveRoutine(PlayerWorldState state, Action onSuccess, Action<string> onError)
        {
            var url = config.projectUrl.TrimEnd('/') + "/rest/v1/player_world_state?on_conflict=user_id";
            var body = JsonUtility.ToJson(state);
            using (var req = new UnityWebRequest(url, "POST"))
            {
                req.uploadHandler = new UploadHandlerRaw(Encoding.UTF8.GetBytes(body));
                req.downloadHandler = new DownloadHandlerBuffer();
                auth.AddPublicHeaders(req);
                req.SetRequestHeader("Authorization", "Bearer " + auth.CurrentSession.access_token);
                req.SetRequestHeader("Content-Type", "application/json");
                req.SetRequestHeader("Prefer", "resolution=merge-duplicates,return=minimal");
                yield return req.SendWebRequest();

                if (req.result != UnityWebRequest.Result.Success)
                {
                    onError?.Invoke(req.downloadHandler.text);
                    yield break;
                }
                onSuccess?.Invoke();
            }
        }

        private bool HasSession(Action<string> onError)
        {
            if (config == null || !config.IsConfigured)
            {
                onError?.Invoke("Supabase config is missing.");
                return false;
            }
            if (auth == null || !auth.IsSignedIn || auth.CurrentSession.user == null ||
                string.IsNullOrEmpty(auth.CurrentSession.user.id))
            {
                onError?.Invoke("Please sign in first.");
                return false;
            }
            return true;
        }

        private static bool IsFinite(float value)
        {
            return !float.IsNaN(value) && !float.IsInfinity(value);
        }

        [Serializable]
        private class WorldStateArray
        {
            public PlayerWorldState[] items;
        }
    }
}