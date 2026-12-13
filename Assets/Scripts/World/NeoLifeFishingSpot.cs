using UnityEngine;

namespace NeoLife.World
{
    [RequireComponent(typeof(Collider))]
    public sealed class NeoLifeFishingSpot : MonoBehaviour
    {
        [SerializeField] private string spotId = "neo_city_pond";
        [SerializeField] private string displayName = "City Pond";
        [SerializeField] private NeoLifeFishDefinition[] availableFish;
        [SerializeField, Min(0f)] private float biteDelayMin = 2f;
        [SerializeField, Min(0f)] private float biteDelayMax = 6f;
        [SerializeField, Min(0f)] private float reelWindow = 2.5f;

        public string SpotId => spotId;
        public string DisplayName => displayName;
        public float ReelWindow => reelWindow;
        public bool HasFish => availableFish != null && availableFish.Length > 0;

        private void Reset() => GetComponent<Collider>().isTrigger = true;

        public NeoLifeFishDefinition RollFish()
        {
            if (!HasFish) return null;
            return availableFish[Random.Range(0, availableFish.Length)];
        }

        public float RollBiteDelay()
        {
            float min = Mathf.Max(0f, biteDelayMin);
            return Random.Range(min, Mathf.Max(min, biteDelayMax));
        }
    }
}
