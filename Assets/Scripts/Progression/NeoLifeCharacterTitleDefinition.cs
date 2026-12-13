using UnityEngine;

namespace NeoLife.Progression
{
    [CreateAssetMenu(fileName = "Title_", menuName = "NEO LIFE/Progression/Character Title")]
    public sealed class NeoLifeCharacterTitleDefinition : ScriptableObject
    {
        public string titleId;
        public string displayName;
        [TextArea(1, 3)] public string description;
        [Min(1)] public int requiredLevel = 1;
    }
}
