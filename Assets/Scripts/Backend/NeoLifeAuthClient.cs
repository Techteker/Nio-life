using System;
using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

namespace NeoLife.Backend
{
    [Serializable] public class AuthUser { public string id; public string email; }
    [Serializable] public class AuthSession
    {
        public string access_token;
        public string refresh_token;
        public int expires_in;
        public AuthUser user;
    }
    [Serializable] internal class AuthError { public string msg; public string message; public string error_description; }

    // Minimal Supabase Auth REST client. Uses the publishable key + user session.
    // Session is kept in memory only in this starter; add platform-secure storage before release.
    public class NeoLifeAuthClient : MonoBehaviour
    {
        [SerializeField] private NeoLifeSupabaseConfig config;
        public AuthSession CurrentSession { get; private set; }
        public bool IsSignedIn => CurrentSession != null && !string.IsNullOrEmpty(CurrentSession.access_token);

        public event Action<AuthSession> SignedIn;
        public event Action<string> AuthFailed;

        [Serializable] private class Credentials { public string email; public string password; }
        [Serializable] private class SignupMetadata { public string player_name; }
        [Serializable] private class SignupCredentials
        {
            public string email;
            public string password;
            public SignupMetadata data;
        }

        // Existing overload: profile name falls back to the email prefix in the database trigger.
        public void SignUp(string email, string password)
        {
            StartCoroutine(AuthRequest("signup", email, password, false));
        }

        // Preferred overload: pass the name entered on the signup screen.
        public void SignUp(string email, string password, string playerName)
        {
            StartCoroutine(AuthRequest("signup", email, password, false, playerName));
        }

        public void SignIn(string email, string password)
        {
            StartCoroutine(AuthRequest("token?grant_type=password", email, password, true));
        }

        public void SignOut()
        {
            if (!IsSignedIn) { CurrentSession = null; return; }
            StartCoroutine(SignOutRoutine());
        }

        private IEnumerator AuthRequest(string endpoint, string email, string password, bool expectsSession, string playerName = null)
        {
            if (!ValidateConfig()) yield break;

            string body;
            if (endpoint == "signup" && !string.IsNullOrWhiteSpace(playerName))
            {
                body = JsonUtility.ToJson(new SignupCredentials
                {
                    email = email.Trim(),
                    password = password,
                    data = new SignupMetadata { player_name = playerName.Trim() }
                });
            }
            else
            {
                body = JsonUtility.ToJson(new Credentials { email = email.Trim(), password = password });
            }

            using (var req = new UnityWebRequest(config.projectUrl.TrimEnd('/') + "/auth/v1/" + endpoint, "POST"))
            {
                req.uploadHandler = new UploadHandlerRaw(Encoding.UTF8.GetBytes(body));
                req.downloadHandler = new DownloadHandlerBuffer();
                AddPublicHeaders(req);
                req.SetRequestHeader("Content-Type", "application/json");
                yield return req.SendWebRequest();

                if (req.result != UnityWebRequest.Result.Success)
                {
                    Fail(ExtractError(req.downloadHandler.text, req.error));
                    yield break;
                }

                var response = req.downloadHandler.text;
                var session = JsonUtility.FromJson<AuthSession>(response);
                if (session != null && !string.IsNullOrEmpty(session.access_token))
                {
                    CurrentSession = session;
                    SignedIn?.Invoke(session);
                }
                else if (expectsSession)
                {
                    Fail("Login response did not contain a session. Check email confirmation and Auth settings.");
                }
                else
                {
                    Debug.Log("Signup request accepted. The database creates the player profile automatically. If email confirmation is enabled, verify your email before login.");
                }
            }
        }

        private IEnumerator SignOutRoutine()
        {
            using (var req = UnityWebRequest.Post(config.projectUrl.TrimEnd('/') + "/auth/v1/logout", ""))
            {
                req.downloadHandler = new DownloadHandlerBuffer();
                AddPublicHeaders(req);
                req.SetRequestHeader("Authorization", "Bearer " + CurrentSession.access_token);
                yield return req.SendWebRequest();
                CurrentSession = null;
            }
        }

        public void AddPublicHeaders(UnityWebRequest req)
        {
            req.SetRequestHeader("apikey", config.publishableKey);
        }

        private bool ValidateConfig()
        {
            if (config == null || !config.IsConfigured)
            {
                Fail("Supabase config missing. Create a NEO LIFE/Supabase Config asset and add the publishable key.");
                return false;
            }
            return true;
        }

        private void Fail(string message)
        {
            Debug.LogWarning("[NEO LIFE Auth] " + message);
            AuthFailed?.Invoke(message);
        }

        private string ExtractError(string json, string fallback)
        {
            if (!string.IsNullOrEmpty(json))
            {
                var e = JsonUtility.FromJson<AuthError>(json);
                if (e != null)
                {
                    if (!string.IsNullOrEmpty(e.msg)) return e.msg;
                    if (!string.IsNullOrEmpty(e.message)) return e.message;
                    if (!string.IsNullOrEmpty(e.error_description)) return e.error_description;
                }
            }
            return fallback;
        }
    }
}