using UnityEngine;

namespace NeoLife.Vehicles
{
    /// <summary>Arcade watercraft controller with configurable buoyancy points.</summary>
    [RequireComponent(typeof(Rigidbody))]
    public sealed class NeoLifeWatercraftController : MonoBehaviour
    {
        [Header("Water & Buoyancy")]
        [SerializeField] private float waterSurfaceY;
        [SerializeField] private Transform[] buoyancyPoints;
        [SerializeField, Min(0f)] private float buoyancyForce = 18f;
        [SerializeField, Min(0f)] private float waterDrag = 1.8f;
        [SerializeField, Min(0f)] private float waterAngularDrag = 2.5f;

        [Header("Driving")]
        [SerializeField, Min(0f)] private float engineForce = 2200f;
        [SerializeField, Min(0f)] private float reverseForce = 900f;
        [SerializeField, Min(0f)] private float steeringTorque = 650f;
        [SerializeField, Min(1f)] private float maxSpeed = 22f;
        [SerializeField, Min(0f)] private float idleDrag = 0.8f;

        private Rigidbody body;
        private float throttle;
        private float steering;
        private bool driverPresent;

        public bool HasDriver => driverPresent;
        public float SpeedKph => body == null ? 0f : body.velocity.magnitude * 3.6f;

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            body.useGravity = true;
            body.drag = idleDrag;
            body.angularDrag = waterAngularDrag;
            body.centerOfMass = new Vector3(0f, -0.35f, 0f);
        }

        private void FixedUpdate()
        {
            ApplyBuoyancy();
            body.AddForce(-body.velocity * waterDrag, ForceMode.Force);

            if (!driverPresent)
            {
                throttle = 0f;
                steering = 0f;
                return;
            }

            float speed = body.velocity.magnitude;
            if (speed < maxSpeed || throttle < 0f)
            {
                float force = throttle >= 0f ? engineForce : reverseForce;
                body.AddForce(transform.forward * throttle * force, ForceMode.Force);
            }

            float forwardSpeed = Vector3.Dot(body.velocity, transform.forward);
            float steeringFactor = Mathf.Clamp(forwardSpeed / 4f, -1.25f, 1.25f);
            body.AddTorque(Vector3.up * steering * steeringTorque * steeringFactor, ForceMode.Force);
        }

        private void ApplyBuoyancy()
        {
            if (buoyancyPoints == null || buoyancyPoints.Length == 0) return;
            foreach (Transform point in buoyancyPoints)
            {
                if (point == null || point.position.y >= waterSurfaceY) continue;
                float submersion = Mathf.Clamp01((waterSurfaceY - point.position.y) / 1.5f);
                body.AddForceAtPosition(Vector3.up * buoyancyForce * submersion, point.position, ForceMode.Force);
            }
        }

        public void SetDriverPresent(bool value)
        {
            driverPresent = value;
            if (!value) { throttle = 0f; steering = 0f; }
        }

        public void SetThrottle(float value) => throttle = driverPresent ? Mathf.Clamp(value, -1f, 1f) : 0f;
        public void SetSteering(float value) => steering = driverPresent ? Mathf.Clamp(value, -1f, 1f) : 0f;

        public void SetWaterSurface(float worldY) => waterSurfaceY = worldY;

        public void ResetControls()
        {
            throttle = 0f;
            steering = 0f;
        }
    }
}