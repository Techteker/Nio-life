using UnityEngine;

namespace NeoLife.Player
{
    public sealed class NeoLifeCameraFollow : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private Vector3 offset = new Vector3(0f, 3.2f, -5.5f);
        [SerializeField] private float followSmooth = 10f;
        [SerializeField] private float lookHeight = 1.25f;
        [SerializeField] private float mouseSensitivity = 2f;
        [SerializeField] private float minPitch = -25f;
        [SerializeField] private float maxPitch = 65f;

        private float yaw;
        private float pitch = 12f;

        private void LateUpdate()
        {
            if (target == null) return;

            if (Input.GetMouseButton(1))
            {
                yaw += Input.GetAxis("Mouse X") * mouseSensitivity;
                pitch -= Input.GetAxis("Mouse Y") * mouseSensitivity;
                pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
            }

            Quaternion orbit = Quaternion.Euler(pitch, yaw + target.eulerAngles.y, 0f);
            Vector3 desiredPosition = target.position + orbit * offset;
            transform.position = Vector3.Lerp(transform.position, desiredPosition, followSmooth * Time.deltaTime);
            Vector3 lookPoint = target.position + Vector3.up * lookHeight;
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(lookPoint - transform.position), followSmooth * Time.deltaTime);
        }

        public void SetTarget(Transform value) => target = value;
        public void AddLookInput(Vector2 delta)
        {
            yaw += delta.x * mouseSensitivity;
            pitch = Mathf.Clamp(pitch - delta.y * mouseSensitivity, minPitch, maxPitch);
        }
    }
}
