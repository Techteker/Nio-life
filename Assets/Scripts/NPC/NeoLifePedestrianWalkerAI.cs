using UnityEngine;
using UnityEngine.AI;

namespace NeoLife.NPC
{
    [RequireComponent(typeof(NavMeshAgent))]
    public sealed class NeoLifePedestrianWalkerAI : MonoBehaviour
    {
        [SerializeField] private NeoLifePedestrianRoute route;
        [SerializeField] private float arrivalDistance = 0.7f;
        [SerializeField] private float waitAtPointSeconds = 0.6f;
        [SerializeField] private float walkingSpeed = 1.35f;
        [SerializeField] private float crossingWaitSeconds = 1f;
        private NavMeshAgent agent;
        private int pointIndex;
        private float waitUntil;

        private void Awake()
        {
            agent = GetComponent<NavMeshAgent>();
            agent.speed = walkingSpeed;
            agent.stoppingDistance = arrivalDistance;
        }

        public void Configure(NeoLifePedestrianRoute pedestrianRoute, int startIndex = 0)
        {
            route = pedestrianRoute;
            pointIndex = Mathf.Max(0, startIndex);
        }

        private void Update()
        {
            if (route == null || route.PointCount == 0 || agent == null || !agent.enabled || !agent.isOnNavMesh)
                return;

            if (Time.time < waitUntil) return;
            if (agent.pathPending) return;

            if (agent.hasPath && agent.remainingDistance <= Mathf.Max(arrivalDistance, agent.stoppingDistance))
            {
                waitUntil = Time.time + waitAtPointSeconds;
                pointIndex = route.Loops ? (pointIndex + 1) % route.PointCount
                    : Mathf.Min(pointIndex + 1, route.PointCount - 1);
            }

            Transform point = route.GetPoint(pointIndex);
            if (point == null) return;
            if (!agent.hasPath || (agent.destination - point.position).sqrMagnitude > 0.5f)
                agent.SetDestination(point.position);
        }
    }
}