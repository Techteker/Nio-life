using UnityEngine;
using NeoLife.Backend;

namespace NeoLife.World
{
    [RequireComponent(typeof(Collider))]
    public sealed class NeoLifeItemPickup : MonoBehaviour
    {
        [SerializeField] private string pickupId;
        [SerializeField] private NeoLifeInventoryClient inventoryClient;
        [SerializeField] private bool hideAfterSuccessfulPickup = true;
        private bool requestPending;

        private void Reset() => GetComponent<Collider>().isTrigger = true;

        private void OnTriggerEnter(Collider other)
        {
            if (!other.CompareTag("Player")) return;
            TryCollect();
        }

        public void TryCollect()
        {
            if (requestPending || string.IsNullOrWhiteSpace(pickupId) || inventoryClient == null) return;
            requestPending = true;
            inventoryClient.Pickup(pickupId,
                _ => { if (hideAfterSuccessfulPickup) gameObject.SetActive(false); else requestPending = false; },
                error => { requestPending = false; Debug.LogWarning("[NEO LIFE Pickup] " + error); });
        }
    }
}
