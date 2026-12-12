using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace NeoLife.Quests
{
    public enum NeoLifeQuestJournalFilter { All, Available, Active, Completed }

    // Mobile-friendly journal controller. Assign legacy Unity UI Text/Button references in Inspector.
    public sealed class NeoLifeQuestJournalUI : MonoBehaviour
    {
        [Header("Data")]
        [SerializeField] private NeoLifeQuestManager questManager;

        [Header("Journal")]
        [SerializeField] private GameObject journalPanel;
        [SerializeField] private Transform listContent;
        [SerializeField] private NeoLifeQuestRowUI rowPrefab;
        [SerializeField] private Text countText;
        [SerializeField] private Text emptyText;

        [Header("Quest details")]
        [SerializeField] private Text detailTitle;
        [SerializeField] private Text detailDescription;
        [SerializeField] private Text detailObjective;
        [SerializeField] private Text detailProgress;
        [SerializeField] private Text detailRewards;
        [SerializeField] private Text detailStatus;
        [SerializeField] private Button acceptButton;
        [SerializeField] private Button claimButton;
        [SerializeField] private Text claimFeedbackText;

        [Header("Filter buttons")]
        [SerializeField] private Button allButton;
        [SerializeField] private Button availableButton;
        [SerializeField] private Button activeButton;
        [SerializeField] private Button completedButton;

        private readonly List<GameObject> spawnedRows = new List<GameObject>();
        private NeoLifeQuestJournalFilter currentFilter = NeoLifeQuestJournalFilter.All;
        private NeoLifeQuestDefinition selectedDefinition;

        private void OnEnable()
        {
            if (questManager != null)
            {
                questManager.ProgressChanged += HandleProgressChanged;
                questManager.QuestCompleted += HandleQuestCompleted;
            }
            HookFilterButtons();
            Refresh();
        }

        private void OnDisable()
        {
            if (questManager != null)
            {
                questManager.ProgressChanged -= HandleProgressChanged;
                questManager.QuestCompleted -= HandleQuestCompleted;
            }
        }

        public void Open()
        {
            if (journalPanel != null) journalPanel.SetActive(true);
            Refresh();
        }

        public void Close()
        {
            if (journalPanel != null) journalPanel.SetActive(false);
        }

        public void ShowAll() => SetFilter(NeoLifeQuestJournalFilter.All);
        public void ShowAvailable() => SetFilter(NeoLifeQuestJournalFilter.Available);
        public void ShowActive() => SetFilter(NeoLifeQuestJournalFilter.Active);
        public void ShowCompleted() => SetFilter(NeoLifeQuestJournalFilter.Completed);

        public void SetFilter(NeoLifeQuestJournalFilter filter)
        {
            currentFilter = filter;
            Refresh();
        }

        public void Refresh()
        {
            ClearRows();
            if (questManager == null || listContent == null || rowPrefab == null)
            {
                SetText(emptyText, "Quest Journal is not configured.");
                UpdateCounts();
                return;
            }

            int shown = 0;
            foreach (var definition in questManager.Definitions)
            {
                if (definition == null || string.IsNullOrWhiteSpace(definition.questId)) continue;
                var progress = questManager.GetProgress(definition.questId);
                if (!MatchesFilter(progress)) continue;

                var row = Instantiate(rowPrefab, listContent);
                row.Bind(definition, progress, () => SelectQuest(definition));
                spawnedRows.Add(row.gameObject);
                shown++;
            }

            SetText(emptyText, shown == 0 ? "No quests in this section yet." : string.Empty);
            if (emptyText != null) emptyText.gameObject.SetActive(shown == 0);
            UpdateCounts();

            if (selectedDefinition != null)
                SelectQuest(selectedDefinition);
            else if (shown > 0)
            {
                foreach (var definition in questManager.Definitions)
                {
                    if (definition != null && MatchesFilter(questManager.GetProgress(definition.questId)))
                    {
                        SelectQuest(definition);
                        break;
                    }
                }
            }
            else
            {
                ClearDetails();
            }
        }

        private void SelectQuest(NeoLifeQuestDefinition definition)
        {
            selectedDefinition = definition;
            if (definition == null) { ClearDetails(); return; }

            var progress = questManager.GetProgress(definition.questId);
            int current = progress != null ? progress.current : 0;
            bool accepted = progress != null && progress.accepted;
            bool completed = progress != null && progress.completed;

            SetText(detailTitle, definition.title);
            SetText(detailDescription, definition.description);
            SetText(detailObjective, definition.objective + " • " + definition.objectiveTargetId);
            SetText(detailProgress, current + " / " + definition.targetCount);
            SetText(detailRewards, definition.rewardCoins + " Coins  •  " + definition.rewardXp + " XP");
            SetText(detailStatus, completed ? "Completed" : accepted ? "In Progress" : "Available");

            if (acceptButton != null)
            {
                acceptButton.onClick.RemoveAllListeners();
                acceptButton.interactable = !accepted && !completed;
                acceptButton.gameObject.SetActive(!accepted && !completed);
                acceptButton.onClick.AddListener(() =>
                {
                    if (questManager.AcceptQuest(definition.questId))
                        Refresh();
                });
            }

            if (claimButton != null)
            {
                claimButton.onClick.RemoveAllListeners();
                claimButton.gameObject.SetActive(completed && (progress == null || !progress.claimed));
                claimButton.interactable = completed && (progress == null || !progress.claimed);
                claimButton.onClick.AddListener(() =>
                {
                    SetText(claimFeedbackText, "Claiming reward...");
                    claimButton.interactable = false;
                    questManager.ClaimReward(definition.questId,
                        () =>
                        {
                            SetText(claimFeedbackText, "Reward added to your wallet!");
                            Refresh();
                        },
                        error =>
                        {
                            SetText(claimFeedbackText, "Claim failed: " + error);
                            claimButton.interactable = true;
                        });
                });
            }
        }

        private bool MatchesFilter(NeoLifeQuestProgress progress)
        {
            bool accepted = progress != null && progress.accepted;
            bool completed = progress != null && progress.completed;
            switch (currentFilter)
            {
                case NeoLifeQuestJournalFilter.Available: return !accepted && !completed;
                case NeoLifeQuestJournalFilter.Active: return accepted && !completed;
                case NeoLifeQuestJournalFilter.Completed: return completed;
                default: return true;
            }
        }

        private void HookFilterButtons()
        {
            Hook(allButton, ShowAll);
            Hook(availableButton, ShowAvailable);
            Hook(activeButton, ShowActive);
            Hook(completedButton, ShowCompleted);
        }

        private void Hook(Button button, UnityEngine.Events.UnityAction action)
        {
            if (button == null) return;
            button.onClick.RemoveListener(action);
            button.onClick.AddListener(action);
        }

        private void HandleProgressChanged(NeoLifeQuestDefinition definition, NeoLifeQuestProgress progress)
        {
            Refresh();
        }

        private void HandleQuestCompleted(NeoLifeQuestDefinition definition)
        {
            Refresh();
        }

        private void UpdateCounts()
        {
            if (questManager == null) { SetText(countText, ""); return; }
            int total = 0, available = 0, active = 0, completed = 0;
            foreach (var definition in questManager.Definitions)
            {
                if (definition == null) continue;
                total++;
                var p = questManager.GetProgress(definition.questId);
                if (p == null || !p.accepted) available++;
                else if (p.completed) completed++;
                else active++;
            }
            SetText(countText, "All " + total + "   Available " + available +
                "   Active " + active + "   Completed " + completed);
        }

        private void ClearRows()
        {
            foreach (var row in spawnedRows)
                if (row != null) Destroy(row);
            spawnedRows.Clear();
        }

        private void ClearDetails()
        {
            selectedDefinition = null;
            SetText(detailTitle, "Select a quest");
            SetText(detailDescription, "");
            SetText(detailObjective, "");
            SetText(detailProgress, "");
            SetText(detailRewards, "");
            SetText(detailStatus, "");
            if (acceptButton != null) acceptButton.gameObject.SetActive(false);
            if (claimButton != null) claimButton.gameObject.SetActive(false);
            SetText(claimFeedbackText, "");
        }

        private void SetText(Text target, string value)
        {
            if (target != null) target.text = value;
        }
    }
}
