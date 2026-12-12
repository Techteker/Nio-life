using System.Collections.Generic;
using UnityEngine;

namespace NeoLife.Player
{
    /// <summary>
    /// Keeps the selected gameplay form, visual root and camera framing in sync.
    /// A form without an assigned visual is unavailable once any visual root is configured.
    /// </summary>
    public sealed class NeoLifeFormSwitcher : MonoBehaviour
    {
        [SerializeField] private NeoLifeThirdPersonController controller;
        [SerializeField] private NeoLifeCameraFollow cameraFollow;
        [SerializeField] private NeoLifeTransformationFeedback transformationFeedback;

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

            if (cameraFollow == null)
                cameraFollow = FindObjectOfType<NeoLifeCameraFollow>();
        }

        private void Start()
        {
            if (controller == null) return;

            if (HasAnyVisualRoot)
                ApplyVisual(controller.CurrentForm);

            if (cameraFollow != null)
                cameraFollow.SetForm(controller.CurrentForm);
        }

        public void SelectHuman() => SetForm(NeoLifeForm.Human);
        public void SelectSnake() => SetForm(NeoLifeForm.Snake);
        public void SelectDragon() => SetForm(NeoLifeForm.Dragon);

        // Kept void for compatibility with Unity UI Button OnClick events.
        public void SetForm(NeoLifeForm form) => TrySetForm(form);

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

            if (controller.CurrentForm == form)
                return true;

            GameObject targetVisual = GetVisual(form);
            if (HasAnyVisualRoot && targetVisual == null)
            {
                if (warnedMissingVisual.Add(form))
                    Debug.LogWarning($"NEO LIFE: {form} form is unavailable because its visual root is not assigned.", this);
                return false;
            }

            controller.SetForm(form);

            if (HasAnyVisualRoot)
                ApplyVisual(form);

            if (cameraFollow != null)
                cameraFollow.SetForm(form);

            if (transformationFeedback != null)
                transformationFeedback.TryPlay(form);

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