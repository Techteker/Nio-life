using UnityEngine;

namespace NeoLife.NPC
{
    public sealed class NeoLifePedestrianManager : MonoBehaviour
    {
        [SerializeField] private GameObject pedestrianPrefab;
        [SerializeField] private NeoLifePedestrianRoute[] sidewalkRoutes;
        [SerializeField, Range(0, 30)] private int maximumPedestrians = 10;
        private GameObject[] spawned;

        private void Start() => SpawnPedestrians();

        public void SpawnPedestrians()
        {
            ClearPedestrians();
            if (pedestrianPrefab == null || sidewalkRoutes == null) return;
            int limit = Mathf.Min(maximumPedestrians, sidewalkRoutes.Length);
            spawned = new GameObject[limit];
            int count = 0;

            for (int i = 0; i < sidewalkRoutes.Length && count < limit; i++)
            {
                NeoLifePedestrianRoute route = sidewalkRoutes[i];
                if (route == null || route.PointCount == 0) continue;
                Transform start = route.GetPoint(0);
                if (start == null) continue;

                GameObject pedestrian = Instantiate(pedestrianPrefab, start.position, start.rotation, transform);
                NeoLifePedestrianWalkerAI walker = pedestrian.GetComponent<NeoLifePedestrianWalkerAI>();
                if (walker == null) { Destroy(pedestrian); continue; }
                walker.Configure(route);
                spawned[count++] = pedestrian;
            }
        }

        public void ClearPedestrians()
        {
            if (spawned == null) return;
            foreach (GameObject pedestrian in spawned)
                if (pedestrian != null) Destroy(pedestrian);
            spawned = null;
        }

        private void OnDestroy() => ClearPedestrians();
    }
}