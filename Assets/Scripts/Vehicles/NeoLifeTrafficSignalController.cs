using UnityEngine;

namespace NeoLife.Vehicles
{
    public sealed class NeoLifeTrafficSignalController : MonoBehaviour
    {
        public enum SignalState { Green, Yellow, Red }

        [SerializeField] private SignalState initialState = SignalState.Green;
        [SerializeField] private float greenDuration = 18f;
        [SerializeField] private float yellowDuration = 3f;
        [SerializeField] private float redDuration = 15f;
        [SerializeField] private bool runAutomaticCycle = true;
        [SerializeField] private Renderer redLamp;
        [SerializeField] private Renderer yellowLamp;
        [SerializeField] private Renderer greenLamp;
        [SerializeField] private Color activeColor = Color.white;
        [SerializeField] private Color inactiveColor = new Color(0.12f, 0.12f, 0.12f);

        private float timer;
        public SignalState CurrentState { get; private set; }
        public bool AllowsTraffic => CurrentState == SignalState.Green;

        private void Awake()
        {
            CurrentState = initialState;
            timer = DurationFor(CurrentState);
            RefreshLamps();
        }

        private void Update()
        {
            if (!runAutomaticCycle) return;
            timer -= Time.deltaTime;
            if (timer > 0f) return;
            CurrentState = CurrentState == SignalState.Green ? SignalState.Yellow :
                CurrentState == SignalState.Yellow ? SignalState.Red : SignalState.Green;
            timer = DurationFor(CurrentState);
            RefreshLamps();
        }

        public void SetState(SignalState state)
        {
            CurrentState = state;
            timer = DurationFor(state);
            RefreshLamps();
        }

        private float DurationFor(SignalState state)
        {
            return Mathf.Max(0.1f, state == SignalState.Green ? greenDuration :
                state == SignalState.Yellow ? yellowDuration : redDuration);
        }

        private void RefreshLamps()
        {
            SetLamp(redLamp, CurrentState == SignalState.Red);
            SetLamp(yellowLamp, CurrentState == SignalState.Yellow);
            SetLamp(greenLamp, CurrentState == SignalState.Green);
        }

        private void SetLamp(Renderer lamp, bool active)
        {
            if (lamp == null) return;
            lamp.material.color = active ? activeColor : inactiveColor;
            if (lamp.material.HasProperty("_EmissionColor"))
            {
                lamp.material.EnableKeyword("_EMISSION");
                lamp.material.SetColor("_EmissionColor", active ? activeColor : Color.black);
            }
        }
    }
}