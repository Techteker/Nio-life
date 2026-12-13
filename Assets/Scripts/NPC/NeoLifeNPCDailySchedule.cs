using UnityEngine;
using UnityEngine.AI;
using NeoLife.World;

namespace NeoLife.NPC
{
    /// <summary>Local NPC day planner. Assign NavMesh destinations for each time block.</summary>
    [RequireComponent(typeof(NavMeshAgent))]
    public sealed class NeoLifeNPCDailySchedule : MonoBehaviour
    {
        public enum RoutineBlock { Sleep, Morning, Work, Lunch, Evening, Leisure }

        [Header("References")]
        [SerializeField] private NeoLifeWorldClock worldClock;
        [SerializeField] private NavMeshAgent agent;
        [Header("Destinations")]
        [SerializeField] private Transform home;
        [SerializeField] private Transform work;
        [SerializeField] private Transform cafe;
        [SerializeField] private Transform leisure;
        [Header("Schedule hours (0-24)")]
        [SerializeField, Range(0,24)] private float wakeHour = 7f;
        [SerializeField, Range(0,24)] private float workStart = 9f;
        [SerializeField, Range(0,24)] private float lunchStart = 13f;
        [SerializeField, Range(0,24)] private float workEnd = 17f;
        [SerializeField, Range(0,24)] private float leisureEnd = 22f;
        [SerializeField, Min(0.1f)] private float destinationRefreshDistance = 2f;

        public RoutineBlock CurrentBlock { get; private set; }
        private RoutineBlock lastBlock = (RoutineBlock)(-1);

        private void Awake()
        {
            if (agent == null) agent = GetComponent<NavMeshAgent>();
        }

        private void Update()
        {
            if (worldClock == null || agent == null || !agent.isOnNavMesh) return;
            float hour = worldClock.Hour;
            RoutineBlock block = ResolveBlock(hour);
            CurrentBlock = block;
            if (block == lastBlock && agent.hasPath) return;
            if (block == lastBlock && !agent.pathPending && agent.remainingDistance > destinationRefreshDistance) return;
            lastBlock = block;
            Transform target = ResolveDestination(block);
            if (target != null && NavMesh.SamplePosition(target.position, out NavMeshHit hit, 3f, NavMesh.AllAreas))
                agent.SetDestination(hit.position);
            else
                agent.ResetPath();
        }

        private RoutineBlock ResolveBlock(float hour)
        {
            if (hour < wakeHour || hour >= leisureEnd) return RoutineBlock.Sleep;
            if (hour < workStart) return RoutineBlock.Morning;
            if (hour < lunchStart) return RoutineBlock.Work;
            if (hour < lunchStart + 1f) return RoutineBlock.Lunch;
            if (hour < workEnd) return RoutineBlock.Work;
            if (hour < leisureEnd) return RoutineBlock.Leisure;
            return RoutineBlock.Sleep;
        }

        private Transform ResolveDestination(RoutineBlock block)
        {
            switch (block)
            {
                case RoutineBlock.Sleep: return home;
                case RoutineBlock.Morning: return cafe != null ? cafe : home;
                case RoutineBlock.Work: return work;
                case RoutineBlock.Lunch: return cafe != null ? cafe : work;
                case RoutineBlock.Leisure: return leisure != null ? leisure : home;
                default: return home;
            }
        }
    }
}