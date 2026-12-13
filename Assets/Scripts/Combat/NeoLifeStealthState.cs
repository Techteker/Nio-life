using UnityEngine;

namespace NeoLife.Combat
{
    public sealed class NeoLifeStealthState : MonoBehaviour
    {
        [SerializeField, Range(0.05f, 1f)] private float detectionMultiplier = 0.25f;
        public bool IsStealthed { get; private set; }
        public float DetectionMultiplier => IsStealthed ? detectionMultiplier : 1f;
        public void SetStealthed(bool value) => IsStealthed = value;
    }
}
