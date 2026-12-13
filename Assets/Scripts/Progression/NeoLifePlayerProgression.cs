using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace NeoLife.Progression
{
    [Serializable] public sealed class ProgressionIntEvent : UnityEvent<int> { }

    public sealed class NeoLifePlayerProgression : MonoBehaviour
    {
        [SerializeField, Min(1)] private int startingLevel = 1;
        [SerializeField, Min(1)] private int baseXpToNextLevel = 100;
        [SerializeField, Min(0)] private int xpIncreasePerLevel = 25;
        [SerializeField, Min(0)] private int skillPointsPerLevel = 1;
        [SerializeField] private List<NeoLifeSkillDefinition> skills = new List<NeoLifeSkillDefinition>();
        [SerializeField] private ProgressionIntEvent onXpChanged = new ProgressionIntEvent();
        [SerializeField] private ProgressionIntEvent onLevelChanged = new ProgressionIntEvent();
        [SerializeField] private ProgressionIntEvent onSkillPointsChanged = new ProgressionIntEvent();
        [SerializeField] private UnityEvent onStatsChanged = new UnityEvent();

        private readonly HashSet<string> unlockedSkills = new HashSet<string>();
        private int level, totalXp, xpIntoLevel, skillPoints;
        private float strengthPoints, speedPoints, defencePoints;
        private string SaveKey => "neo_progression_v1";
        public event Action Changed;
        public event Action<int> LevelUp;

        public int Level => level;
        public int TotalXp => totalXp;
        public int XpIntoLevel => xpIntoLevel;
        public int XpToNextLevel => Mathf.Max(1, baseXpToNextLevel + (level - 1) * xpIncreasePerLevel);
        public int SkillPoints => skillPoints;
        public float Strength => 1f + strengthPoints + SkillBonus(s => s.strengthBonus);
        public float Speed => 1f + speedPoints + SkillBonus(s => s.speedBonus);
        public float Defence => 1f + defencePoints + SkillBonus(s => s.defenceBonus);

        private void Awake()
        {
            Load();
        }

        public void AddExperience(int amount)
        {
            if (amount <= 0) return;
            totalXp += amount;
            xpIntoLevel += amount;
            bool leveled = false;
            while (xpIntoLevel >= XpToNextLevel)
            {
                xpIntoLevel -= XpToNextLevel;
                level++;
                skillPoints += skillPointsPerLevel;
                leveled = true;
                onLevelChanged?.Invoke(level);
                LevelUp?.Invoke(level);
            }
            onXpChanged?.Invoke(xpIntoLevel);
            if (leveled) onSkillPointsChanged?.Invoke(skillPoints);
            Save();
        }

        // Use a stable server-issued quest/claim ID if this local prototype is later replaced by cloud progression.
        public bool AwardQuestExperienceOnce(string claimId, int amount)
        {
            if (string.IsNullOrWhiteSpace(claimId) || amount <= 0) return false;
            string key = "neo_xp_claim_" + claimId;
            if (PlayerPrefs.GetInt(key, 0) == 1) return false;
            PlayerPrefs.SetInt(key, 1);
            AddExperience(amount);
            return true;
        }

        public bool HasSkill(string skillId) => !string.IsNullOrWhiteSpace(skillId) && unlockedSkills.Contains(skillId);

        public bool HasAbility(string abilityId)
        {
            if (string.IsNullOrWhiteSpace(abilityId)) return true;
            return skills.Exists(s => s != null && s.unlocksAbilityId == abilityId && unlockedSkills.Contains(s.skillId));
        }

        public bool UnlockSkill(string skillId)
        {
            var skill = skills.Find(s => s != null && s.skillId == skillId);
            if (skill == null || string.IsNullOrWhiteSpace(skillId) || unlockedSkills.Contains(skillId)) return false;
            if (level < skill.requiredLevel || skillPoints < skill.pointCost) return false;
            skillPoints -= skill.pointCost;
            unlockedSkills.Add(skillId);
            onSkillPointsChanged?.Invoke(skillPoints);
            onStatsChanged?.Invoke();
            Save();
            return true;
        }

        public bool SpendAttributePoint(string attribute)
        {
            if (skillPoints <= 0) return false;
            switch ((attribute ?? string.Empty).Trim().ToLowerInvariant())
            {
                case "strength": strengthPoints += 1f; break;
                case "speed": speedPoints += 1f; break;
                case "defence":
                case "defense": defencePoints += 1f; break;
                default: return false;
            }
            skillPoints--;
            onSkillPointsChanged?.Invoke(skillPoints);
            onStatsChanged?.Invoke();
            Save();
            return true;
        }

        public bool IsSkillAvailable(string skillId)
        {
            var skill = skills.Find(s => s != null && s.skillId == skillId);
            return skill != null && !HasSkill(skillId) && level >= skill.requiredLevel && skillPoints >= skill.pointCost;
        }

        private float SkillBonus(Func<NeoLifeSkillDefinition, float> selector)
        {
            float value = 0f;
            foreach (var skill in skills)
                if (skill != null && unlockedSkills.Contains(skill.skillId))
                    value += selector(skill);
            return value;
        }

        private void Save()
        {
            var data = new ProgressionSave
            {
                level = level, totalXp = totalXp, xpIntoLevel = xpIntoLevel, skillPoints = skillPoints,
                strengthPoints = strengthPoints, speedPoints = speedPoints, defencePoints = defencePoints,
                unlockedSkills = new List<string>(unlockedSkills).ToArray()
            };
            PlayerPrefs.SetString(SaveKey, JsonUtility.ToJson(data));
            PlayerPrefs.Save();
            Changed?.Invoke();
        }

        private void Load()
        {
            if (!PlayerPrefs.HasKey(SaveKey))
            {
                level = startingLevel;
                Save();
                Publish();
                return;
            }
            var data = JsonUtility.FromJson<ProgressionSave>(PlayerPrefs.GetString(SaveKey));
            if (data == null) { level = startingLevel; Publish(); return; }
            level = Mathf.Max(startingLevel, data.level);
            totalXp = Mathf.Max(0, data.totalXp);
            xpIntoLevel = Mathf.Max(0, data.xpIntoLevel);
            skillPoints = Mathf.Max(0, data.skillPoints);
            strengthPoints = Mathf.Max(0f, data.strengthPoints);
            speedPoints = Mathf.Max(0f, data.speedPoints);
            defencePoints = Mathf.Max(0f, data.defencePoints);
            unlockedSkills.Clear();
            if (data.unlockedSkills != null)
                foreach (var id in data.unlockedSkills)
                    if (!string.IsNullOrWhiteSpace(id)) unlockedSkills.Add(id);
            Publish();
        }

        private void Publish()
        {
            onXpChanged?.Invoke(xpIntoLevel);
            onLevelChanged?.Invoke(level);
            onSkillPointsChanged?.Invoke(skillPoints);
            onStatsChanged?.Invoke();
        }

        [Serializable] private sealed class ProgressionSave
        {
            public int level, totalXp, xpIntoLevel, skillPoints;
            public float strengthPoints, speedPoints, defencePoints;
            public string[] unlockedSkills;
        }
    }
}
