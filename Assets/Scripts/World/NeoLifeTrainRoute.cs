using UnityEngine;

namespace NeoLife.World
{
    public sealed class NeoLifeTrainRoute : MonoBehaviour
    {
        [SerializeField] private Transform[] trackWaypoints;
        [SerializeField] private bool loop = true;

        public int WaypointCount => trackWaypoints == null ? 0 : trackWaypoints.Length;
        public bool Loops => loop;

        public Transform GetWaypoint(int index)
        {
            if (trackWaypoints == null || trackWaypoints.Length == 0) return null;
            int safeIndex = loop ? (index % trackWaypoints.Length + trackWaypoints.Length) % trackWaypoints.Length
                : Mathf.Clamp(index, 0, trackWaypoints.Length - 1);
            return trackWaypoints[safeIndex];
        }

        public int GetClosestWaypointIndex(Vector3 position)
        {
            if (trackWaypoints == null || trackWaypoints.Length == 0) return 0;
            int best = 0;
            float bestDistance = float.MaxValue;
            for (int i = 0; i < trackWaypoints.Length; i++)
            {
                if (trackWaypoints[i] == null) continue;
                float distance = (trackWaypoints[i].position - position).sqrMagnitude;
                if (distance < bestDistance) { bestDistance = distance; best = i; }
            }
            return best;
        }

        private void OnDrawGizmos()
        {
            if (trackWaypoints == null || trackWaypoints.Length == 0) return;
            Gizmos.color = new Color(1f, 0.7f, 0.2f, 0.85f);
            for (int i = 0; i < trackWaypoints.Length; i++)
            {
                Transform point = trackWaypoints[i];
                if (point == null) continue;
                Gizmos.DrawSphere(point.position, 0.3f);
                Transform next = i + 1 < trackWaypoints.Length ? trackWaypoints[i + 1] :
                    (loop ? trackWaypoints[0] : null);
                if (next != null) Gizmos.DrawLine(point.position, next.position);
            }
        }
    }
}