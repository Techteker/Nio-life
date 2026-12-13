using UnityEngine;
using UnityEngine.UI;
using NeoLife.Backend;

namespace NeoLife.Vehicles
{
    public sealed class NeoLifeVehicleGarageUI : MonoBehaviour
    {
        [SerializeField] private NeoLifeVehicleGarageController garage;
        [SerializeField] private Transform listRoot;
        [SerializeField] private Button vehicleRowPrefab;
        [SerializeField] private Text statusText;
        [SerializeField] private Button spawnButton;
        [SerializeField] private Button exitVehicleButton;

        private void OnEnable()
        {
            if (garage != null)
            {
                garage.OnGarageLoaded += RenderVehicles;
                garage.OnError += ShowError;
                garage.RefreshGarage();
            }
            if (spawnButton != null) spawnButton.onClick.AddListener(SpawnActive);
            if (exitVehicleButton != null) exitVehicleButton.onClick.AddListener(ExitVehicle);
        }

        private void OnDisable()
        {
            if (garage != null)
            {
                garage.OnGarageLoaded -= RenderVehicles;
                garage.OnError -= ShowError;
            }
            if (spawnButton != null) spawnButton.onClick.RemoveListener(SpawnActive);
            if (exitVehicleButton != null) exitVehicleButton.onClick.RemoveListener(ExitVehicle);
        }

        private void RenderVehicles(NeoLifeOwnedVehicle[] vehicles)
        {
            if (listRoot == null || vehicleRowPrefab == null) return;
            for (int i = listRoot.childCount - 1; i >= 0; i--)
                Destroy(listRoot.GetChild(i).gameObject);

            if (vehicles == null || vehicles.Length == 0)
            {
                SetStatus("No registered vehicles. Buy a vehicle, then register it.");
                return;
            }

            foreach (var vehicle in vehicles)
            {
                var row = Instantiate(vehicleRowPrefab, listRoot);
                var label = row.GetComponentInChildren<Text>();
                string title = string.IsNullOrWhiteSpace(vehicle.nickname) ? vehicle.vehicle_item_id : vehicle.nickname;
                if (label != null) label.text = title + (vehicle.is_active ? "  • ACTIVE" : "  • Garage");
                string id = vehicle.id;
                row.onClick.AddListener(() => Activate(id));
            }
            SetStatus("Your garage • " + vehicles.Length + " vehicle(s)");
        }

        private void Activate(string vehicleId)
        {
            garage.ActivateVehicle(vehicleId);
            SetStatus("Setting active vehicle...");
        }

        private void SpawnActive()
        {
            garage.SpawnActiveVehicle();
            SetStatus("Spawning active vehicle...");
        }

        private void ExitVehicle()
        {
            garage.ExitVehicle();
            SetStatus("Exited vehicle.");
        }

        private void ShowError(string message) => SetStatus(message);
        private void SetStatus(string message)
        {
            if (statusText != null) statusText.text = message;
        }
    }
}