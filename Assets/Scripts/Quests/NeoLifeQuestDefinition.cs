using UnityEngine;

namespace NeoLife.Quests
{
    public enum NeoLifeQuestObjective
    {
        CollectItem,
        VisitRegion,
        TalkToNpc,
        DefeatEnemy,
        CatchFish,
        VisitShop,
        Custom
    }

    [CreateAssetMenu(fileName = "Quest_", menuName = "NEO LIFE/Quest Definition")]
    public sealed class NeoLifeQuestDefinition : ScriptableObject
    {
        [Header("Identity")]
        public string questId;
        public string title;
        [TextArea(2, 5)] public string description;
        public string regionId = "neo_city";
        public string objectiveTargetId;
        public NeoLifeQuestObjective objective = NeoLifeQuestObjective.Custom;

        [Header("Progress")]
        [Min(1)] public int targetCount = 1;

        [Header("Display only — rewards are not granted by this client asset")]
        [Min(0)] public int rewardCoins;
        [Min(0)] public int rewardXp;

        private void OnValidate()
        {
            targetCount = Mathf.Max(1, targetCount);
            rewardCoins = Mathf.Max(0, rewardCoins);
            rewardXp = Mathf.Max(0, rewardXp);
        }
    }
}
