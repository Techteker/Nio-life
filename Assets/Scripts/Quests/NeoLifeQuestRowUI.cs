using UnityEngine;
using UnityEngine.UI;
using System;

namespace NeoLife.Quests
{
    public sealed class NeoLifeQuestRowUI : MonoBehaviour
    {
        [SerializeField] private Button selectButton;
        [SerializeField] private Text titleText;
        [SerializeField] private Text summaryText;
        [SerializeField] private Text statusText;

        public void Bind(NeoLifeQuestDefinition definition, NeoLifeQuestProgress progress, Action onSelected)
        {
            if (definition == null) return;
            if (titleText != null) titleText.text = definition.title;
            if (summaryText != null)
            {
                int current = progress != null ? progress.current : 0;
                summaryText.text = progress != null && progress.accepted
                    ? current + " / " + definition.targetCount + " • " + definition.description
                    : definition.description;
            }
            if (statusText != null)
            {
                statusText.text = progress == null || !progress.accepted ? "AVAILABLE" :
                    progress.completed ? "COMPLETED" : "ACTIVE";
            }
            if (selectButton != null)
            {
                selectButton.onClick.RemoveAllListeners();
                selectButton.onClick.AddListener(() => onSelected?.Invoke());
            }
        }
    }
}
