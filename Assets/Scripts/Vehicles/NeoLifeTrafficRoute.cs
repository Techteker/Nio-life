using UnityEngine;

namespace NeoLife.Vehicles
{
    public sealed class NeoLifeTrafficRoute : MonoBehaviour
    {
        [SerializeField] private Transform[] waypoints;
        [SerializeField] private bool loop = true;

        public int WaypointCount => waypoints == null ? 0 : waypoints.Length;
        public bool Loops => loop;

        public Transform GetWaypoint(int index)
        {
            if (waypoints == null || waypoints.Length == 0) return null;
            int safeIndex = loop ? (index % waypoints.Length + waypoints.Length) % waypoints.Length
                : Mathf.Clamp(index, 0, waypoints.Length - 1);
            return waypoints[safeIndex];
        }

        public int GetClosestWaypointIndex(Vector3 position)
        {
            if (waypoints == null || waypoints.Length == 0) return 0;
            int bestIndex = 0;
            float bestDistance = float.MaxValue;
            for (int i = 0; i < waypoints.Length; i++)
            {
                if (waypoints[i] == null) continue;
                float distance = (waypoints[i].position - position).sqrMagnitude;
                if (distance < bestDistance) { bestDistance = distance; bestIndex = i; }
            }
            return bestIndex;
        }

        private void OnDrawGizmos()
        {
            if (waypoints == null || waypoints.Length == 0) return;
            Gizmos.color = new Color(0.2f, 0.8f, 1f, 0.85f);
            for (int i = 0; i < waypoints.Length; i++)
            {
                if (waypoints[i] == null) continue;
                Gizmos.DrawSphere(waypoints[i].position, 0.28f);
                Transform next = i + 1 < waypoints.Length ? waypoints[i + 1] : (loop ? waypoints[0] : null);
                if (next != null) Gizmos.DrawLine(waypoints[i].position, next.position);
            }
        }
    }
}