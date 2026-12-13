using UnityEngine;

namespace NeoLife.Vehicles
{
    [RequireComponent(typeof(Collider))]
    public sealed class NeoLifeTrafficSignalStopLine : MonoBehaviour
    {
        [SerializeField] private NeoLifeTrafficSignalController signal;
        public bool MustStop => signal != null && !signal.AllowsTraffic;

        private void Reset()
        {
            Collider trigger = GetComponent<Collider>();
            trigger.isTrigger = false;
        }
    }
}