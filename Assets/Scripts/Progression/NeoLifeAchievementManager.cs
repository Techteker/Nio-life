using System;
using System.Collections.Generic;
using UnityEngine;

namespace NeoLife.Progression
{
    [Serializable]
    public sealed class NeoLifeAchievementProgress
    {
        public string achievementId;
        public int current;
        public bool unlocked;
    }

    public sealed class NeoLifeAchievementManager : MonoBehaviour
    {
        [SerializeField] private NeoLifePlayerProgression progression;
        [SerializeField] private List<NeoLifeAchievementDefinition> achievements = new List<NeoLifeAchievementDefinition>();
        [SerializeField] private List<NeoLifeCharacterTitleDefinition> titles = new List<NeoLifeCharacterTitleDefinition>();

        private readonly Dictionary<string, NeoLifeAchievementProgress> progress = new Dictionary<string, NeoLifeAchievementProgress>();
        private readonly HashSet<string> unlockedTitles = new HashSet<string>();
        private string equippedTitleId;
        private const string SaveKey = "neo_achievement_state_v1";

        public event Action Changed;
        public event Action<NeoLifeAchievementDefinition> AchievementUnlocked;
        public event Action<NeoLifeCharacterTitleDefinition> TitleUnlocked;
        public IReadOnlyList<NeoLifeAchievementDefinition> Achievements => achievements;
        public IReadOnlyList<NeoLifeCharacterTitleDefinition> Titles => titles;
        public string EquippedTitleId => equippedTitleId;
        public string EquippedTitleName => titles.Find(t => t != null && t.titleId == equippedTitleId)?.displayName ?? string.Empty;

        private void Awake()
        {
            if (progression == null) progression = GetComponent<NeoLifePlayerProgression>();
            Load();
            CheckLevelTitles();
        }

        private void Start()
        {
            CheckLevelTitles();
        }

        private void OnEnable()
        {
            if (progression != null) progression.LevelUp += OnLevelUp;
        }

        private void OnDisable()
        {
            if (progression != null) progression.LevelUp -= OnLevelUp;
        }

        public NeoLifeAchievementProgress GetProgress(string achievementId)
        {
            return progress.TryGetValue(achievementId, out var value) ? value : null;
        }

        public void ReportProgress(string achievementId, int amount = 1)
        {
            if (amount <= 0) return;
            var definition = achievements.Find(a => a != null && a.achievementId == achievementId);
            if (definition == null) return;
            var state = GetOrCreate(definition);
            if (state.unlocked) return;
            state.current = Mathf.Min(Mathf.Max(1, definition.targetCount), state.current + amount);
            if (state.current >= Mathf.Max(1, definition.targetCount))
            {
                state.unlocked = true;
                AchievementUnlocked?.Invoke(definition);
                if (!string.IsNullOrWhiteSpace(definition.unlocksTitleId))
                    UnlockTitle(definition.unlocksTitleId);
            }
            Save();
        }

        public bool EquipTitle(string titleId)
        {
            if (string.IsNullOrWhiteSpace(titleId) || !unlockedTitles.Contains(titleId)) return false;
            equippedTitleId = titleId;
            Save();
            return true;
        }

        public bool IsTitleUnlocked(string titleId) => !string.IsNullOrWhiteSpace(titleId) && unlockedTitles.Contains(titleId);

        private void OnLevelUp(int newLevel) => CheckLevelTitles();

        private void CheckLevelTitles()
        {
            if (progression == null) return;
            foreach (var title in titles)
            {
                if (title == null || string.IsNullOrWhiteSpace(title.titleId)) continue;
                if (progression.Level >= title.requiredLevel) UnlockTitle(title.titleId);
            }
        }

        private void UnlockTitle(string titleId)
        {
            var definition = titles.Find(t => t != null && t.titleId == titleId);
            if (definition == null || !unlockedTitles.Add(titleId)) return;
            TitleUnlocked?.Invoke(definition);
            Save();
        }

        private NeoLifeAchievementProgress GetOrCreate(NeoLifeAchievementDefinition definition)
        {
            if (!progress.TryGetValue(definition.achievementId, out var state))
            {
                state = new NeoLifeAchievementProgress { achievementId = definition.achievementId };
                progress.Add(definition.achievementId, state);
            }
            return state;
        }

        private void Save()
        {
            var data = new SaveData
            {
                progress = new List<NeoLifeAchievementProgress>(progress.Values).ToArray(),
                unlockedTitles = new List<string>(unlockedTitles).ToArray(),
                equippedTitleId = equippedTitleId
            };
            PlayerPrefs.SetString(SaveKey, JsonUtility.ToJson(data));
            PlayerPrefs.Save();
            Changed?.Invoke();
        }

        private void Load()
        {
            if (!PlayerPrefs.HasKey(SaveKey)) return;
            var data = JsonUtility.FromJson<SaveData>(PlayerPrefs.GetString(SaveKey));
            if (data == null) return;
            progress.Clear();
            if (data.progress != null)
                foreach (var item in data.progress)
                    if (item != null && !string.IsNullOrWhiteSpace(item.achievementId))
                        progress[item.achievementId] = item;
            unlockedTitles.Clear();
            if (data.unlockedTitles != null)
                foreach (var id in data.unlockedTitles)
                    if (!string.IsNullOrWhiteSpace(id)) unlockedTitles.Add(id);
            equippedTitleId = data.equippedTitleId;
            if (!string.IsNullOrWhiteSpace(equippedTitleId) && !unlockedTitles.Contains(equippedTitleId))
                equippedTitleId = string.Empty;
        }

        [Serializable] private sealed class SaveData
        {
            public NeoLifeAchievementProgress[] progress;
            public string[] unlockedTitles;
            public string equippedTitleId;
        }
    }
}
