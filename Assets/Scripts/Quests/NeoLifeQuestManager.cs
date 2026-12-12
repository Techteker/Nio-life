using System;
using System.Collections.Generic;
using UnityEngine;
using NeoLife.Backend;

namespace NeoLife.Quests
{
    [Serializable]
    public sealed class NeoLifeQuestProgress
    {
        public string questId;
        public int current;
        public bool accepted;
        public bool completed;\n        public bool claimed;
    }

    // Local gameplay progress + optional Supabase progress mirror.
    // This client never grants coins, XP, inventory items or wallet transactions.
    public sealed class NeoLifeQuestManager : MonoBehaviour
    {
        [SerializeField] private List<NeoLifeQuestDefinition> questDefinitions = new List<NeoLifeQuestDefinition>();
        [SerializeField] private NeoLifeQuestClient backendClient;
        [SerializeField] private bool loadLocalProgressOnAwake = true;

        private readonly Dictionary<string, NeoLifeQuestProgress> progressById =
            new Dictionary<string, NeoLifeQuestProgress>();

        public event Action<NeoLifeQuestDefinition, NeoLifeQuestProgress> ProgressChanged;
        public event Action<NeoLifeQuestDefinition> QuestCompleted;

        private void Awake()
        {
            if (loadLocalProgressOnAwake) LoadLocalProgress();
        }

        public IReadOnlyList<NeoLifeQuestDefinition> Definitions => questDefinitions;

        public bool AcceptQuest(string questId)
        {
            var definition = FindDefinition(questId);
            if (definition == null) return false;

            var state = GetOrCreate(questId);
            if (state.accepted || state.completed) return false;

            state.accepted = true;
            Save(state);
            backendClient?.AcceptQuest(questId, definition.targetCount);
            ProgressChanged?.Invoke(definition, state);
            return true;
        }

        // Call from collection, NPC, enemy, fishing, shop and region gameplay events.
        public void ReportProgress(NeoLifeQuestObjective objective, string targetId, int amount = 1)
        {
            if (amount <= 0 || string.IsNullOrWhiteSpace(targetId)) return;

            foreach (var definition in questDefinitions)
            {
                if (definition == null || definition.objective != objective ||
                    !MatchesTarget(definition.objectiveTargetId, targetId))
                    continue;

                if (!progressById.TryGetValue(definition.questId, out var state) ||
                    !state.accepted || state.completed) continue;

                state.current = Mathf.Min(definition.targetCount, state.current + amount);
                if (state.current >= definition.targetCount)
                {
                    state.completed = true;
                    QuestCompleted?.Invoke(definition);
                }

                Save(state);
                backendClient?.SaveProgress(state.questId, objective.ToString(), targetId, amount);
                ProgressChanged?.Invoke(definition, state);
            }
        }

        public NeoLifeQuestProgress GetProgress(string questId)
        {
            return progressById.TryGetValue(questId, out var state) ? state : null;
        }

        public void ClaimReward(string questId, Action onSuccess = null, Action<string> onError = null)
        {
            if (backendClient == null)
            {
                onError?.Invoke("Quest backend is not configured.");
                return;
            }
            var state = GetProgress(questId);
            if (state == null || !state.completed || state.claimed)
            {
                onError?.Invoke("This quest is not ready to claim.");
                return;
            }
            backendClient.ClaimQuestReward(questId, _ =>
            {
                state.claimed = true;
                Save(state);
                var definition = FindDefinition(questId);
                if (definition != null) ProgressChanged?.Invoke(definition, state);
                onSuccess?.Invoke();
            }, onError);
        }

        public int ActiveQuestCount
        {
            get
            {
                int count = 0;
                foreach (var state in progressById.Values)
                    if (state.accepted && !state.completed) count++;
                return count;
            }
        }

        private bool MatchesTarget(string configuredTarget, string actualTarget)
        {
            if (string.Equals(configuredTarget, actualTarget, StringComparison.OrdinalIgnoreCase)) return true;
            return configuredTarget == "any_collectible" || configuredTarget == "any_shop" ||
                configuredTarget == "any_fish" || configuredTarget == "any_region";
        }

        private NeoLifeQuestDefinition FindDefinition(string questId)
        {
            return questDefinitions.Find(q => q != null && q.questId == questId);
        }

        private NeoLifeQuestProgress GetOrCreate(string questId)
        {
            if (!progressById.TryGetValue(questId, out var state))
            {
                state = new NeoLifeQuestProgress { questId = questId };
                progressById.Add(questId, state);
            }
            return state;
        }

        private void Save(NeoLifeQuestProgress state)
        {
            PlayerPrefs.SetString("neo_quest_" + state.questId, JsonUtility.ToJson(state));
            PlayerPrefs.Save();
        }

        private void LoadLocalProgress()
        {
            foreach (var definition in questDefinitions)
            {
                if (definition == null || string.IsNullOrWhiteSpace(definition.questId)) continue;
                string key = "neo_quest_" + definition.questId;
                if (!PlayerPrefs.HasKey(key)) continue;
                var state = JsonUtility.FromJson<NeoLifeQuestProgress>(PlayerPrefs.GetString(key));
                if (state != null) progressById[definition.questId] = state;
            }
        }
    }
}
