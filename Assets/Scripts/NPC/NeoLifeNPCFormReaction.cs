using System;
using UnityEngine;
using UnityEngine.Events;

namespace NeoLife.NPC
{
    /// <summary>Configure one response per player form. Call SetPlayerForm from the form-switch event.</summary>
    public sealed class NeoLifeNPCFormReaction : MonoBehaviour
    {
        [Serializable]
        public sealed class FormResponse
        {
            [Tooltip("0 Human, 1 Snake, 2 Dragon")]
            [Range(0,2)] public int form;
            [TextArea] public string dialogue;
            public UnityEvent onReaction;
        }

        [SerializeField] private FormResponse[] responses = Array.Empty<FormResponse>();
        [SerializeField] private bool reactOnlyWhenFormChanges = true;
        private int lastForm = -1;

        public event Action<string> ReactionDialogue;

        public void SetPlayerForm(int form)
        {
            form = Mathf.Clamp(form, 0, 2);
            if (reactOnlyWhenFormChanges && form == lastForm) return;
            lastForm = form;
            foreach (var response in responses)
            {
                if (response == null || response.form != form) continue;
                if (!string.IsNullOrWhiteSpace(response.dialogue))
                    ReactionDialogue?.Invoke(response.dialogue);
                response.onReaction?.Invoke();
                return;
            }
        }
    }
}