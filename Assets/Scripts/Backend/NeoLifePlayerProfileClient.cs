using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

namespace NeoLife.Backend
{
    [Serializable] public class PlayerProfile
    {
        public string user_id;
        public string player_name;
        public string avatar_key;
        public int level;
        public long experience;
    }

    // Reads the signed-in player's profile. RLS on player_profiles must restrict rows to auth.uid().
    public class NeoLifePlayerProfileClient : MonoBehaviour
    {
        [SerializeField] private NeoLifeSupabaseConfig config;
        [SerializeField] private NeoLifeAuthClient auth;

        public void LoadMyProfile(Action<PlayerProfile> onSuccess, Action<string> onError = null)
        {
            if (auth == null || !auth.IsSignedIn) { onError?.Invoke("Please sign in first."); return; }
            StartCoroutine(LoadRoutine(onSuccess, onError));
        }

        private IEnumerator LoadRoutine(Action<PlayerProfile> onSuccess, Action<string> onError)
        {
            var url = config.projectUrl.TrimEnd('/') +
                "/rest/v1/player_profiles?select=user_id,player_name,avatar_key,level,experience&limit=1";
            using (var req = UnityWebRequest.Get(url))
            {
                req.downloadHandler = new DownloadHandlerBuffer();
                req.SetRequestHeader("apikey", config.publishableKey);
                req.SetRequestHeader("Authorization", "Bearer " + auth.CurrentSession.access_token);
                yield return req.SendWebRequest();

                if (req.result != UnityWebRequest.Result.Success)
                {
                    onError?.Invoke(req.downloadHandler.text);
                    yield break;
                }

                var wrapped = "{\"items\":" + req.downloadHandler.text + "}";
                var parsed = JsonUtility.FromJson<ProfileArray>(wrapped);
                if (parsed.items != null && parsed.items.Length > 0) onSuccess?.Invoke(parsed.items[0]);
                else onError?.Invoke("No player profile found. Create a profile row after signup using a trusted onboarding flow.");
            }
        }

        [Serializable] private class ProfileArray { public PlayerProfile[] items; }
    }
}
