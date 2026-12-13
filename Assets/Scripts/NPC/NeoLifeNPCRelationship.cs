using System;
using UnityEngine;

namespace NeoLife.NPC
{
    /// <summary>
    /// Local prototype for NPC affinity, conversation milestones and gift reactions.
    /// Gift ownership must be checked by the inventory/backend layer before calling TryGiveGift.
    /// This component never grants items, coins, XP or wallet rewards.
    /// </summary>
    public sealed class NeoLifeNPCRelationship : MonoBehaviour
    {
        [Serializable]
        public sealed class GiftPreference
        {
            public string itemId;
            [Range(-10, 50)] public int affinityChange = 5;
        }

        [Header("NPC identity")]
        [SerializeField] private string npcId = "resident_01";
        [SerializeField] private string displayName = "City Resident";
        [Header("Relationship") ]
        [SerializeField, Range(0, 100)] private int startingAffinity;
        [SerializeField] private int conversationAffinity = 1;
        [SerializeField] private int maxAffinity = 100;
        [SerializeField] private GiftPreference[] giftPreferences = Array.Empty<GiftPreference>();
        [SerializeField] private int defaultGiftAffinity = 2;

        private int affinity;
        private bool greetedToday;
        private string SaveKey => "neo_npc_rel_" + npcId;
        public int Affinity => affinity;
        public string NpcId => npcId;
        public string DisplayName => displayName;
        public event Action<int> AffinityChanged;
        public event Action<string, int> GiftReceived;

        private void Awake()
        {
            affinity = PlayerPrefs.GetInt(SaveKey, startingAffinity);
            affinity = Mathf.Clamp(affinity, 0, maxAffinity);
        }

        /// <summary>Call after a real conversation has finished successfully.</summary>
        public void RecordConversation(bool firstConversationToday)
        {
            if (!firstConversationToday || greetedToday) return;
            greetedToday = true;
            AddAffinity(conversationAffinity);
        }

        /// <summary>
        /// Call only after the inventory/backend has confirmed the player owns itemId.
        /// isOwnershipVerified is a caller-side integration guard, not an anti-cheat boundary.
        /// </summary>
        public bool TryGiveGift(string itemId, bool isOwnershipVerified)
        {
            if (!isOwnershipVerified || string.IsNullOrWhiteSpace(itemId)) return false;
            int change = defaultGiftAffinity;
            foreach (var preference in giftPreferences)
            {
                if (preference != null && string.Equals(preference.itemId, itemId, StringComparison.OrdinalIgnoreCase))
                {
                    change = preference.affinityChange;
                    break;
                }
            }
            AddAffinity(change);
            GiftReceived?.Invoke(itemId, change);
            return true;
        }

        public string GetRelationshipTier()
        {
            if (affinity >= 90) return "Best Friend";
            if (affinity >= 70) return "Close Friend";
            if (affinity >= 40) return "Friend";
            if (affinity >= 15) return "Acquaintance";
            return "Stranger";
        }

        public void ResetDailyConversationFlag() { greetedToday = false; }

        private void AddAffinity(int amount)
        {
            int next = Mathf.Clamp(affinity + amount, 0, maxAffinity);
            if (next == affinity) return;
            affinity = next;
            PlayerPrefs.SetInt(SaveKey, affinity);
            PlayerPrefs.Save();
            AffinityChanged?.Invoke(affinity);
        }
    }
}