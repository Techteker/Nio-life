using UnityEngine;

namespace NeoLife.World
{
    public enum NeoLifeFishRarity { Common, Uncommon, Rare, Epic, Legendary }

    [CreateAssetMenu(menuName = "NEO LIFE/Ocean/Fish Definition", fileName = "Fish_")]
    public sealed class NeoLifeFishDefinition : ScriptableObject
    {
        [SerializeField] private string fishId = "blue_koi";
        [SerializeField] private string displayName = "Blue Koi";
        [SerializeField] private NeoLifeFishRarity rarity = NeoLifeFishRarity.Common;
        [SerializeField, Min(0.05f)] private float minSize = 0.2f;
        [SerializeField, Min(0.05f)] private float maxSize = 0.6f;
        [SerializeField, Min(0)] private int coinValue = 5;
        [SerializeField] private Sprite icon;

        public string FishId => fishId;
        public string DisplayName => displayName;
        public NeoLifeFishRarity Rarity => rarity;
        public int CoinValue => coinValue;
        public Sprite Icon => icon;

        public float RollSize()
        {
            float min = Mathf.Max(0.05f, minSize);
            return Random.Range(min, Mathf.Max(min, maxSize));
        }
    }
}
