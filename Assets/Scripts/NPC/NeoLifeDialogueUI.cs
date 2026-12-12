using UnityEngine;
using UnityEngine.UI;

namespace NeoLife.NPC
{
    public sealed class NeoLifeDialogueUI : MonoBehaviour
    {
        [SerializeField] private GameObject panel;
        [SerializeField] private Text speakerLabel;
        [SerializeField] private Text dialogueLabel;
        [SerializeField] private Button nextButton;

        private string speaker;
        private string[] lines = System.Array.Empty<string>();
        private int lineIndex;
        private System.Action onClosed;

        private void Awake()
        {
            if (panel != null) panel.SetActive(false);
            if (nextButton != null) nextButton.onClick.AddListener(Next);
        }

        public void Show(string speakerName, string[] dialogueLines, System.Action closed = null)
        {
            speaker = string.IsNullOrWhiteSpace(speakerName) ? "NPC" : speakerName;
            lines = dialogueLines ?? System.Array.Empty<string>();
            lineIndex = 0;
            onClosed = closed;
            if (panel != null) panel.SetActive(true);
            RenderLine();
        }

        public void Next()
        {
            if (lineIndex + 1 < lines.Length)
            {
                lineIndex++;
                RenderLine();
                return;
            }
            Close();
        }

        public void Close()
        {
            if (panel != null) panel.SetActive(false);
            System.Action callback = onClosed;
            onClosed = null;
            callback?.Invoke();
        }

        private void RenderLine()
        {
            if (speakerLabel != null) speakerLabel.text = speaker;
            if (dialogueLabel != null)
                dialogueLabel.text = lines.Length == 0 ? "..." : lines[lineIndex];
            if (nextButton != null)
            {
                Text buttonText = nextButton.GetComponentInChildren<Text>();
                if (buttonText != null)
                    buttonText.text = lineIndex + 1 < lines.Length ? "Next" : "Close";
            }
        }
    }
}