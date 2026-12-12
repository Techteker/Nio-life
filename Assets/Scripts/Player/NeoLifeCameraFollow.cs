using UnityEngine;

namespace NeoLife.Player
{
    /// <summary>
    /// Third-person follow camera with smooth, form-specific framing.
    /// Assign the player root as Target and call SetForm when the player transforms.
    /// </summary>
    public sealed class NeoLifeCameraFollow : MonoBehaviour
    {
        [Header("Target")]
        [SerializeField] private Transform target;

        [Header("Human camera")]
        [SerializeField] private Vector3 offset = new Vector3(0f, 3.2f, -5.5f);
        [SerializeField] private float lookHeight = 1.25f;

        [Header("Snake camera")]
        [SerializeField] private Vector3 snakeOffset = new Vector3(0f, 1.35f, -3.2f);
        [SerializeField] private float snakeLookHeight = 0.35f;

        [Header("Dragon camera")]
        [SerializeField] private Vector3 dragonOffset = new Vector3(0f, 5f, -9f);
        [SerializeField] private float dragonLookHeight = 2.2f;

        [Header("Camera movement")]
        [SerializeField] private float followSmooth = 10f;
        [SerializeField] private float framingSmooth = 5f;
        [SerializeField] private float mouseSensitivity = 2f;
        [SerializeField] private float minPitch = -25f;
        [SerializeField] private float maxPitch = 65f;

        private float yaw;
        private float pitch = 12f;
        private Vector3 activeOffset;
        private float activeLookHeight;
        private Vector3 targetOffset;
        private float targetLookHeight;

        private void Awake()
        {
            activeOffset = offset;
            targetOffset = offset;
            activeLookHeight = lookHeight;
            targetLookHeight = lookHeight;
        }

        private void LateUpdate()
        {
            if (target == null) return;

            if (Input.GetMouseButton(1))
            {
                yaw += Input.GetAxis("Mouse X") * mouseSensitivity;
                pitch -= Input.GetAxis("Mouse Y") * mouseSensitivity;
                pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
            }

            float blend = 1f - Mathf.Exp(-framingSmooth * Time.deltaTime);
            activeOffset = Vector3.Lerp(activeOffset, targetOffset, blend);
            activeLookHeight = Mathf.Lerp(activeLookHeight, targetLookHeight, blend);

            Quaternion orbit = Quaternion.Euler(pitch, yaw + target.eulerAngles.y, 0f);
            Vector3 desiredPosition = target.position + orbit * activeOffset;
            transform.position = Vector3.Lerp(transform.position, desiredPosition, followSmooth * Time.deltaTime);

            Vector3 lookPoint = target.position + Vector3.up * activeLookHeight;
            Vector3 lookDirection = lookPoint - transform.position;
            if (lookDirection.sqrMagnitude > 0.0001f)
            {
                Quaternion desiredRotation = Quaternion.LookRotation(lookDirection);
                transform.rotation = Quaternion.Slerp(transform.rotation, desiredRotation, followSmooth * Time.deltaTime);
            }
        }

        public void SetTarget(Transform value) => target = value;

        public void SetForm(NeoLifeForm form)
        {
            switch (form)
            {
                case NeoLifeForm.Snake:
                    targetOffset = snakeOffset;
                    targetLookHeight = snakeLookHeight;
                    break;
                case NeoLifeForm.Dragon:
                    targetOffset = dragonOffset;
                    targetLookHeight = dragonLookHeight;
                    break;
                case NeoLifeForm.Human:
                default:
                    targetOffset = offset;
                    targetLookHeight = lookHeight;
                    break;
            }
        }

        public void AddLookInput(Vector2 delta)
        {
            yaw += delta.x * mouseSensitivity;
            pitch = Mathf.Clamp(pitch - delta.y * mouseSensitivity, minPitch, maxPitch);
        }
    }
}