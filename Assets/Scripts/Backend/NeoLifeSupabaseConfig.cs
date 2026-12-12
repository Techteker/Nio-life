using UnityEngine;

namespace NeoLife.Backend
{
    // Configure these values in the Unity Inspector.
    // The publishable key is intended for client apps; NEVER put a service_role key here.
    [CreateAssetMenu(fileName = "NeoLifeSupabaseConfig", menuName = "NEO LIFE/Supabase Config")]
    public class NeoLifeSupabaseConfig : ScriptableObject
    {
        [Header("Supabase project")]
        public string projectUrl = "https://ievnnengvwfteqegdixu.supabase.co";
        public string publishableKey = "PASTE_SUPABASE_PUBLISHABLE_KEY_HERE";

        public bool IsConfigured =>
            !string.IsNullOrWhiteSpace(projectUrl) &&
            projectUrl.StartsWith("https://") &&
            !string.IsNullOrWhiteSpace(publishableKey) &&
            !publishableKey.Contains("PASTE_");
    }
}
