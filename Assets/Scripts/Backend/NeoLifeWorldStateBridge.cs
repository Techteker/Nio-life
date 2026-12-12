using System;
using UnityEngine;
using NeoLife.Player;

namespace NeoLife.Backend
{
    // Connects the live player transform/form to the authenticated Supabase world-state client.
    // Call SaveAtCheckpoint from checkpoint triggers and LoadAfterLogin after authentication.
    public sealed class NeoLifeWorldStateBridge : MonoBehaviour
    {
        [SerializeField] private NeoLifeWorldStateClient worldStateClient;
        [SerializeField] private NeoLifeThirdPersonController playerController;
        [SerializeField] private Transform playerRoot;
        [SerializeField] private string currentRegionId = "neo_city";
        [SerializeField] private string activeCheckpointId = "neo_city_spawn";
        [SerializeField] private Transform checkpointSpawn;

        public void LoadAfterLogin(Action onLoaded = null, Action<string> onError = null)
        {
            if (worldStateClient == null || playerRoot == null || playerController == null)
            {
                onError?.Invoke("Assign WorldStateClient, PlayerRoot and PlayerController.");
                return;
            }

            worldStateClient.LoadMyWorldState(state =>
            {
                if (state.current_region_id != currentRegionId)
                {
                    onError?.Invoke("Saved region is " + state.current_region_id +
                        ". Load that region before applying its saved position.");
                    return;
                }

                Vector3 savedPosition = new Vector3(state.position_x, state.position_y, state.position_z);
                if (Enum.TryParse(state.active_form, true, out NeoLifeForm form))
                    playerController.SetForm(form);

                // Reset CharacterController collision state during position restoration.
                playerController.TeleportTo(savedPosition, playerController.transform.rotation);
                if (playerRoot != playerController.transform)
                    playerRoot.position = savedPosition;
                onLoaded?.Invoke();
            }, onError);
        }

        public void SaveCurrentState(Action onSaved = null, Action<string> onError = null)
        {
            if (worldStateClient == null || playerRoot == null || playerController == null)
            {
                onError?.Invoke("Assign WorldStateClient, PlayerRoot and PlayerController.");
                return;
            }

            var position = playerRoot.position;
            var state = new PlayerWorldState
            {
                current_region_id = currentRegionId,
                position_x = position.x,
                position_y = position.y,
                position_z = position.z,
                active_form = playerController.CurrentForm.ToString().ToLowerInvariant(),
                last_checkpoint = new WorldCheckpointData
                {
                    checkpoint_id = activeCheckpointId,
                    spawn_x = checkpointSpawn != null ? checkpointSpawn.position.x : position.x,
                    spawn_y = checkpointSpawn != null ? checkpointSpawn.position.y : position.y,
                    spawn_z = checkpointSpawn != null ? checkpointSpawn.position.z : position.z
                }
            };

            worldStateClient.SaveMyWorldState(state, onSaved, onError);
        }

        public void SaveAtCheckpoint(string checkpointId, Transform spawnPoint,
            Action onSaved = null, Action<string> onError = null)
        {
            if (!string.IsNullOrWhiteSpace(checkpointId)) activeCheckpointId = checkpointId;
            if (spawnPoint != null) checkpointSpawn = spawnPoint;
            SaveCurrentState(onSaved, onError);
        }

        public void SetCurrentRegion(string regionId)
        {
            if (!string.IsNullOrWhiteSpace(regionId)) currentRegionId = regionId;
        }
    }
}