using UnityEngine;

namespace NeoLife.World
{
    /// <summary>Airport stop linked to a waypoint on the configured flight route.</summary>
    public sealed class NeoLifeAirportTerminal : MonoBehaviour
    {
        [SerializeField] private string airportId = "neo_city_airport";
        [SerializeField] private string displayName = "Neo City International";
        [SerializeField] private Transform boardingPoint;
        [SerializeField, Min(0)] private int routeWaypointIndex;

        public string AirportId => airportId;
        public string DisplayName => displayName;
        public Transform BoardingPoint => boardingPoint != null ? boardingPoint : transform;
        public int RouteWaypointIndex => routeWaypointIndex;
    }
}