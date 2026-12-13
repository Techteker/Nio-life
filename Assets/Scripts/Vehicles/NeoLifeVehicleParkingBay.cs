using UnityEngine;

namespace NeoLife.Vehicles
{
    [RequireComponent(typeof(Collider))]
    public sealed class NeoLifeVehicleParkingBay : MonoBehaviour
    {
        [SerializeField] private NeoLifeVehicleGarageController garage;
        [SerializeField] private float maximumParkingSpeedKph = 1.5f;
        private bool requestSent;

        private void Reset()
        {
            Collider trigger = GetComponent<Collider>();
            trigger.isTrigger = true;
        }

        private void OnTriggerStay(Collider other)
        {
            if (requestSent || garage == null) return;
            NeoLifeVehicleDriveController vehicle = other.GetComponentInParent<NeoLifeVehicleDriveController>();
            if (vehicle == null || vehicle.SpeedKph > maximumParkingSpeedKph) return;
            requestSent = garage.ParkAtBay(vehicle);
        }

        private void OnTriggerExit(Collider other)
        {
            if (other.GetComponentInParent<NeoLifeVehicleDriveController>() != null)
                requestSent = false;
        }
    }
}