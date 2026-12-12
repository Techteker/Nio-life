using UnityEngine;
using UnityEngine.EventSystems;

namespace NeoLife.Player
{
    // Put this on a transparent UI Image covering the right side of the screen.
    // Keep the joystick and action buttons above it in Canvas hierarchy.
    public sealed class NeoLifeTouchCameraLook : MonoBehaviour, IDragHandler
    {
        [SerializeField] private NeoLifeCameraFollow cameraFollow;
        [SerializeField] private float touchSensitivity = 0.12f;

        private void Awake()
        {
            if (cameraFollow == null && Camera.main != null)
                cameraFollow = Camera.main.GetComponent<NeoLifeCameraFollow>();
            if (cameraFollow == null)
                Debug.LogError("NeoLifeTouchCameraLook: assign the camera's NeoLifeCameraFollow.", this);
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (cameraFollow == null) return;
            cameraFollow.AddLookInput(eventData.delta * touchSensitivity);
        }
    }
}