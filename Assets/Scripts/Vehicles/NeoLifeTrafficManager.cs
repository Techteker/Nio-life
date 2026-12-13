using UnityEngine;

namespace NeoLife.Vehicles
{
    public sealed class NeoLifeTrafficManager : MonoBehaviour
    {
        [SerializeField] private GameObject trafficVehiclePrefab;
        [SerializeField] private NeoLifeTrafficRoute[] routes;
        [SerializeField, Range(1, 20)] private int maxVehicles = 8;

        private GameObject[] spawned;

        private void Start() => SpawnTraffic();

        public void SpawnTraffic()
        {
            ClearTraffic();
            if (trafficVehiclePrefab == null || routes == null) return;
            int count = Mathf.Min(Mathf.Min(maxVehicles, routes.Length), 20);
            spawned = new GameObject[count];
            int created = 0;
            for (int i = 0; i < routes.Length && created < count; i++)
            {
                NeoLifeTrafficRoute route = routes[i];
                if (route == null || route.WaypointCount == 0) continue;
                Transform start = route.GetWaypoint(0);
                if (start == null) continue;
                GameObject vehicle = Instantiate(trafficVehiclePrefab, start.position, start.rotation, transform);
                NeoLifeTrafficVehicleAI ai = vehicle.GetComponent<NeoLifeTrafficVehicleAI>();
                if (ai == null) { Destroy(vehicle); continue; }
                ai.Configure(route);
                spawned[created++] = vehicle;
            }
        }

        public void ClearTraffic()
        {
            if (spawned == null) return;
            foreach (GameObject vehicle in spawned)
                if (vehicle != null) Destroy(vehicle);
            spawned = null;
        }

        private void OnDestroy() => ClearTraffic();
    }
}