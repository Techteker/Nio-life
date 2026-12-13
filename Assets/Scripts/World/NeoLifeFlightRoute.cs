using UnityEngine;

namespace NeoLife.World
{
    /// <summary>Ordered aircraft path. Add runway, climb, cruise and approach waypoint transforms.</summary>
    public sealed class NeoLifeFlightRoute : MonoBehaviour
    {
        [SerializeField] private Transform[] waypoints;
        [SerializeField] private bool loopRoute = true;

        public int WaypointCount => waypoints == null ? 0 : waypoints.Length;
        public bool Loops => loopRoute;

        public Transform GetWaypoint(int index)
        {
            if (waypoints == null || index < 0 || index >= waypoints.Length) return null;
            return waypoints[index];
        }

        private void OnDrawGizmos()
        {
            if (waypoints == null) return;
            Gizmos.color = new Color(0.25f, 0.75f, 1f, 0.9f);
            for (int i = 0; i < waypoints.Length; i++)
            {
                if (waypoints[i] == null) continue;
                Gizmos.DrawSphere(waypoints[i].position, 1.2f);
                if (i + 1 < waypoints.Length && waypoints[i + 1] != null)
                    Gizmos.DrawLine(waypoints[i].position, waypoints[i + 1].position);
            }
            if (loopRoute && waypoints.Length > 1 && waypoints[0] != null && waypoints[waypoints.Length - 1] != null)
                Gizmos.DrawLine(waypoints[waypoints.Length - 1].position, waypoints[0].position);
        }
    }
}