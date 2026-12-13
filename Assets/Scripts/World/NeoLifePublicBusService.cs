using UnityEngine;
using NeoLife.Player;

namespace NeoLife.World
{
    /// <summary>
    /// Single-shuttle public bus prototype. The bus follows assigned stop positions
    /// and permits one passenger to board at the currently served stop.
    /// </summary>
    public sealed class NeoLifePublicBusService : MonoBehaviour
    {
        [SerializeField] private Transform busTransform;
        [SerializeField] private Transform passengerSeat;
        [SerializeField] private NeoLifeBusStop[] routeStops;
        [SerializeField, Min(0.5f)] private float busSpeed = 7f;
        [SerializeField, Min(0f)] private float dwellSeconds = 7f;
        [SerializeField, Min(0.1f)] private float arrivalDistance = 1.2f;
        [SerializeField] private bool startServiceOnPlay = true;

        private int currentStopIndex;
        private int destinationStopIndex = -1;
        private float dwellRemaining;
        private NeoLifeThirdPersonController passenger;
        private CharacterController passengerCollider;
        private Renderer[] passengerRenderers;
        private bool passengerControllerWasEnabled;
        private bool serviceRunning;

        public int CurrentStopIndex => currentStopIndex;
        public bool IsStopped => serviceRunning && dwellRemaining > 0f;
        public bool HasPassenger => passenger != null;
        public int StopCount => routeStops == null ? 0 : routeStops.Length;

        private void Start()
        {
            if (routeStops == null || routeStops.Length < 2 || busTransform == null) return;
            currentStopIndex = FindNearestStopIndex(busTransform.position);
            Transform stop = routeStops[currentStopIndex].BoardingPoint;
            busTransform.SetPositionAndRotation(stop.position, stop.rotation);
            dwellRemaining = dwellSeconds;
            serviceRunning = startServiceOnPlay;
        }

        private void Update()
        {
            if (!serviceRunning || busTransform == null || routeStops == null || routeStops.Length < 2)
                return;

            if (dwellRemaining > 0f)
            {
                dwellRemaining -= Time.deltaTime;
                return;
            }

            Transform target = routeStops[(currentStopIndex + 1) % routeStops.Length].BoardingPoint;
            Vector3 delta = target.position - busTransform.position;
            Vector3 flat = new Vector3(delta.x, 0f, delta.z);

            if (flat.magnitude <= arrivalDistance)
            {
                currentStopIndex = (currentStopIndex + 1) % routeStops.Length;
                busTransform.SetPositionAndRotation(target.position, target.rotation);
                HandleStopArrival();
                dwellRemaining = dwellSeconds;
                return;
            }

            if (flat.sqrMagnitude > 0.001f)
            {
                Quaternion facing = Quaternion.LookRotation(flat.normalized, Vector3.up);
                busTransform.rotation = Quaternion.RotateTowards(busTransform.rotation, facing, 100f * Time.deltaTime);
            }
            busTransform.position = Vector3.MoveTowards(busTransform.position, target.position, busSpeed * Time.deltaTime);
        }

        public bool IsAtStop(NeoLifeBusStop stop)
        {
            int index = FindStopIndex(stop);
            return index >= 0 && index == currentStopIndex && IsStopped;
        }

        public bool TryBoard(NeoLifeThirdPersonController player, NeoLifeBusStop origin, NeoLifeBusStop destination)
        {
            if (player == null || passenger != null || !IsAtStop(origin)) return false;
            int destinationIndex = FindStopIndex(destination);
            if (destinationIndex < 0 || destinationIndex == currentStopIndex) return false;

            passenger = player;
            destinationStopIndex = destinationIndex;
            passengerCollider = player.GetComponent<CharacterController>();
            passengerRenderers = player.GetComponentsInChildren<Renderer>(true);
            passengerControllerWasEnabled = player.enabled;
            player.enabled = false;
            if (passengerCollider != null) passengerCollider.enabled = false;
            foreach (Renderer renderer in passengerRenderers)
                if (renderer != null) renderer.enabled = false;

            player.transform.SetParent(passengerSeat != null ? passengerSeat : busTransform, false);
            player.transform.localPosition = Vector3.zero;
            player.transform.localRotation = Quaternion.identity;
            return true;
        }

        private void HandleStopArrival()
        {
            if (passenger != null && currentStopIndex == destinationStopIndex)
                DisembarkPassenger();
        }

        private void DisembarkPassenger()
        {
            NeoLifeBusStop stop = routeStops[currentStopIndex];
            Transform exit = stop.BoardingPoint;
            passenger.transform.SetParent(null, true);
            Vector3 exitPosition = exit.position + exit.forward * 2f;
            passenger.transform.SetPositionAndRotation(exitPosition, exit.rotation);

            if (passengerCollider != null) passengerCollider.enabled = true;
            if (passengerRenderers != null)
                foreach (Renderer renderer in passengerRenderers)
                    if (renderer != null) renderer.enabled = true;
            passenger.enabled = passengerControllerWasEnabled;

            passenger = null;
            passengerCollider = null;
            passengerRenderers = null;
            destinationStopIndex = -1;
        }

        public int FindStopIndex(NeoLifeBusStop stop)
        {
            if (stop == null || routeStops == null) return -1;
            for (int i = 0; i < routeStops.Length; i++)
                if (routeStops[i] == stop) return i;
            return -1;
        }

        public NeoLifeBusStop GetStop(int index)
        {
            if (routeStops == null || index < 0 || index >= routeStops.Length) return null;
            return routeStops[index];
        }

        private int FindNearestStopIndex(Vector3 position)
        {
            int best = 0;
            float bestDistance = float.MaxValue;
            for (int i = 0; i < routeStops.Length; i++)
            {
                if (routeStops[i] == null) continue;
                float distance = (routeStops[i].BoardingPoint.position - position).sqrMagnitude;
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