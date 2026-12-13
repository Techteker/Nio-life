using UnityEngine;

namespace NeoLife.Progression
{
    [CreateAssetMenu(fileName = "Achievement_", menuName = "NEO LIFE/Progression/Achievement Definition")]
    public sealed class NeoLifeAchievementDefinition : ScriptableObject
    {
        public string achievementId;
        public string title;
        [TextArea(2, 4)] public string description;
        [Min(1)] public int targetCount = 1;
        public Sprite badgeIcon;
        public string unlocksTitleId;
    }
}
