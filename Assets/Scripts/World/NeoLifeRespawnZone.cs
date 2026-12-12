using System.Collections.Generic;
using UnityEngine;
using NeoLife.Player;
using NeoLife.Backend;

namespace NeoLife.World
{
    [RequireComponent(typeof(Collider))]
    public sealed class NeoLifeRespawnZone : MonoBehaviour
    {
        [SerializeField] private Transform respawnPoint;
        [SerializeField] private NeoLifeWorldStateBridge worldStateBridge;

        private readonly HashSet<int> playersInside = new HashSet<int>();

        private void Reset()
        {
            var zoneCollider = GetComponent<Collider>();
            zoneCollider.isTrigger = true;
        }

        private void Awake()
        {
            var zoneCollider = GetComponent<Collider>();
            if (zoneCollider != null && !zoneCollider.isTrigger)
                Debug.LogWarning("NeoLifeRespawnZone collider should have Is Trigger enabled.", this);

            if (worldStateBridge == null)
                worldStateBridge = FindObjectOfType<NeoLifeWorldStateBridge>();
        }

        private void OnTriggerEnter(Collider other)
        {
            var player = other.GetComponentInParent<NeoLifeThirdPersonController>();
            if (player == null || !playersInside.Add(player.GetInstanceID())) return;

            if (respawnPoint == null)
            {
                Debug.LogWarning("Respawn zone has no Respawn Point assigned.", this);
                return;
            }

            player.TeleportTo(respawnPoint.position, respawnPoint.rotation);

            if (worldStateBridge != null)
            {
                worldStateBridge.SaveCurrentState(
                    () => Debug.Log("NEO LIFE respawn position saved.", this),
                    error => Debug.LogWarning("Respawn save failed: " + error, this)
                );
            }
        }

        private void OnTriggerExit(Collider other)
        {
            var player = other.GetComponentInParent<NeoLifeThirdPersonController>();
            if (player != null) playersInside.Remove(player.GetInstanceID());
        }
    }
}