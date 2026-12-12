using UnityEngine;
using UnityEngine.UI;

namespace NeoLife.Quests
{
    // Compact daily/weekly mission panel. Reward values are previews only.
    public sealed class NeoLifeRecurringMissionUI : MonoBehaviour
    {
        [SerializeField] private NeoLifeRecurringMissionScheduler scheduler;
        [Header("Daily")]
        [SerializeField] private Text dailyTitle;
        [SerializeField] private Text dailyDescription;
        [SerializeField] private Text dailyProgress;
        [SerializeField] private Text dailyCountdown;
        [SerializeField] private Text dailyRewardPreview;
        [SerializeField] private Button dailyAcceptButton;
        [Header("Weekly")]
        [SerializeField] private Text weeklyTitle;
        [SerializeField] private Text weeklyDescription;
        [SerializeField] private Text weeklyProgress;
        [SerializeField] private Text weeklyCountdown;
        [SerializeField] private Text weeklyRewardPreview;
        [SerializeField] private Button weeklyAcceptButton;
        private float countdownRefresh;

        private void OnEnable()
        {
            if (scheduler != null)
            {
                scheduler.MissionsRefreshed += Refresh;
                scheduler.ProgressChanged += HandleProgressChanged;
            }
            HookButtons();
            Refresh();
        }

        private void OnDisable()
        {
            if (scheduler != null)
            {
                scheduler.MissionsRefreshed -= Refresh;
                scheduler.ProgressChanged -= HandleProgressChanged;
            }
        }

        private void Update()
        {
            countdownRefresh += Time.unscaledDeltaTime;
            if (countdownRefresh < 1f) return;
            countdownRefresh = 0f;
            RefreshCountdowns();
        }

        public void Refresh()
        {
            if (scheduler == null) return;
            BindMission(scheduler.ActiveDaily, scheduler.DailyProgress,
                dailyTitle, dailyDescription, dailyProgress, dailyRewardPreview, dailyAcceptButton);
            BindMission(scheduler.ActiveWeekly, scheduler.WeeklyProgress,
                weeklyTitle, weeklyDescription, weeklyProgress, weeklyRewardPreview, weeklyAcceptButton);
            RefreshCountdowns();
            HookButtons();
        }

        private void BindMission(NeoLifeQuestDefinition definition, NeoLifeRecurringMissionProgress progress,
            Text title, Text description, Text progressText, Text rewardText, Button acceptButton)
        {
            if (definition == null)
            {
                Set(title, "No mission configured");
                Set(description, "Add mission assets to the scheduler rotation.");
                Set(progressText, "");
                Set(rewardText, "");
                if (acceptButton != null) acceptButton.gameObject.SetActive(false);
                return;
            }

            int current = progress != null ? progress.current : 0;
            bool accepted = progress != null && progress.accepted;
            bool completed = progress != null && progress.completed;
            Set(title, definition.title);
            Set(description, definition.description);
            Set(progressText, current + " / " + definition.targetCount +
                (completed ? " • Completed" : accepted ? " • In Progress" : " • Available"));
            Set(rewardText, definition.rewardCoins + " Coins • " + definition.rewardXp + " XP preview");
            if (acceptButton != null)
            {
                acceptButton.gameObject.SetActive(!accepted && !completed);
                acceptButton.interactable = !accepted && !completed;
            }
        }

        private void HookButtons()
        {
            if (dailyAcceptButton != null)
            {
                dailyAcceptButton.onClick.RemoveListener(AcceptDaily);
                dailyAcceptButton.onClick.AddListener(AcceptDaily);
            }
            if (weeklyAcceptButton != null)
            {
                weeklyAcceptButton.onClick.RemoveListener(AcceptWeekly);
                weeklyAcceptButton.onClick.AddListener(AcceptWeekly);
            }
        }

        private void AcceptDaily()
        {
            if (scheduler != null && scheduler.AcceptDaily()) Refresh();
        }

        private void AcceptWeekly()
        {
            if (scheduler != null && scheduler.AcceptWeekly()) Refresh();
        }

        private void HandleProgressChanged(NeoLifeQuestDefinition definition, NeoLifeRecurringMissionProgress progress)
        {
            Refresh();
        }

        private void RefreshCountdowns()
        {
            if (scheduler == null) return;
            Set(dailyCountdown, "Resets in " + scheduler.FormatDailyCountdown());
            Set(weeklyCountdown, "Resets in " + scheduler.FormatWeeklyCountdown());
        }

        private void Set(Text target, string value)
        {
            if (target != null) target.text = value;
        }
    }
}
