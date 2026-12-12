using UnityEngine;
using UnityEngine.EventSystems;

namespace NeoLife.Player
{
    public sealed class NeoLifeMobileActionButton : MonoBehaviour,
        IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
    {
        public enum ActionType { Jump, Sprint, FlyUp, FlyDown }

        [SerializeField] private ActionType action = ActionType.Jump;
        [SerializeField] private NeoLifeMobileInput mobileInput;
        [SerializeField] private NeoLifeThirdPersonController playerController;

        private void Awake()
        {
            if (mobileInput == null) mobileInput = FindObjectOfType<NeoLifeMobileInput>();
            if (playerController == null) playerController = FindObjectOfType<NeoLifeThirdPersonController>();
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            switch (action)
            {
                case ActionType.Jump:
                    if (playerController != null) playerController.QueueJump();
                    break;
                case ActionType.Sprint:
                    if (mobileInput != null) mobileInput.SetSprint(true);
                    break;
                case ActionType.FlyUp:
                    if (mobileInput != null) mobileInput.SetFly(1f);
                    break;
                case ActionType.FlyDown:
                    if (mobileInput != null) mobileInput.SetFly(-1f);
                    break;
            }
        }

        public void OnPointerUp(PointerEventData eventData) => Release();
        public void OnPointerExit(PointerEventData eventData) => Release();

        private void Release()
        {
            if (mobileInput == null) return;
            if (action == ActionType.Sprint) mobileInput.SetSprint(false);
            if (action == ActionType.FlyUp || action == ActionType.FlyDown) mobileInput.StopFly();
        }

        private void OnDisable() => Release();
    }
}