using System;
using System.Collections.Generic;
using UnityEngine;

namespace NeoLife.Quests
{
    [Serializable]
    public sealed class NeoLifeRecurringMissionProgress
    {
        public string missionId;
        public string periodKey;
        public int current;
        public bool accepted;
        public bool completed;
    }

    // Local prototype scheduler. Daily resets at UTC midnight; weekly resets Monday 00:00 UTC.
    // Device time/progress is not authoritative for valuable rewards.
    public sealed class NeoLifeRecurringMissionScheduler : MonoBehaviour
    {
        [SerializeField] private List<NeoLifeQuestDefinition> dailyRotation = new List<NeoLifeQuestDefinition>();
        [SerializeField] private List<NeoLifeQuestDefinition> weeklyRotation = new List<NeoLifeQuestDefinition>();
        [SerializeField] private bool autoRefreshEverySecond = true;

        private NeoLifeQuestDefinition activeDaily;
        private NeoLifeQuestDefinition activeWeekly;
        private NeoLifeRecurringMissionProgress dailyProgress;
        private NeoLifeRecurringMissionProgress weeklyProgress;
        private float refreshTimer;

        public event Action MissionsRefreshed;
        public event Action<NeoLifeQuestDefinition, NeoLifeRecurringMissionProgress> ProgressChanged;
        public NeoLifeQuestDefinition ActiveDaily => activeDaily;
        public NeoLifeQuestDefinition ActiveWeekly => activeWeekly;
        public NeoLifeRecurringMissionProgress DailyProgress => dailyProgress;
        public NeoLifeRecurringMissionProgress WeeklyProgress => weeklyProgress;
        public TimeSpan DailyTimeRemaining => NextUtcDay() - DateTime.UtcNow;
        public TimeSpan WeeklyTimeRemaining => NextUtcMonday() - DateTime.UtcNow;

        private void Awake() { RefreshPeriods(); }

        private void Update()
        {
            if (!autoRefreshEverySecond) return;
            refreshTimer += Time.unscaledDeltaTime;
            if (refreshTimer < 1f) return;
            refreshTimer = 0f;
            RefreshPeriods();
        }

        public void RefreshPeriods()
        {
            DateTime now = DateTime.UtcNow;
            string dayKey = now.ToString("yyyyMMdd");
            string weekKey = GetWeekKey(now);
            var nextDaily = PickForPeriod(dailyRotation, now.Date.Ticks / TimeSpan.TicksPerDay);
            var nextWeekly = PickForPeriod(weeklyRotation, GetWeekNumber(now));
            bool changed = activeDaily != nextDaily || activeWeekly != nextWeekly ||
                dailyProgress == null || dailyProgress.periodKey != dayKey ||
                weeklyProgress == null || weeklyProgress.periodKey != weekKey;

            activeDaily = nextDaily;
            activeWeekly = nextWeekly;
            dailyProgress = LoadProgress(activeDaily, dayKey);
            weeklyProgress = LoadProgress(activeWeekly, weekKey);
            if (changed) MissionsRefreshed?.Invoke();
        }

        public bool AcceptDaily() => Accept(activeDaily, dailyProgress);
        public bool AcceptWeekly() => Accept(activeWeekly, weeklyProgress);

        public void ReportProgress(NeoLifeQuestObjective objective, string targetId, int amount = 1)
        {
            if (amount <= 0 || string.IsNullOrWhiteSpace(targetId)) return;
            RefreshPeriods();
            Report(activeDaily, dailyProgress, objective, targetId, amount);
            Report(activeWeekly, weeklyProgress, objective, targetId, amount);
        }

        public string FormatDailyCountdown() => FormatTime(DailyTimeRemaining);
        public string FormatWeeklyCountdown() => FormatTime(WeeklyTimeRemaining);

        private bool Accept(NeoLifeQuestDefinition definition, NeoLifeRecurringMissionProgress state)
        {
            if (definition == null || state == null || state.accepted || state.completed) return false;
            state.accepted = true;
            SaveProgress(state);
            ProgressChanged?.Invoke(definition, state);
            return true;
        }

        private void Report(NeoLifeQuestDefinition definition, NeoLifeRecurringMissionProgress state,
            NeoLifeQuestObjective objective, string targetId, int amount)
        {
            if (definition == null || state == null || !state.accepted || state.completed) return;
            if (definition.objective != objective ||
                !MatchesTarget(definition.objectiveTargetId, targetId)) return;
            state.current = Mathf.Min(Mathf.Max(1, definition.targetCount), state.current + amount);
            if (state.current >= Mathf.Max(1, definition.targetCount)) state.completed = true;
            SaveProgress(state);
            ProgressChanged?.Invoke(definition, state);
        }

        private bool MatchesTarget(string configuredTarget, string actualTarget)
        {
            if (string.Equals(configuredTarget, actualTarget, StringComparison.OrdinalIgnoreCase)) return true;
            return configuredTarget == "any_collectible" || configuredTarget == "any_shop" ||
                configuredTarget == "any_fish" || configuredTarget == "any_region";
        }

        private NeoLifeRecurringMissionProgress LoadProgress(NeoLifeQuestDefinition definition, string periodKey)
        {
            if (definition == null) return null;
            string key = MakePrefsKey(definition, periodKey);
            if (PlayerPrefs.HasKey(key))
            {
                var loaded = JsonUtility.FromJson<NeoLifeRecurringMissionProgress>(PlayerPrefs.GetString(key));
                if (loaded != null && loaded.periodKey == periodKey && loaded.missionId == definition.questId)
                    return loaded;
            }
            return new NeoLifeRecurringMissionProgress { missionId = definition.questId, periodKey = periodKey };
        }

        private void SaveProgress(NeoLifeRecurringMissionProgress state)
        {
            if (state == null) return;
            PlayerPrefs.SetString("neo_recurring_" + state.missionId + "_" + state.periodKey, JsonUtility.ToJson(state));
            PlayerPrefs.Save();
        }

        private string MakePrefsKey(NeoLifeQuestDefinition definition, string periodKey)
            => "neo_recurring_" + definition.questId + "_" + periodKey;

        private NeoLifeQuestDefinition PickForPeriod(List<NeoLifeQuestDefinition> pool, long periodNumber)
        {
            if (pool == null || pool.Count == 0) return null;
            int index = (int)(Math.Abs(periodNumber % pool.Count));
            return pool[index];
        }

        private static DateTime NextUtcDay() => DateTime.UtcNow.Date.AddDays(1);

        private static DateTime NextUtcMonday()
        {
            DateTime today = DateTime.UtcNow.Date;
            int days = ((int)DayOfWeek.Monday - (int)today.DayOfWeek + 7) % 7;
            if (days == 0) days = 7;
            return today.AddDays(days);
        }

        private static string GetWeekKey(DateTime utc)
        {
            DateTime monday = utc.Date.AddDays(-(((int)utc.DayOfWeek + 6) % 7));
            return monday.ToString("yyyyMMdd");
        }

        private static long GetWeekNumber(DateTime utc)
        {
            DateTime monday = utc.Date.AddDays(-(((int)utc.DayOfWeek + 6) % 7));
            return monday.Ticks / TimeSpan.TicksPerDay / 7;
        }

        private static string FormatTime(TimeSpan remaining)
        {
            if (remaining < TimeSpan.Zero) remaining = TimeSpan.Zero;
            int hours = (int)remaining.TotalHours;
            return hours.ToString("00") + ":" + remaining.Minutes.ToString("00") + ":" + remaining.Seconds.ToString("00");
        }
    }
}