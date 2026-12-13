using UnityEngine;
using UnityEngine.EventSystems;

namespace NeoLife.Vehicles
{
    public sealed class NeoLifeVehicleTouchControl : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IDragHandler
    {
        public enum ControlType { Accelerate, Reverse, Brake, Steering }
        [SerializeField] private ControlType controlType;
        [SerializeField] private NeoLifeVehicleGarageController garage;
        [SerializeField, Range(0.1f, 1f)] private float steeringSensitivity = 1f;

        public void OnPointerDown(PointerEventData eventData)
        {
            if (garage == null) return;
            if (controlType == ControlType.Accelerate) garage.SetThrottle(1f);
            else if (controlType == ControlType.Reverse) garage.SetThrottle(-0.5f);
            else if (controlType == ControlType.Brake) garage.SetBrake(true);
            else UpdateSteering(eventData);
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (controlType == ControlType.Steering) UpdateSteering(eventData);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (garage == null) return;
            if (controlType == ControlType.Accelerate || controlType == ControlType.Reverse) garage.SetThrottle(0f);
            else if (controlType == ControlType.Brake) garage.SetBrake(false);
            else garage.SetSteering(0f);
        }

        private void UpdateSteering(PointerEventData eventData)
        {
            var rect = transform as RectTransform;
            if (rect == null) return;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(rect, eventData.position, eventData.pressEventCamera, out var local);
            float normalized = Mathf.Clamp(local.x / Mathf.Max(1f, rect.rect.width * 0.5f), -1f, 1f);
            garage.SetSteering(normalized * steeringSensitivity);
        }

        private void OnDisable()
        {
            if (garage == null) return;
            if (controlType == ControlType.Accelerate || controlType == ControlType.Reverse) garage.SetThrottle(0f);
            else if (controlType == ControlType.Brake) garage.SetBrake(false);
            else garage.SetSteering(0f);
        }
    }
}