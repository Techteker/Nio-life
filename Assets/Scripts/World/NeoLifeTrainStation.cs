using UnityEngine;

namespace NeoLife.World
{
    public sealed class NeoLifeTrainStation : MonoBehaviour
    {
        [SerializeField] private string stationId = "neo_city_central";
        [SerializeField] private string displayName = "Neo City Central";
        [SerializeField] private Transform platformBoardingPoint;
        [SerializeField, Min(0)] private int routeWaypointIndex;

        public string StationId => stationId;
        public string DisplayName => displayName;
        public Transform BoardingPoint => platformBoardingPoint != null ? platformBoardingPoint : transform;
        public int RouteWaypointIndex => routeWaypointIndex;

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(0.95f, 0.75f, 0.2f, 1f);
            Gizmos.DrawWireSphere(BoardingPoint.position, 1.25f);
            Gizmos.DrawLine(BoardingPoint.position, BoardingPoint.position + BoardingPoint.forward * 3f);
        }
    }
}