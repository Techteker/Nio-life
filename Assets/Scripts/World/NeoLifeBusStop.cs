using UnityEngine;

namespace NeoLife.World
{
    /// <summary>Scene marker and route metadata for future public transport gameplay.</summary>
    public sealed class NeoLifeBusStop : MonoBehaviour
    {
        [SerializeField] private string stopId = "neo_city_central";
        [SerializeField] private string displayName = "Neo City Central";
        [SerializeField] private Transform boardingPoint;
        [SerializeField] private Transform[] connectedStops;

        public string StopId => stopId;
        public string DisplayName => displayName;
        public Transform BoardingPoint => boardingPoint != null ? boardingPoint : transform;
        public int ConnectionCount => connectedStops == null ? 0 : connectedStops.Length;

        public Transform GetConnection(int index)
        {
            if (connectedStops == null || index < 0 || index >= connectedStops.Length) return null;
            return connectedStops[index];
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(0.2f, 0.85f, 0.95f, 1f);
            Gizmos.DrawWireSphere(BoardingPoint.position, 1f);
            if (connectedStops == null) return;
            foreach (Transform stop in connectedStops)
                if (stop != null) Gizmos.DrawLine(BoardingPoint.position, stop.position);
        }
    }
}