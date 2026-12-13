using UnityEngine;

namespace NeoLife.Progression
{
    [CreateAssetMenu(fileName = "Skill_", menuName = "NEO LIFE/Progression/Skill Definition")]
    public sealed class NeoLifeSkillDefinition : ScriptableObject
    {
        [Header("Identity")]
        public string skillId;
        public string displayName;
        [TextArea(2, 4)] public string description;
        public int requiredLevel = 1;
        public int pointCost = 1;
        public string unlocksAbilityId;

        [Header("Bonuses")]
        public float strengthBonus;
        public float speedBonus;
        public float defenceBonus;

        private void OnValidate()
        {
            requiredLevel = Mathf.Max(1, requiredLevel);
            pointCost = Mathf.Max(1, pointCost);
            strengthBonus = Mathf.Max(0f, strengthBonus);
            speedBonus = Mathf.Max(0f, speedBonus);
            defenceBonus = Mathf.Max(0f, defenceBonus);
        }
    }
}
