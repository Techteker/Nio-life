using UnityEngine;
using UnityEngine.UI;

namespace NeoLife.Progression
{
    public sealed class NeoLifeCharacterIdentityUI : MonoBehaviour
    {
        [SerializeField] private NeoLifePlayerProgression progression;
        [SerializeField] private NeoLifeAchievementManager achievementManager;
        [SerializeField] private Text levelText;
        [SerializeField] private Text titleText;
        [SerializeField] private Text achievementSummaryText;
        [SerializeField] private Text xpProgressText;
        [SerializeField] private Slider xpSlider;

        private void OnEnable()
        {
            if (progression != null) progression.Changed += Refresh;
            if (achievementManager != null) achievementManager.Changed += Refresh;
            Refresh();
        }

        private void OnDisable()
        {
            if (progression != null) progression.Changed -= Refresh;
            if (achievementManager != null) achievementManager.Changed -= Refresh;
        }

        public void Refresh()
        {
            if (progression != null)
            {
                if (levelText != null) levelText.text = "LEVEL " + progression.Level;
                if (xpProgressText != null) xpProgressText.text = progression.XpIntoLevel + " / " + progression.XpToNextLevel + " XP";
                if (xpSlider != null)
                {
                    xpSlider.minValue = 0f;
                    xpSlider.maxValue = Mathf.Max(1, progression.XpToNextLevel);
                    xpSlider.value = progression.XpIntoLevel;
                }
            }
            if (achievementManager != null)
            {
                if (titleText != null)
                    titleText.text = string.IsNullOrEmpty(achievementManager.EquippedTitleName)
                        ? "No title equipped" : achievementManager.EquippedTitleName;
                if (achievementSummaryText != null)
                {
                    int unlocked = 0;
                    foreach (var definition in achievementManager.Achievements)
                    {
                        var state = definition == null ? null : achievementManager.GetProgress(definition.achievementId);
                        if (state != null && state.unlocked) unlocked++;
                    }
                    achievementSummaryText.text = "Achievements " + unlocked + " / " + achievementManager.Achievements.Count;
                }
            }
        }

        public void EquipTitle(string titleId)
        {
            if (achievementManager != null && achievementManager.EquipTitle(titleId)) Refresh();
        }
    }
}
