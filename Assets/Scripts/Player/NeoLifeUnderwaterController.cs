using System;
using UnityEngine;
using UnityEngine.Events;

namespace NeoLife.Player
{
    [Serializable] public sealed class OxygenChangedEvent : UnityEvent<float> { }

    [RequireComponent(typeof(CharacterController))]
    public sealed class NeoLifeUnderwaterController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private CharacterController characterController;
        [SerializeField] private NeoLifeThirdPersonController landController;
        [SerializeField] private Transform cameraTransform;

        [Header("Swimming")]
        [SerializeField, Min(0.1f)] private float swimSpeed = 3.2f;
        [SerializeField, Min(0.1f)] private float verticalSwimSpeed = 2.2f;
        [SerializeField, Min(0f)] private float waterDrag = 5f;
        [SerializeField, Min(1f)] private float maxOxygen = 60f;
        [SerializeField, Min(0f)] private float oxygenDrainPerSecond = 1f;
        [SerializeField, Min(0f)] private float oxygenRecoveryPerSecond = 8f;
        [SerializeField, Min(0f)] private float surfaceY = 0f;

        [Header("Events")]
        [SerializeField] private OxygenChangedEvent onOxygenChanged = new OxygenChangedEvent();
        [SerializeField] private UnityEvent<string> onStatusChanged = new UnityEvent<string>();

        private float oxygen;
        private float verticalInput;
        private Vector3 velocity;
        private bool underwater;
        private bool landControllerWasEnabled;
        private float originalSlopeLimit;
        private bool oxygenWarningShown;

        public bool IsUnderwater => underwater;
        public float Oxygen01 => maxOxygen <= 0f ? 0f : oxygen / maxOxygen;

        private void Awake()
        {
            if (characterController == null) characterController = GetComponent<CharacterController>();
            if (landController == null) landController = GetComponent<NeoLifeThirdPersonController>();
            if (cameraTransform == null && Camera.main != null) cameraTransform = Camera.main.transform;
            oxygen = maxOxygen;
            originalSlopeLimit = characterController != null ? characterController.slopeLimit : 45f;
            onOxygenChanged?.Invoke(Oxygen01);
        }

        private void Update()
        {
            if (!underwater)
            {
                oxygen = Mathf.MoveTowards(oxygen, maxOxygen, oxygenRecoveryPerSecond * Time.deltaTime);
                onOxygenChanged?.Invoke(Oxygen01);
                return;
            }

            oxygen = Mathf.Max(0f, oxygen - oxygenDrainPerSecond * Time.deltaTime);
            onOxygenChanged?.Invoke(Oxygen01);

            Vector3 forward = cameraTransform != null ? cameraTransform.forward : transform.forward;
            Vector3 right = cameraTransform != null ? cameraTransform.right : transform.right;
            Vector3 desired = forward * NeoLifeMobileInput.Move.y + right * NeoLifeMobileInput.Move.x;
            if (desired.sqrMagnitude > 1f) desired.Normalize();

            float vertical = oxygen > 0f ? verticalInput : 1f;
            if (transform.position.y >= surfaceY && vertical > 0f) vertical = 0f;
            Vector3 targetVelocity = desired * swimSpeed + Vector3.up * (vertical * verticalSwimSpeed);
            velocity = Vector3.Lerp(velocity, targetVelocity, 1f - Mathf.Exp(-waterDrag * Time.deltaTime));
            characterController.Move(velocity * Time.deltaTime);

            if (oxygen <= 0f && !oxygenWarningShown)
            {
                oxygenWarningShown = true;
                onStatusChanged?.Invoke("Oxygen empty! Swim to the surface!");
            }
        }

        public void EnterWater(float waterSurfaceY)
        {
            if (underwater) return;
            underwater = true;
            surfaceY = waterSurfaceY;
            verticalInput = 0f;
            velocity = Vector3.zero;
            if (landController != null)
            {
                landControllerWasEnabled = landController.enabled;
                landController.enabled = false;
            }
            if (characterController != null) characterController.slopeLimit = 90f;
            onStatusChanged?.Invoke("Underwater. Watch your oxygen!");
        }

        public void ExitWater()
        {
            if (!underwater) return;
            underwater = false;
            verticalInput = 0f;
            velocity = Vector3.zero;
            if (landController != null) landController.enabled = landControllerWasEnabled;
            if (characterController != null) characterController.slopeLimit = originalSlopeLimit;
            oxygenWarningShown = false;
            onStatusChanged?.Invoke("You reached the surface.");
        }

        public void SetVerticalSwim(float value) => verticalInput = Mathf.Clamp(value, -1f, 1f);
        public void SwimUp() => SetVerticalSwim(1f);
        public void SwimDown() => SetVerticalSwim(-1f);
        public void StopVerticalSwim() => SetVerticalSwim(0f);

        private void OnDisable()
        {
            if (underwater) ExitWater();
        }
    }
}
