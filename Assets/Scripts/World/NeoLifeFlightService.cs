using UnityEngine;
using NeoLife.Player;

namespace NeoLife.World
{
    /// <summary>
    /// Single-aircraft flight prototype. Aircraft follows authored 3D waypoints,
    /// waits at airport stops and carries one player to a selected destination.
    /// Movement is transform-based, not a full aerodynamics simulation.
    /// </summary>
    public sealed class NeoLifeFlightService : MonoBehaviour
    {
        [SerializeField] private Transform aircraftRoot;
        [SerializeField] private Transform passengerSeat;
        [SerializeField] private NeoLifeFlightRoute route;
        [SerializeField] private NeoLifeAirportTerminal[] airports;
        [SerializeField, Min(1f)] private float cruiseSpeed = 55f;
        [SerializeField, Min(0f)] private float airportDwellSeconds = 12f;
        [SerializeField, Min(0.1f)] private float waypointArrivalDistance = 4f;
        [SerializeField] private bool startServiceOnPlay = true;

        private int waypointIndex;
        private int currentAirportIndex = -1;
        private int destinationAirportIndex = -1;
        private float dwellRemaining;
        private bool serviceRunning;
        private bool movingToWaypoint;
        private NeoLifeThirdPersonController passenger;
        private CharacterController passengerCollider;
        private Renderer[] passengerRenderers;
        private bool passengerControllerWasEnabled;

        public int CurrentAirportIndex => currentAirportIndex;
        public int AirportCount => airports == null ? 0 : airports.Length;
        public bool IsStoppedAtAirport => serviceRunning && currentAirportIndex >= 0 && dwellRemaining > 0f;
        public bool HasPassenger => passenger != null;

        private void Start()
        {
            if (aircraftRoot == null || route == null || route.WaypointCount < 2 ||
                airports == null || airports.Length < 2) return;

            currentAirportIndex = FindNearestAirportIndex(aircraftRoot.position);
            if (currentAirportIndex < 0) return;
            waypointIndex = airports[currentAirportIndex].RouteWaypointIndex;
            Transform start = route.GetWaypoint(waypointIndex);
            if (start == null) return;

            aircraftRoot.SetPositionAndRotation(start.position, start.rotation);
            dwellRemaining = airportDwellSeconds;
            serviceRunning = startServiceOnPlay;
        }

        private void Update()
        {
            if (!serviceRunning || aircraftRoot == null || route == null) return;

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
                    if (!route.Loops) { serviceRunning = false; return; }
                    waypointIndex = 0;
                }
                movingToWaypoint = true;
            }

            Transform target = route.GetWaypoint(waypointIndex);
            if (target == null) return;

            Vector3 delta = target.position - aircraftRoot.position;
            if (delta.magnitude <= waypointArrivalDistance)
            {
                aircraftRoot.SetPositionAndRotation(target.position, target.rotation);
                movingToWaypoint = false;
                int airportIndex = FindAirportByWaypoint(waypointIndex);
                if (airportIndex >= 0)
                {
                    currentAirportIndex = airportIndex;
                    if (passenger != null && currentAirportIndex == destinationAirportIndex)
                        DisembarkPassenger();
                    dwellRemaining = airportDwellSeconds;
                }
                return;
            }

            if (delta.sqrMagnitude > 0.001f)
            {
                Quaternion facing = Quaternion.LookRotation(delta.normalized, Vector3.up);
                aircraftRoot.rotation = Quaternion.RotateTowards(aircraftRoot.rotation, facing, 35f * Time.deltaTime);
            }
            aircraftRoot.position = Vector3.MoveTowards(
                aircraftRoot.position, target.position, cruiseSpeed * Time.deltaTime);
        }

        public bool IsAtAirport(NeoLifeAirportTerminal airport)
        {
            int index = FindAirportIndex(airport);
            return index >= 0 && index == currentAirportIndex && IsStoppedAtAirport;
        }

        public bool TryBoard(NeoLifeThirdPersonController player, NeoLifeAirportTerminal origin,
            NeoLifeAirportTerminal destination)
        {
            if (player == null || passenger != null || !IsAtAirport(origin)) return false;
            int destinationIndex = FindAirportIndex(destination);
            if (destinationIndex < 0 || destinationIndex == currentAirportIndex) return false;

            passenger = player;
            destinationAirportIndex = destinationIndex;
            passengerCollider = player.GetComponent<CharacterController>();
            passengerRenderers = player.GetComponentsInChildren<Renderer>(true);
            passengerControllerWasEnabled = player.enabled;

            player.enabled = false;
            if (passengerCollider != null) passengerCollider.enabled = false;
            foreach (Renderer renderer in passengerRenderers)
                if (renderer != null) renderer.enabled = false;

            player.transform.SetParent(passengerSeat != null ? passengerSeat : aircraftRoot, false);
            player.transform.localPosition = Vector3.zero;
            player.transform.localRotation = Quaternion.identity;
            return true;
        }

        public NeoLifeAirportTerminal GetAirport(int index)
        {
            if (airports == null || index < 0 || index >= airports.Length) return null;
            return airports[index];
        }

        public int FindAirportIndex(NeoLifeAirportTerminal airport)
        {
            if (airport == null || airports == null) return -1;
            for (int i = 0; i < airports.Length; i++)
                if (airports[i] == airport) return i;
            return -1;
        }

        private int FindAirportByWaypoint(int routeIndex)
        {
            if (airports == null) return -1;
            for (int i = 0; i < airports.Length; i++)
                if (airports[i] != null && airports[i].RouteWaypointIndex == routeIndex) return i;
            return -1;
        }

        private int FindNearestAirportIndex(Vector3 position)
        {
            int best = -1;
            float bestDistance = float.MaxValue;
            for (int i = 0; i < airports.Length; i++)
            {
                if (airports[i] == null) continue;
                float distance = (airports[i].BoardingPoint.position - position).sqrMagnitude;
                if (distance < bestDistance) { bestDistance = distance; best = i; }
            }
            return best;
        }

        private void DisembarkPassenger()
        {
            if (passenger == null || currentAirportIndex < 0 || currentAirportIndex >= airports.Length) return;
            Transform platform = airports[currentAirportIndex].BoardingPoint;
            passenger.transform.SetParent(null, true);
            passenger.transform.SetPositionAndRotation(
                platform.position + platform.forward * 3f, platform.rotation);

            if (passengerCollider != null) passengerCollider.enabled = true;
            if (passengerRenderers != null)
                foreach (Renderer renderer in passengerRenderers)
                    if (renderer != null) renderer.enabled = true;
            passenger.enabled = passengerControllerWasEnabled;

            passenger = null;
            passengerCollider = null;
            passengerRenderers = null;
            destinationAirportIndex = -1;
        }

        private void OnDisable()
        {
            if (passenger != null) DisembarkPassenger();
        }
    }
}