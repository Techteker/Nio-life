using UnityEngine;

namespace NeoLife.Quests
{
    // Put this on a trigger volume for a collectable, region gate, shop, fishing spot or NPC.
    // For enemy defeats, call Report(...) from the enemy's defeat/death event instead.
    public sealed class NeoLifeQuestObjectiveReporter : MonoBehaviour
    {
        [SerializeField] private NeoLifeQuestManager questManager;
        [SerializeField] private NeoLifeRecurringMissionScheduler recurringScheduler;
        [SerializeField] private NeoLifeQuestObjective objective = NeoLifeQuestObjective.CollectItem;
        [SerializeField] private string targetId = "flower_glow";
        [SerializeField, Min(1)] private int amount = 1;
        [SerializeField] private bool oneTime = true;
        private bool reported;

        private void OnTriggerEnter(Collider other)
        {
            if (reported || !other.CompareTag("Player") || (questManager == null && recurringScheduler == null)) return;
            Report();
        }

        public void Report()
        {
            if (reported || (questManager == null && recurringScheduler == null)) return;
            questManager?.ReportProgress(objective, targetId, amount);
            recurringScheduler?.ReportProgress(objective, targetId, amount);
            if (oneTime) reported = true;
        }
    }
}
