using System;
using UnityEngine;
using NeoLife.Backend;
using NeoLife.Player;

namespace NeoLife.Vehicles
{
    [Serializable] public class NeoLifeVehiclePrefab
    {
        public string itemId;
        public GameObject prefab;
    }

    public sealed class NeoLifeVehicleGarageController : MonoBehaviour
    {
        [SerializeField] private NeoLifeGarageClient garage;
        [SerializeField] private NeoLifeVehiclePrefab[] vehiclePrefabs;
        [SerializeField] private Transform spawnPoint;
        [SerializeField] private NeoLifeThirdPersonController player;
        [SerializeField] private float enterRadius = 4f;

        private GameObject spawnedVehicle;
        private NeoLifeVehicleEnterExit activeVehicle;\n        private string activeVehicleId;
        public NeoLifeOwnedVehicle[] Vehicles { get; private set; } = Array.Empty<NeoLifeOwnedVehicle>();
        public event Action<NeoLifeOwnedVehicle[]> OnGarageLoaded;
        public event Action<string> OnError;

        public void RefreshGarage()
        {
            if (garage == null) { OnError?.Invoke("Garage client is not assigned."); return; }
            garage.LoadVehicles(items => { Vehicles = items ?? Array.Empty<NeoLifeOwnedVehicle>(); OnGarageLoaded?.Invoke(Vehicles); },
                message => OnError?.Invoke(message));
        }

        public void RegisterPurchasedVehicle(string itemId)
        {
            garage.RegisterPurchasedVehicle(itemId, _ => RefreshGarage(), message => OnError?.Invoke(message));
        }

        public void ActivateVehicle(string vehicleId)
        {
            garage.Activate(vehicleId, _ => RefreshGarage(), message => OnError?.Invoke(message));
        }

        public void ParkVehicle(string vehicleId)
        {
            garage.Park(vehicleId, _ => { DespawnVehicle(); RefreshGarage(); }, message => OnError?.Invoke(message));
        }

        public void SpawnActiveVehicle()
        {
            var owned = Array.Find(Vehicles, v => v.is_active);
            if (owned == null) { OnError?.Invoke("Select an active vehicle in your garage first."); return; }
            var mapping = Array.Find(vehiclePrefabs, p => p.itemId == owned.vehicle_item_id);
            if (mapping == null || mapping.prefab == null) { OnError?.Invoke("This vehicle has no Unity prefab assigned yet."); return; }
            DespawnVehicle();
            Transform point = spawnPoint != null ? spawnPoint : transform;
            spawnedVehicle = Instantiate(mapping.prefab, point.position, point.rotation);\n            activeVehicleId = owned.id;
            activeVehicle = spawnedVehicle.GetComponent<NeoLifeVehicleEnterExit>();
            if (activeVehicle == null) OnError?.Invoke("Vehicle prefab needs NeoLifeVehicleEnterExit.");
        }

        public bool EnterNearestVehicle()
        {
            if (player == null) { OnError?.Invoke("Assign the player controller."); return false; }
            if (activeVehicle == null && spawnedVehicle != null)
                activeVehicle = spawnedVehicle.GetComponent<NeoLifeVehicleEnterExit>();
            if (activeVehicle == null || Vector3.Distance(player.transform.position, activeVehicle.transform.position) > enterRadius)
                return false;
            return activeVehicle.TryEnter(player);
        }

        public void ExitVehicle() => activeVehicle?.Exit();
        public bool ParkAtBay(NeoLifeVehicleDriveController candidate)\n        {\n            if (candidate == null || spawnedVehicle == null || candidate.gameObject != spawnedVehicle || string.IsNullOrEmpty(activeVehicleId)) return false;\n            if (candidate.SpeedKph > 1.5f) return false;\n            ParkVehicle(activeVehicleId);\n            return true;\n        }\n\n        public void SetThrottle(float value) => spawnedVehicle?.GetComponent<NeoLifeVehicleDriveController>()?.SetThrottle(value);
        public void SetSteering(float value) => spawnedVehicle?.GetComponent<NeoLifeVehicleDriveController>()?.SetSteering(value);
        public void SetBrake(bool value) => spawnedVehicle?.GetComponent<NeoLifeVehicleDriveController>()?.SetBrake(value);

        private void DespawnVehicle()
        {
            if (activeVehicle != null && activeVehicle.HasDriver) activeVehicle.Exit();
            if (spawnedVehicle != null) Destroy(spawnedVehicle);
            spawnedVehicle = null;
            activeVehicle = null;
        }

        private void OnDisable()
        {
            if (activeVehicle != null && activeVehicle.HasDriver) activeVehicle.Exit();
        }
    }
}