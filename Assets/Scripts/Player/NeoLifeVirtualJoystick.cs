using UnityEngine;
using UnityEngine.EventSystems;

namespace NeoLife.Player
{
    // Attach to the joystick background UI Image (Raycast Target enabled).
    public sealed class NeoLifeVirtualJoystick : MonoBehaviour,
        IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        [SerializeField] private RectTransform background;
        [SerializeField] private RectTransform handle;
        [SerializeField] private NeoLifeMobileInput input;
        [SerializeField, Range(0.25f, 1f)] private float handleRange = 0.75f;

        private int activePointerId = int.MinValue;

        private void Awake()
        {
            if (background == null) background = transform as RectTransform;
            if (input == null) input = FindObjectOfType<NeoLifeMobileInput>();
            if (background == null || handle == null || input == null)
                Debug.LogError("NeoLifeVirtualJoystick: assign Background, Handle and MobileInput.", this);
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (activePointerId != int.MinValue) return;
            activePointerId = eventData.pointerId;
            UpdateJoystick(eventData);
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (eventData.pointerId == activePointerId) UpdateJoystick(eventData);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (eventData.pointerId != activePointerId) return;
            ResetJoystick();
        }

        private void UpdateJoystick(PointerEventData eventData)
        {
            if (background == null || handle == null || input == null) return;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                background, eventData.position, eventData.pressEventCamera, out Vector2 localPoint))
                return;

            float radius = Mathf.Min(background.rect.width, background.rect.height) * 0.5f * handleRange;
            Vector2 direction = radius > 0f ? Vector2.ClampMagnitude(localPoint / radius, 1f) : Vector2.zero;
            handle.anchoredPosition = direction * radius;
            input.SetMove(direction);
        }

        private void ResetJoystick()
        {
            activePointerId = int.MinValue;
            if (handle != null) handle.anchoredPosition = Vector2.zero;
            if (input != null) input.StopMove();
        }

        private void OnDisable() => ResetJoystick();
    }
}