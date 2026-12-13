using System;
using UnityEngine;

namespace NeoLife.NPC
{
    /// <summary>Local prototype reputation meter. Do not use for secure rewards or competitive ranking.</summary>
    public sealed class NeoLifeSocialReputation : MonoBehaviour
    {
        [SerializeField] private string saveId = "player";
        [SerializeField, Range(-100,100)] private int startingReputation;
        [SerializeField] private int minimum = -100;
        [SerializeField] private int maximum = 100;

        public int Value { get; private set; }
        public event Action<int, string> ReputationChanged;
        private string Key => "neo_social_rep_" + saveId;

        private void Awake()
        {
            Value = Mathf.Clamp(PlayerPrefs.GetInt(Key, startingReputation), minimum, maximum);
        }

        public void RecordPositiveAction(int points = 1) => Change(Mathf.Abs(points));
        public void RecordNegativeAction(int points = 1) => Change(-Mathf.Abs(points));

        public string GetTier()
        {
            if (Value >= 75) return "Beloved";
            if (Value >= 35) return "Popular";
            if (Value >= -14) return "Neutral";
            if (Value >= -49) return "Unpopular";
            return "Outcast";
        }

        private void Change(int amount)
        {
            int next = Mathf.Clamp(Value + amount, minimum, maximum);
            if (next == Value) return;
            Value = next;
            PlayerPrefs.SetInt(Key, Value);
            PlayerPrefs.Save();
            ReputationChanged?.Invoke(Value, GetTier());
        }
    }
}