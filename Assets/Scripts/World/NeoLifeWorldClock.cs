using UnityEngine;

namespace NeoLife.World
{
    /// <summary>Lightweight game clock. Time is local to the running game session.</summary>
    public sealed class NeoLifeWorldClock : MonoBehaviour
    {
        [SerializeField, Range(0f, 24f)] private float startingHour = 8f;
        [SerializeField, Min(0f)] private float gameMinutesPerRealSecond = 1f;

        public float Hour { get; private set; }
        public int WholeHour => Mathf.FloorToInt(Hour) % 24;

        private void Awake() => Hour = startingHour;

        private void Update()
        {
            Hour = Mathf.Repeat(Hour + gameMinutesPerRealSecond * Time.deltaTime / 60f, 24f);
        }

        public string GetClockText()
        {
            int hour = WholeHour;
            int minute = Mathf.FloorToInt((Hour - Mathf.Floor(Hour)) * 60f);
            return $"{hour:00}:{minute:00}";
        }
    }
}