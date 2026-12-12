using System;
using System.Collections.Generic;
using UnityEngine;
using NeoLife.Backend;

namespace NeoLife.Homes
{
    [Serializable]
    public class NeoLifeFurniturePrefab
    {
        public string itemId;
        public GameObject prefab;
    }

    public sealed class NeoLifeFurniturePlacementController : MonoBehaviour
    {
        [Header("Backend")]
        [SerializeField] private NeoLifeHomeClient homeClient;
        [SerializeField] private NeoLifeInventoryClient inventoryClient;
        [SerializeField] private string regionId = "neo_city";
        [SerializeField] private string homeName = "My Home";

        [Header("Placement")]
        [SerializeField] private Camera buildCamera;
        [SerializeField] private LayerMask buildSurfaceMask = ~0;
        [SerializeField] private float gridSize = 0.5f;
        [SerializeField] private float maxBuildDistance = 20f;
        [SerializeField] private List<NeoLifeFurniturePrefab> furniturePrefabs = new List<NeoLifeFurniturePrefab>();

        private readonly NeoLifeHomeLayout layout = new NeoLifeHomeLayout();
        private readonly List<GameObject> placedObjects = new List<GameObject>();
        private NeoLifeStoreItem[] catalog = Array.Empty<NeoLifeStoreItem>();
        private NeoLifeInventoryRecord[] inventory = Array.Empty<NeoLifeInventoryRecord>();
        private GameObject preview;
        private string selectedItemId;
        private float previewRotation;
        private bool previewValid;

        public IReadOnlyList<NeoLifeHomePlacement> Placements => layout.placements;
        public bool IsPlacing => preview != null;

        private void Awake()
        {
            if (buildCamera == null) buildCamera = Camera.main;
        }

        public void LoadHome(Action onReady = null)
        {
            if (homeClient == null || inventoryClient == null) { Debug.LogWarning("[NEO LIFE Home] Assign backend clients."); return; }
            inventoryClient.LoadCatalog(items =>
            {
                catalog = items ?? Array.Empty<NeoLifeStoreItem>();
                inventoryClient.LoadInventory(records =>
                {
                    inventory = records ?? Array.Empty<NeoLifeInventoryRecord>();
                    homeClient.LoadHome(regionId, home =>
                    {
                        ClearPlacedObjects();
                        layout.placements.Clear();
                        if (home != null && home.layout != null && home.layout.placements != null)
                        {
                            layout.placements.AddRange(home.layout.placements);
                            homeName = home.home_name;
                            foreach (var placement in layout.placements) SpawnPlaced(placement);
                        }
                        onReady?.Invoke();
                    }, Debug.LogWarning);
                }, Debug.LogWarning);
            }, Debug.LogWarning);
        }

        public bool BeginPlacement(string itemId)
        {
            if (preview != null) Destroy(preview);
            var item = Array.Find(catalog, x => x.id == itemId);
            if (item == null || (item.item_type != "furniture" && item.item_type != "decoration"))
            {
                Debug.LogWarning("[NEO LIFE Home] Only furniture and decorations can be placed.");
                return false;
            }
            int owned = Array.Find(inventory, x => x.item_id == itemId)?.quantity ?? 0;
            int alreadyPlaced = layout.placements.FindAll(x => x.item_id == itemId).Count;
            if (owned <= alreadyPlaced) { Debug.LogWarning("[NEO LIFE Home] You need to own this item first."); return false; }

            var entry = furniturePrefabs.Find(x => x.itemId == itemId);
            if (entry == null || entry.prefab == null) { Debug.LogWarning("[NEO LIFE Home] Missing prefab for " + itemId); return false; }
            selectedItemId = itemId;
            previewRotation = 0f;
            preview = Instantiate(entry.prefab);
            preview.name = "FurniturePreview_" + itemId;
            SetPreviewColliders(preview, false);
            previewValid = false;
            return true;
        }

        private void Update()
        {
            if (preview == null || buildCamera == null) return;
            Ray ray = buildCamera.ScreenPointToRay(new Vector3(Screen.width * 0.5f, Screen.height * 0.5f, 0f));
            if (!Physics.Raycast(ray, out RaycastHit hit, maxBuildDistance, buildSurfaceMask))
            {
                previewValid = false;
                return;
            }
            Vector3 point = hit.point;
            float safeGridSize = Mathf.Max(0.1f, gridSize);
            point.x = Mathf.Round(point.x / safeGridSize) * safeGridSize;
            point.z = Mathf.Round(point.z / safeGridSize) * safeGridSize;
            preview.transform.SetPositionAndRotation(point, Quaternion.Euler(0f, previewRotation, 0f));
            previewValid = true;
        }

        public void RotatePreview()
        {
            if (preview == null) return;
            previewRotation = (previewRotation + 90f) % 360f;
        }

        public void ConfirmPlacement()
        {
            if (preview == null || !previewValid) return;
            var point = preview.transform.position;
            var placement = new NeoLifeHomePlacement
            {
                placement_id = Guid.NewGuid().ToString("D"),
                item_id = selectedItemId,
                x = point.x, y = point.y, z = point.z,
                rotation_y = previewRotation
            };
            layout.placements.Add(placement);
            preview.name = "Placed_" + selectedItemId;
            SetPreviewColliders(preview, true);
            placedObjects.Add(preview);
            preview = null;
            selectedItemId = null;
        }

        public void CancelPlacement()
        {
            if (preview != null) Destroy(preview);
            preview = null;
            selectedItemId = null;
            previewValid = false;
        }

        public void RemoveLastPlacement()
        {
            if (layout.placements.Count == 0) return;
            int index = layout.placements.Count - 1;
            layout.placements.RemoveAt(index);
            if (index < placedObjects.Count && placedObjects[index] != null) Destroy(placedObjects[index]);
            if (index < placedObjects.Count) placedObjects.RemoveAt(index);
        }

        public void SaveHome()
        {
            if (preview != null) { Debug.LogWarning("[NEO LIFE Home] Confirm or cancel the current placement first."); return; }
            homeClient.SaveHome(regionId, homeName, layout,
                _ => Debug.Log("[NEO LIFE Home] Home saved."),
                error => Debug.LogWarning("[NEO LIFE Home] " + error));
        }

        public void SetHomeName(string value)
        {
            if (!string.IsNullOrWhiteSpace(value)) homeName = value.Trim().Substring(0, Mathf.Min(40, value.Trim().Length));
        }

        private void SpawnPlaced(NeoLifeHomePlacement placement)
        {
            var entry = furniturePrefabs.Find(x => x.itemId == placement.item_id);
            if (entry == null || entry.prefab == null) return;
            var instance = Instantiate(entry.prefab,
                new Vector3(placement.x, placement.y, placement.z),
                Quaternion.Euler(0f, placement.rotation_y, 0f));
            instance.name = "Placed_" + placement.item_id;
            placedObjects.Add(instance);
        }

        private void ClearPlacedObjects()
        {
            CancelPlacement();
            foreach (var instance in placedObjects) if (instance != null) Destroy(instance);
            placedObjects.Clear();
        }

        private static void SetPreviewColliders(GameObject target, bool enabled)
        {
            foreach (var collider in target.GetComponentsInChildren<Collider>()) collider.enabled = enabled;
        }
    }
}
