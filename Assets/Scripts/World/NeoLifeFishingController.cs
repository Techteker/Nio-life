using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;

namespace NeoLife.World
{
    public enum NeoLifeFishingState { Idle, WaitingForBite, BiteReady, Caught, Failed }

    [Serializable] public sealed class FishCatchEvent : UnityEvent<string, float, int> { }

    public sealed class NeoLifeFishingController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Transform player;
        [SerializeField] private Transform castOrigin;
        [SerializeField] private NeoLifeAquariumCollection aquarium;

        [Header("Fishing")]
        [SerializeField, Min(0.5f)] private float maxFishingDistance = 4f;
        [SerializeField, Min(1)] private int tapsRequired = 3;
        [SerializeField] private FishCatchEvent onFishCaught = new FishCatchEvent();
        [SerializeField] private UnityEvent<string> onStatusChanged = new UnityEvent<string>();

        private NeoLifeFishingSpot currentSpot;
        private NeoLifeFishingState state = NeoLifeFishingState.Idle;
        private Coroutine fishingRoutine;
        private int reelTaps;
        private NeoLifeFishDefinition hookedFish;
        private float hookedSize;

        public NeoLifeFishingState State => state;
        public bool CanCast => state == NeoLifeFishingState.Idle && currentSpot != null && currentSpot.HasFish;

        private void OnTriggerEnter(Collider other)
        {
            var spot = other.GetComponentInParent<NeoLifeFishingSpot>();
            if (spot != null) SetSpot(spot);
        }

        private void OnTriggerExit(Collider other)
        {
            var spot = other.GetComponentInParent<NeoLifeFishingSpot>();
            if (spot != null && spot == currentSpot && state == NeoLifeFishingState.Idle)
            {
                currentSpot = null;
                SetStatus("You left the fishing area.");
            }
        }

        public void SetSpot(NeoLifeFishingSpot spot)
        {
            if (state != NeoLifeFishingState.Idle) return;
            currentSpot = spot;
            if (spot != null) SetStatus("Fishing spot: " + spot.DisplayName);
        }

        public void Cast()
        {
            if (!CanCast) { SetStatus("Move to a fishing spot first."); return; }
            if (player != null && Vector3.Distance(player.position, currentSpot.transform.position) > maxFishingDistance)
            { SetStatus("You are too far from the water."); return; }

            hookedFish = currentSpot.RollFish();
            if (hookedFish == null) { SetStatus("No fish are available here."); return; }
            reelTaps = 0;
            state = NeoLifeFishingState.WaitingForBite;
            SetStatus("Line cast. Wait for a bite...");
            fishingRoutine = StartCoroutine(WaitForBite());
        }

        private IEnumerator WaitForBite()
        {
            yield return new WaitForSeconds(currentSpot.RollBiteDelay());
            state = NeoLifeFishingState.BiteReady;
            SetStatus("BITE! Tap REEL quickly!");
            yield return new WaitForSeconds(currentSpot.ReelWindow);
            if (state == NeoLifeFishingState.BiteReady) Fail("The fish got away. Try again!");
            fishingRoutine = null;
        }

        public void ReelTap()
        {
            if (state != NeoLifeFishingState.BiteReady) return;
            reelTaps++;
            if (reelTaps >= tapsRequired) CatchFish();
            else SetStatus("Reel! " + reelTaps + "/" + tapsRequired);
        }

        private void CatchFish()
        {
            if (fishingRoutine != null) StopCoroutine(fishingRoutine);
            fishingRoutine = null;
            hookedSize = hookedFish.RollSize();
            state = NeoLifeFishingState.Caught;
            aquarium?.AddCatch(hookedFish, hookedSize);
            onFishCaught?.Invoke(hookedFish.FishId, hookedSize, hookedFish.CoinValue);
            SetStatus("Caught " + hookedFish.DisplayName + " (" + hookedSize.ToString("0.00") + " m)!");
            hookedFish = null;
            state = NeoLifeFishingState.Idle;
        }

        public void CancelFishing()
        {
            if (fishingRoutine != null) StopCoroutine(fishingRoutine);
            fishingRoutine = null;
            hookedFish = null;
            reelTaps = 0;
            state = NeoLifeFishingState.Idle;
            SetStatus("Fishing cancelled.");
        }

        private void Fail(string message)
        {
            if (fishingRoutine != null) StopCoroutine(fishingRoutine);
            fishingRoutine = null;
            hookedFish = null;
            state = NeoLifeFishingState.Failed;
            SetStatus(message);
            state = NeoLifeFishingState.Idle;
        }

        private void SetStatus(string message) => onStatusChanged?.Invoke(message);

        private void OnDisable()
        {
            if (fishingRoutine != null) StopCoroutine(fishingRoutine);
            fishingRoutine = null;
        }
    }
}
