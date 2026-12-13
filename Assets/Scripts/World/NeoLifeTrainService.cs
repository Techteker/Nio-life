using UnityEngine;
using NeoLife.Player;

namespace NeoLife.World
{
    /// <summary>Single-train route prototype with station dwell, one passenger and destination disembark.</summary>
    public sealed class NeoLifeTrainService : MonoBehaviour
    {
        [SerializeField] private Transform trainRoot;
        [SerializeField] private Transform passengerSeat;
        [SerializeField] private NeoLifeTrainRoute route;
        [SerializeField] private NeoLifeTrainStation[] stations;
        [SerializeField, Min(0.5f)] private float trainSpeed = 12f;
        [SerializeField, Min(0f)] private float stationDwellSeconds = 10f;
        [SerializeField, Min(0.1f)] private float waypointArrivalDistance = 1.5f;
        [SerializeField] private bool startServiceOnPlay = true;

        private int waypointIndex;
        private int currentStationIndex = -1;
        private int destinationStationIndex = -1;
        private float dwellRemaining;
        private bool serviceRunning;
        private bool movingToWaypoint;
        private NeoLifeThirdPersonController passenger;
        private CharacterController passengerCollider;
        private Renderer[] passengerRenderers;
        private bool passengerControllerWasEnabled;

        public int CurrentStationIndex => currentStationIndex;
        public bool IsStoppedAtStation => serviceRunning && currentStationIndex >= 0 && dwellRemaining > 0f;
        public bool HasPassenger => passenger != null;
        public int StationCount => stations == null ? 0 : stations.Length;

        private void Start()
        {
            if (trainRoot == null || route == null || route.WaypointCount < 2 ||
                stations == null || stations.Length < 2) return;

            currentStationIndex = FindNearestStationIndex(trainRoot.position);
            if (currentStationIndex < 0) return;
            waypointIndex = stations[currentStationIndex].RouteWaypointIndex;
            Transform start = route.GetWaypoint(waypointIndex);
            if (start == null) return;

            trainRoot.SetPositionAndRotation(start.position, start.rotation);
            dwellRemaining = stationDwellSeconds;
            serviceRunning = startServiceOnPlay;
        }

        private void Update()
        {
            if (!serviceRunning || trainRoot == null || route == null || route.WaypointCount < 2)
                return;

            if (dwellRemaining > 0f)
            {
                dwellRemaining = Mathf.Max(0f, dwellRemaining - Time.deltaTime);
                return;
            }

            if (!movingToWaypoint)
            {
                waypointIndex++;
                if (waypointIndex >= route.WaypointCount)
                {
                    if (!route.Loops)
                    {
                        serviceRunning = false;
                        return;
                    }
                    waypointIndex = 0;
                }
                movingToWaypoint = true;
            }

            Transform target = route.GetWaypoint(waypointIndex);
            if (target == null) return;

            Vector3 delta = target.position - trainRoot.position;
            Vector3 flat = new Vector3(delta.x, 0f, delta.z);
            if (flat.magnitude <= waypointArrivalDistance)
            {
                trainRoot.SetPositionAndRotation(target.position, target.rotation);
                movingToWaypoint = false;
                int stationIndex = FindStationByWaypoint(waypointIndex);
                if (stationIndex >= 0)
                {
                    currentStationIndex = stationIndex;
                    HandleStationArrival();
                    dwellRemaining = stationDwellSeconds;
                }
                return;
            }

            if (flat.sqrMagnitude > 0.001f)
            {
                Quaternion facing = Quaternion.LookRotation(flat.normalized, Vector3.up);
                trainRoot.rotation = Quaternion.RotateTowards(trainRoot.rotation, facing, 70f * Time.deltaTime);
            }
            trainRoot.position = Vector3.MoveTowards(trainRoot.position, target.position, trainSpeed * Time.deltaTime);
        }

        public bool IsAtStation(NeoLifeTrainStation station)
        {
            int index = FindStationIndex(station);
            return index >= 0 && index == currentStationIndex && IsStoppedAtStation;
        }

        public bool TryBoard(NeoLifeThirdPersonController player, NeoLifeTrainStation origin,
            NeoLifeTrainStation destination)
        {
            if (player == null || passenger != null || !IsAtStation(origin)) return false;
            int destinationIndex = FindStationIndex(destination);
            if (destinationIndex < 0 || destinationIndex == currentStationIndex) return false;

            passenger = player;
            destinationStationIndex = destinationIndex;
            passengerCollider = player.GetComponent<CharacterController>();
            passengerRenderers = player.GetComponentsInChildren<Renderer>(true);
            passengerControllerWasEnabled = player.enabled;

            player.enabled = false;
            if (passengerCollider != null) passengerCollider.enabled = false;
            foreach (Renderer renderer in passengerRenderers)
                if (renderer != null) renderer.enabled = false;

            player.transform.SetParent(passengerSeat != null ? passengerSeat : trainRoot, false);
            player.transform.localPosition = Vector3.zero;
            player.transform.localRotation = Quaternion.identity;
            return true;
        }

        private void HandleStationArrival()
        {
            if (passenger != null && currentStationIndex == destinationStationIndex)
                DisembarkPassenger();
        }

        private void DisembarkPassenger()
        {
            if (passenger == null || currentStationIndex < 0 || currentStationIndex >= stations.Length) return;
            Transform platform = stations[currentStationIndex].BoardingPoint;
            passenger.transform.SetParent(null, true);
            passenger.transform.SetPositionAndRotation(platform.position + platform.forward * 2f, platform.rotation);

            if (passengerCollider != null) passengerCollider.enabled = true;
            if (passengerRenderers != null)
                foreach (Renderer renderer in passengerRenderers)
                    if (renderer != null) renderer.enabled = true;
            passenger.enabled = passengerControllerWasEnabled;

            passenger = null;
            passengerCollider = null;
            passengerRenderers = null;
            destinationStationIndex = -1;
        }

        public NeoLifeTrainStation GetStation(int index)
        {
            if (stations == null || index < 0 || index >= stations.Length) return null;
            return stations[index];
        }

        public int FindStationIndex(NeoLifeTrainStation station)
        {
            if (station == null || stations == null) return -1;
            for (int i = 0; i < stations.Length; i++)
                if (stations[i] == station) return i;
            return -1;
        }

        private int FindStationByWaypoint(int routeIndex)
        {
            if (stations == null) return -1;
            for (int i = 0; i < stations.Length; i++)
                if (stations[i] != null && stations[i].RouteWaypointIndex == routeIndex) return i;
            return -1;
        }

        private int FindNearestStationIndex(Vector3 position)
        {
            int best = -1;
            float bestDistance = float.MaxValue;
            for (int i = 0; i < stations.Length; i++)
            {
                if (stations[i] == null) continue;
                float distance = (stations[i].BoardingPoint.position - position).sqrMagnitude;
                if (distance < bestDistance) { bestDistance = distance; best = i; }
            }
            return best;
        }

        private void OnDisable()
        {
            if (passenger != null) DisembarkPassenger();
        }
    }
}