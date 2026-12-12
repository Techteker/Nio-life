using UnityEngine;
using UnityEngine.AI;
using NeoLife.World;

namespace NeoLife.NPC
{
    [RequireComponent(typeof(NavMeshAgent))]
    public sealed class NeoLifeNPCBrain : MonoBehaviour
    {
        [Header("Navigation")]
        [SerializeField] private NavMeshAgent agent;
        [SerializeField] private Transform[] patrolPoints;
        [SerializeField, Min(0.1f)] private float pointWaitSeconds = 2f;
        [SerializeField, Min(0.1f)] private float arrivalDistance = 0.8f;

        [Header("Daily schedule (optional)")]
        [SerializeField] private NeoLifeWorldClock worldClock;
        [SerializeField] private Transform workPoint;
        [SerializeField] private Transform homePoint;
        [SerializeField, Range(0, 23)] private int workStartHour = 8;
        [SerializeField, Range(0, 23)] private int workEndHour = 18;

        private int patrolIndex;
        private float waitUntil;
        private Vector3 lastDestination;
        private bool hasDestination;

        private void Awake()
        {
            if (agent == null) agent = GetComponent<NavMeshAgent>();
            if (worldClock == null) worldClock = FindObjectOfType<NeoLifeWorldClock>();
        }

        private void Update()
        {
            if (agent == null || !agent.enabled || !agent.isOnNavMesh) return;

            Transform scheduled = GetScheduledPoint();
            if (scheduled != null)
            {
                SetDestinationIfChanged(scheduled.position);
                return;
            }

            if (patrolPoints == null || patrolPoints.Length == 0) return;
            if (!agent.pathPending && agent.remainingDistance <= Mathf.Max(arrivalDistance, agent.stoppingDistance))
            {
                if (waitUntil <= 0f) waitUntil = Time.time + pointWaitSeconds;
                if (Time.time >= waitUntil)
                {
                    patrolIndex = (patrolIndex + 1) % patrolPoints.Length;
                    waitUntil = 0f;
                    hasDestination = false;
                }
            }

            Transform point = patrolPoints[patrolIndex];
            if (point != null) SetDestinationIfChanged(point.position);
        }

        private Transform GetScheduledPoint()
        {
            if (worldClock == null || (workPoint == null && homePoint == null)) return null;
            int hour = worldClock.WholeHour;
            bool working = workStartHour <= workEndHour
                ? hour >= workStartHour && hour < workEndHour
                : hour >= workStartHour || hour < workEndHour;
            return working ? (workPoint != null ? workPoint : homePoint)
                           : (homePoint != null ? homePoint : workPoint);
        }

        private void SetDestinationIfChanged(Vector3 destination)
        {
            if (hasDestination && (lastDestination - destination).sqrMagnitude < 0.04f) return;
            if (NavMesh.SamplePosition(destination, out NavMeshHit hit, 2f, NavMesh.AllAreas))
            {
                agent.SetDestination(hit.position);
                lastDestination = hit.position;
                hasDestination = true;
            }
        }
    }
}