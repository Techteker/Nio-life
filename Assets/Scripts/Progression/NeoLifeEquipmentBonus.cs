using UnityEngine;

namespace NeoLife.Progression
{
    [CreateAssetMenu(fileName = "EquipmentBonus_", menuName = "NEO LIFE/Progression/Equipment Bonus")]
    public sealed class NeoLifeEquipmentBonus : ScriptableObject
    {
        [Tooltip("Must match store_catalog.id exactly.")]
        public string itemId;
        [Min(0f)] public float strengthBonus;
        [Min(0f)] public float speedBonus;
        [Min(0f)] public float defenceBonus;
        [Min(0f)] public float maxHealthBonus;
    }
}
