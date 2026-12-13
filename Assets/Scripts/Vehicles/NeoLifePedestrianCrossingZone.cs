using System.Collections.Generic;
using UnityEngine;

namespace NeoLife.Vehicles
{
    [RequireComponent(typeof(Collider))]
    public sealed class NeoLifePedestrianCrossingZone : MonoBehaviour
    {
        [SerializeField] private string pedestrianTag = "Pedestrian";
        [SerializeField] private bool treatPlayerAsPedestrian = true;
        private readonly HashSet<Collider> occupants = new HashSet<Collider>();

        public bool IsOccupied => occupants.Count > 0;

        private void Reset()
        {
            Collider zone = GetComponent<Collider>();
            zone.isTrigger = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other == null) return;
            bool isPedestrian = (!string.IsNullOrEmpty(pedestrianTag) && other.CompareTag(pedestrianTag)) ||
                (treatPlayerAsPedestrian && other.CompareTag("Player"));
            if (isPedestrian) occupants.Add(other);
        }

        private void OnTriggerExit(Collider other)
        {
            if (other != null) occupants.Remove(other);
        }

        private void OnDisable() => occupants.Clear();
    }
}