using UnityEngine;

namespace NeoLife.Player
{
    public sealed class NeoLifeMobileInput : MonoBehaviour
    {
        public static Vector2 Move { get; private set; }
        public static bool SprintHeld { get; private set; }
        public static float Fly { get; private set; }

        public void SetMove(Vector2 value) => Move = Vector2.ClampMagnitude(value, 1f);
        public void StopMove() => Move = Vector2.zero;
        public void SetSprint(bool value) => SprintHeld = value;
        public void SetFly(float value) => Fly = Mathf.Clamp(value, -1f, 1f);
        public void StopFly() => Fly = 0f;

        private void OnDisable()
        {
            Move = Vector2.zero;
            SprintHeld = false;
            Fly = 0f;
        }
    }
}
