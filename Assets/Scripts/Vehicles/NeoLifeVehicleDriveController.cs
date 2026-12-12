using UnityEngine;

namespace NeoLife.Vehicles
{
    [RequireComponent(typeof(Rigidbody))]
    public sealed class NeoLifeVehicleDriveController : MonoBehaviour
    {
        [Header("Wheel Colliders")]
        [SerializeField] private WheelCollider[] frontSteeringWheels;
        [SerializeField] private WheelCollider[] drivenWheels;
        [SerializeField] private WheelCollider[] allWheels;

        [Header("Handling")]
        [SerializeField] private float motorTorque = 900f;
        [SerializeField] private float brakeTorque = 1800f;
        [SerializeField] private float maxSteerAngle = 28f;
        [SerializeField] private float maxSpeedKph = 90f;
        [SerializeField] private float downforce = 35f;

        private Rigidbody body;
        private float throttle;
        private float steering;
        private bool braking;
        public bool IsControlled { get; private set; }
        public float SpeedKph => body == null ? 0f : body.velocity.magnitude * 3.6f;

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            body.centerOfMass = new Vector3(0f, -0.35f, 0f);
        }

        private void FixedUpdate()
        {
            if (!IsControlled) { ApplyBrake(brakeTorque * 0.25f); return; }
            float speedFactor = Mathf.Clamp01(1f - SpeedKph / Mathf.Max(1f, maxSpeedKph));
            foreach (var wheel in frontSteeringWheels)
                if (wheel != null) wheel.steerAngle = steering * maxSteerAngle;
            foreach (var wheel in drivenWheels)
                if (wheel != null) wheel.motorTorque = throttle * motorTorque * speedFactor;
            ApplyBrake(braking ? brakeTorque : 0f);
            body.AddForce(-transform.up * downforce * body.velocity.magnitude, ForceMode.Force);
        }

        private void ApplyBrake(float value)
        {
            foreach (var wheel in allWheels)
                if (wheel != null) wheel.brakeTorque = value;
        }

        public void SetDriverPresent(bool value)
        {
            IsControlled = value;
            if (!value) { throttle = 0f; steering = 0f; braking = true; }
            else braking = false;
        }

        public void SetThrottle(float value) => throttle = IsControlled ? Mathf.Clamp(value, -1f, 1f) : 0f;
        public void SetSteering(float value) => steering = IsControlled ? Mathf.Clamp(value, -1f, 1f) : 0f;
        public void SetBrake(bool value) => braking = value;

        public void ResetControls()
        {
            throttle = 0f;
            steering = 0f;
            braking = true;
        }
    }
}