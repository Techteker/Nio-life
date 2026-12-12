using UnityEngine;
using NeoLife.Player;
using NeoLife.Backend;

namespace NeoLife.World
{
    [RequireComponent(typeof(Collider))]
    public sealed class NeoLifeCheckpoint : MonoBehaviour
    {
        [SerializeField] private string checkpointId = "neo_city_spawn";
        [SerializeField] private string regionId = "neo_city";
        [SerializeField] private NeoLifeWorldStateBridge worldStateBridge;
        [SerializeField] private Transform respawnPoint;
        [SerializeField] private bool saveOnlyOncePerPlayer = true;

        private bool hasSaved;

        private void Reset()
        {
            var trigger = GetComponent<Collider>();
            trigger.isTrigger = true;
        }

        private void Awake()
        {
            var trigger = GetComponent<Collider>();
            if (trigger != null && !trigger.isTrigger)
                Debug.LogWarning("NeoLifeCheckpoint collider should be marked Is Trigger.", this);

            if (worldStateBridge == null)
                worldStateBridge = FindObjectOfType<NeoLifeWorldStateBridge>();

            if (respawnPoint == null) respawnPoint = transform;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (hasSaved && saveOnlyOncePerPlayer) return;

            var player = other.GetComponentInParent<NeoLifeThirdPersonController>();
            if (player == null) return;

            if (worldStateBridge == null)
            {
                Debug.LogWarning("Checkpoint reached, but NeoLifeWorldStateBridge is not assigned.", this);
                return;
            }

            if (!string.IsNullOrWhiteSpace(regionId))
                worldStateBridge.SetCurrentRegion(regionId);

            worldStateBridge.SaveAtCheckpoint(
                checkpointId,
                respawnPoint,
                () =>
                {
                    hasSaved = true;
                    Debug.Log("NEO LIFE checkpoint saved: " + checkpointId, this);
                },
                error => Debug.LogWarning("NEO LIFE checkpoint save failed: " + error, this)
            );
        }
    }
}