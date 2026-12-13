using UnityEngine;
using UnityEngine.UI;

namespace NeoLife.Progression
{
    public sealed class NeoLifeProgressionUI : MonoBehaviour
    {
        [SerializeField] private NeoLifePlayerProgression progression;
        [SerializeField] private Text levelText;
        [SerializeField] private Text xpText;
        [SerializeField] private Text pointsText;
        [SerializeField] private Text strengthText;
        [SerializeField] private Text speedText;
        [SerializeField] private Text defenceText;

        private void OnEnable()
        {
            if (progression != null)
            {
                progression.Changed += Refresh;
                Refresh();
            }
        }

        private void OnDisable()
        {
            if (progression != null) progression.Changed -= Refresh;
        }

        public void Refresh()
        {
            if (progression == null) return;
            if (levelText != null) levelText.text = "Level " + progression.Level;
            if (xpText != null) xpText.text = progression.XpIntoLevel + " / " + progression.XpToNextLevel + " XP";
            if (pointsText != null) pointsText.text = "Skill points: " + progression.SkillPoints;
            if (strengthText != null) strengthText.text = "Strength " + progression.Strength.ToString("0.0");
            if (speedText != null) speedText.text = "Speed " + progression.Speed.ToString("0.0");
            if (defenceText != null) defenceText.text = "Defence " + progression.Defence.ToString("0.0");
        }

        public void SpendStrengthPoint() { if (progression != null && progression.SpendAttributePoint("strength")) Refresh(); }
        public void SpendSpeedPoint() { if (progression != null && progression.SpendAttributePoint("speed")) Refresh(); }
        public void SpendDefencePoint() { if (progression != null && progression.SpendAttributePoint("defence")) Refresh(); }
        public void UnlockSkill(string skillId) { if (progression != null && progression.UnlockSkill(skillId)) Refresh(); }
    }
}
