using UnityEngine;
using UnityEngine.EventSystems;

namespace NeoLife.Player
{
    public sealed class NeoLifeMobileInput : MonoBehaviour
    {
        public static Vector2 Move { get; private set; }
        public static bool SprintHeld { get; private set; }
        public static float Fly { get; private set; }

        public void SetMove(Vector2 value) => Move = Vector2.ClampMagnitude(value, 1f);
        public void StopMove() => Move = Vector2.zero;
        public void SetSprint(bool value) => SprintHeld = value;
        public void SetFly(float value) => Fly = Mathf.Clamp(value, -1f, 1f);
        public void StopFly() => Fly = 0f;
    }

    public sealed class NeoLifeVirtualJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        [SerializeField] private RectTransform background;
        [SerializeField] private RectTransform handle;
        [SerializeField] private NeoLifeMobileInput input;
        [SerializeField] private float handleRange = 65f;

        public void OnPointerDown(PointerEventData eventData) => OnDrag(eventData);

        public void OnDrag(PointerEventData eventData)
        {
            if (background == null || handle == null || input == null) return;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(background, eventData.position, eventData.pressEventCamera, out Vector2 localPoint);
            Vector2 radius = background.rect.size * 0.5f;
            Vector2 normalized = new Vector2(localPoint.x / radius.x, localPoint.y / radius.y);
            normalized = Vector2.ClampMagnitude(normalized, 1f);
            handle.anchoredPosition = normalized * handleRange;
            input.SetMove(normalized);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (handle != null) handle.anchoredPosition = Vector2.zero;
            if (input != null) input.StopMove();
        }
    }
}
