using UnityEngine;

namespace NeoLife.Player
{
    public sealed class NeoLifeFormSwitcher : MonoBehaviour
    {
        [SerializeField] private NeoLifeThirdPersonController controller;
        [Header("Optional visual roots - assign the corresponding Astra form assets")]
        [SerializeField] private GameObject humanVisual;
        [SerializeField] private GameObject snakeVisual;
        [SerializeField] private GameObject dragonVisual;

        public void SelectHuman() => SetForm(NeoLifeForm.Human);
        public void SelectSnake() => SetForm(NeoLifeForm.Snake);
        public void SelectDragon() => SetForm(NeoLifeForm.Dragon);

        public void SetForm(NeoLifeForm form)
        {
            if (controller == null) return;
            controller.SetForm(form);
            if (humanVisual != null) humanVisual.SetActive(form == NeoLifeForm.Human);
            if (snakeVisual != null) snakeVisual.SetActive(form == NeoLifeForm.Snake);
            if (dragonVisual != null) dragonVisual.SetActive(form == NeoLifeForm.Dragon);
        }
    }
}
