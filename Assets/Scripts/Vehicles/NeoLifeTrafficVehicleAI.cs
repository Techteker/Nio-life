using UnityEngine;

namespace NeoLife.Vehicles
{
    [RequireComponent(typeof(Rigidbody))]
    public sealed class NeoLifeTrafficVehicleAI : MonoBehaviour
    {
        [SerializeField] private NeoLifeTrafficRoute route;
        [SerializeField] private float cruiseSpeed = 8f;
        [SerializeField] private float acceleration = 5f;
        [SerializeField] private float turnSpeed = 90f;
        [SerializeField] private float waypointReachDistance = 2.2f;
        [SerializeField] private float obstacleCheckDistance = 7f;
        [SerializeField] private float obstacleCheckRadius = 0.75f;
        [SerializeField] private LayerMask obstacleMask = ~0;\n        [SerializeField] private float pedestrianCheckDistance = 9f;\n        [SerializeField] private float pedestrianCheckRadius = 1.6f;\n        [SerializeField] private LayerMask pedestrianMask = ~0;

        private Rigidbody body;
        private int waypointIndex;
        private float currentSpeed;

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            body.interpolation = RigidbodyInterpolation.Interpolate;
            body.constraints |= RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
        }

        public void Configure(NeoLifeTrafficRoute trafficRoute, int startIndex = 0)
        {
            route = trafficRoute;
            waypointIndex = Mathf.Max(0, startIndex);
        }

        private void FixedUpdate()
        {
            if (route == null || route.WaypointCount == 0) { currentSpeed = 0f; ApplyVelocity(); return; }

            Transform waypoint = route.GetWaypoint(waypointIndex);
            if (waypoint == null) { currentSpeed = 0f; ApplyVelocity(); return; }

            Vector3 toWaypoint = waypoint.position - transform.position;
            toWaypoint.y = 0f;
            if (toWaypoint.magnitude <= waypointReachDistance)
            {
                if (!route.Loops && waypointIndex >= route.WaypointCount - 1)
                { currentSpeed = 0f; ApplyVelocity(); return; }
                waypointIndex = (waypointIndex + 1) % route.WaypointCount;
                waypoint = route.GetWaypoint(waypointIndex);
                if (waypoint == null) return;
                toWaypoint = waypoint.position - transform.position;
                toWaypoint.y = 0f;
            }

            if (toWaypoint.sqrMagnitude > 0.01f)
            {
                Quaternion desiredRotation = Quaternion.LookRotation(toWaypoint.normalized, Vector3.up);
                body.MoveRotation(Quaternion.RotateTowards(body.rotation, desiredRotation, turnSpeed * Time.fixedDeltaTime));
            }

            bool blocked = IsBlocked() || IsPedestrianCrossingOccupied();
            float desiredSpeed = blocked ? 0f : cruiseSpeed;
            currentSpeed = Mathf.MoveTowards(currentSpeed, desiredSpeed, acceleration * Time.fixedDeltaTime);
            ApplyVelocity();
        }

        private bool IsBlocked()
        {
            Vector3 origin = transform.position + transform.forward * 1.2f + Vector3.up * 0.8f;
            RaycastHit[] hits = Physics.SphereCastAll(origin, obstacleCheckRadius, transform.forward,
                obstacleCheckDistance, obstacleMask, QueryTriggerInteraction.Ignore);
            foreach (var hit in hits)
            {
                if (hit.collider == null || hit.collider.transform == transform ||
                    hit.collider.transform.IsChildOf(transform)) continue;
                if (hit.distance > 0.1f) return true;
            }
            return false;
        }

        private bool IsPedestrianCrossingOccupied()\n        {\n            Vector3 origin = transform.position + transform.forward * 1.5f + Vector3.up * 0.6f;\n            Collider[] nearby = Physics.OverlapSphere(origin + transform.forward * (pedestrianCheckDistance * 0.5f),\n                pedestrianCheckRadius + pedestrianCheckDistance * 0.5f, pedestrianMask, QueryTriggerInteraction.Collide);\n            foreach (Collider item in nearby)\n            {\n                if (item == null || item.transform == transform || item.transform.IsChildOf(transform)) continue;\n                NeoLifePedestrianCrossingZone crossing = item.GetComponentInParent<NeoLifePedestrianCrossingZone>();\n                if (crossing != null && crossing.IsOccupied) return true;\n            }\n            return false;\n        }\n\n        private void ApplyVelocity()
        {
            Vector3 horizontal = transform.forward * currentSpeed;
            body.velocity = new Vector3(horizontal.x, body.velocity.y, horizontal.z);
        }
    }
}