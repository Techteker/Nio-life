using UnityEngine;

namespace NeoLife.Vehicles
{
    [RequireComponent(typeof(Rigidbody))]
    public sealed class NeoLifeTrafficVehicleAI : MonoBehaviour
    {
        [Header("Route")]
        [SerializeField] private NeoLifeTrafficRoute route;
        [SerializeField] private NeoLifeTrafficRoute leftLaneRoute;
        [SerializeField] private NeoLifeTrafficRoute rightLaneRoute;
        [SerializeField] private float laneChangeCooldown = 5f;
        [SerializeField] private float laneCheckDistance = 4f;
        [SerializeField] private float laneCheckRadius = 0.65f;

        [Header("Driving")]
        [SerializeField] private float cruiseSpeed = 8f;
        [SerializeField] private float acceleration = 5f;
        [SerializeField] private float turnSpeed = 90f;
        [SerializeField] private float waypointReachDistance = 2.2f;

        [Header("Detection")]
        [SerializeField] private float obstacleCheckDistance = 7f;
        [SerializeField] private float obstacleCheckRadius = 0.75f;
        [SerializeField] private LayerMask obstacleMask = ~0;
        [SerializeField] private float pedestrianCheckDistance = 9f;
        [SerializeField] private float pedestrianCheckRadius = 1.6f;
        [SerializeField] private LayerMask pedestrianMask = ~0;
        [SerializeField] private LayerMask laneChangeMask = ~0;

        private readonly RaycastHit[] obstacleHits = new RaycastHit[16];
        private Rigidbody body;
        private int waypointIndex;
        private float currentSpeed;
        private float nextLaneChangeTime;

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
            if (route == null || route.WaypointCount == 0)
            {
                currentSpeed = 0f;
                ApplyVelocity();
                return;
            }

            Transform waypoint = route.GetWaypoint(waypointIndex);
            if (waypoint == null)
            {
                currentSpeed = 0f;
                ApplyVelocity();
                return;
            }

            Vector3 toWaypoint = waypoint.position - transform.position;
            toWaypoint.y = 0f;
            if (toWaypoint.magnitude <= waypointReachDistance)
            {
                if (!route.Loops && waypointIndex >= route.WaypointCount - 1)
                {
                    currentSpeed = 0f;
                    ApplyVelocity();
                    return;
                }

                waypointIndex = route.Loops ? (waypointIndex + 1) % route.WaypointCount
                    : Mathf.Min(waypointIndex + 1, route.WaypointCount - 1);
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

            bool blockedByVehicle = IsBlockedByVehicle();
            if (blockedByVehicle && Time.time >= nextLaneChangeTime)
                TryChangeLane();

            bool blocked = IsBlocked() || IsPedestrianCrossingOccupied();
            currentSpeed = Mathf.MoveTowards(currentSpeed, blocked ? 0f : cruiseSpeed,
                acceleration * Time.fixedDeltaTime);
            ApplyVelocity();
        }

        private bool IsBlocked()
        {
            Vector3 origin = transform.position + transform.forward * 1.2f + Vector3.up * 0.8f;
            int count = Physics.SphereCastNonAlloc(origin, obstacleCheckRadius, transform.forward,
                obstacleHits, obstacleCheckDistance, obstacleMask, QueryTriggerInteraction.Ignore);

            for (int i = 0; i < count; i++)
            {
                Collider hitCollider = obstacleHits[i].collider;
                if (hitCollider == null || IsOwnCollider(hitCollider)) continue;

                NeoLifeTrafficSignalStopLine stopLine =
                    hitCollider.GetComponentInParent<NeoLifeTrafficSignalStopLine>();
                if (stopLine != null)
                {
                    if (stopLine.MustStop) return true;
                    continue;
                }

                return true;
            }
            return false;
        }

        private bool IsBlockedByVehicle()
        {
            Vector3 origin = transform.position + transform.forward * 1.2f + Vector3.up * 0.8f;
            int count = Physics.SphereCastNonAlloc(origin, obstacleCheckRadius, transform.forward,
                obstacleHits, obstacleCheckDistance, obstacleMask, QueryTriggerInteraction.Ignore);

            for (int i = 0; i < count; i++)
            {
                Collider hitCollider = obstacleHits[i].collider;
                if (hitCollider == null || IsOwnCollider(hitCollider)) continue;
                NeoLifeTrafficVehicleAI other = hitCollider.GetComponentInParent<NeoLifeTrafficVehicleAI>();
                if (other != null && other != this) return true;
            }
            return false;
        }

        private bool IsOwnCollider(Collider item)
        {
            return item.transform == transform || item.transform.IsChildOf(transform);
        }

        private bool IsPedestrianCrossingOccupied()
        {
            Vector3 center = transform.position + transform.forward *
                (1.5f + pedestrianCheckDistance * 0.5f) + Vector3.up * 0.6f;
            Collider[] nearby = Physics.OverlapSphere(center,
                pedestrianCheckRadius + pedestrianCheckDistance * 0.5f,
                pedestrianMask, QueryTriggerInteraction.Collide);

            foreach (Collider item in nearby)
            {
                if (item == null || IsOwnCollider(item)) continue;
                NeoLifePedestrianCrossingZone crossing =
                    item.GetComponentInParent<NeoLifePedestrianCrossingZone>();
                if (crossing != null && crossing.IsOccupied) return true;
            }
            return false;
        }

        private void TryChangeLane()
        {
            NeoLifeTrafficRoute[] candidates = { leftLaneRoute, rightLaneRoute };
            foreach (NeoLifeTrafficRoute candidate in candidates)
            {
                if (candidate == null || candidate == route || candidate.WaypointCount == 0) continue;
                Vector3 side = candidate == leftLaneRoute ? -transform.right : transform.right;
                Vector3 origin = transform.position + Vector3.up * 0.65f;
                if (Physics.SphereCast(origin, laneCheckRadius, side, out _,
                    laneCheckDistance, laneChangeMask, QueryTriggerInteraction.Ignore))
                    continue;

                int nearest = candidate.GetClosestWaypointIndex(transform.position);
                Transform target = candidate.GetWaypoint(nearest);
                if (target == null) continue;
                Vector3 direction = target.position - transform.position;
                direction.y = 0f;
                if (direction.sqrMagnitude < 0.25f) continue;

                route = candidate;
                waypointIndex = nearest;
                nextLaneChangeTime = Time.time + laneChangeCooldown;
                return;
            }
            nextLaneChangeTime = Time.time + 1f;
        }

        private void ApplyVelocity()
        {
            Vector3 horizontal = transform.forward * currentSpeed;
            body.velocity = new Vector3(horizontal.x, body.velocity.y, horizontal.z);
        }
    }
}