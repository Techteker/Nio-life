using System.Collections.Generic;
using UnityEngine;

namespace NeoLife.Player
{
    /// <summary>
    /// Keeps the selected gameplay form and its visual root in sync.
    /// If any visual roots are configured, a form without a matching root is unavailable.
    /// If no roots are configured, logical-only switching remains available for controller tests.
    /// </summary>
    public sealed class NeoLifeFormSwitcher : MonoBehaviour
    {
        [SerializeField] private NeoLifeThirdPersonController controller;

        [Header("Optional visual roots - assign imported Human, Snake and Dragon assets")]
        [SerializeField] private GameObject humanVisual;
        [SerializeField] private GameObject snakeVisual;
        [SerializeField] private GameObject dragonVisual;

        private readonly HashSet<NeoLifeForm> warnedMissingVisual = new HashSet<NeoLifeForm>();

        private bool HasAnyVisualRoot =>
            humanVisual != null || snakeVisual != null || dragonVisual != null;

        private void Awake()
        {
            if (controller == null)
                controller = GetComponent<NeoLifeThirdPersonController>();

            if (controller == null)
                controller = GetComponentInParent<NeoLifeThirdPersonController>();

            if (controller == null)
                controller = FindObjectOfType<NeoLifeThirdPersonController>();
        }

        private void Start()
        {
            if (controller != null && HasAnyVisualRoot)
                ApplyVisual(controller.CurrentForm);
        }

        public void SelectHuman() => SetForm(NeoLifeForm.Human);
        public void SelectSnake() => SetForm(NeoLifeForm.Snake);
        public void SelectDragon() => SetForm(NeoLifeForm.Dragon);

        // Kept as a void method so existing Unity UI Button events remain compatible.
        public void SetForm(NeoLifeForm form)
        {
            TrySetForm(form);
        }

        public bool TrySetForm(NeoLifeForm form)
        {
            if (controller == null)
            {
                Debug.LogError("NEO LIFE: Form switch failed - assign a NeoLifeThirdPersonController.", this);
                return false;
            }

            if (!IsValidForm(form))
            {
                Debug.LogWarning("NEO LIFE: Unknown form selection was ignored.", this);
                return false;
            }

            GameObject targetVisual = GetVisual(form);

            // With at least one visual assigned, never enter a form whose model is missing.
            // With no visual roots assigned, allow logic-only switching for greybox tests.
            if (HasAnyVisualRoot && targetVisual == null)
            {
                if (warnedMissingVisual.Add(form))
                    Debug.LogWarning($"NEO LIFE: {form} form is unavailable because its visual root is not assigned.", this);
                return false;
            }

            controller.SetForm(form);

            if (HasAnyVisualRoot)
                ApplyVisual(form);

            return true;
        }

        private void ApplyVisual(NeoLifeForm form)
        {
            if (humanVisual != null) humanVisual.SetActive(form == NeoLifeForm.Human);
            if (snakeVisual != null) snakeVisual.SetActive(form == NeoLifeForm.Snake);
            if (dragonVisual != null) dragonVisual.SetActive(form == NeoLifeForm.Dragon);
        }

        private GameObject GetVisual(NeoLifeForm form)
        {
            switch (form)
            {
                case NeoLifeForm.Human: return humanVisual;
                case NeoLifeForm.Snake: return snakeVisual;
                case NeoLifeForm.Dragon: return dragonVisual;
                default: return null;
            }
        }

        private static bool IsValidForm(NeoLifeForm form)
        {
            return form == NeoLifeForm.Human ||
                   form == NeoLifeForm.Snake ||
                   form == NeoLifeForm.Dragon;
        }
    }
}