using System.Collections;
using UnityEngine;

namespace NeoLife.Backend
{
    // Periodically saves authenticated world state and requests a save when the app is backgrounded.
    // Attach beside NeoLifeWorldStateBridge and assign the bridge in the Inspector.
    public sealed class NeoLifeWorldStateAutoSave : MonoBehaviour
    {
        [SerializeField] private NeoLifeWorldStateBridge worldStateBridge;
        [SerializeField, Min(15f)] private float saveIntervalSeconds = 60f;

        private Coroutine saveLoop;
        private bool saveInProgress;

        private void Awake()
        {
            if (worldStateBridge == null)
                worldStateBridge = GetComponent<NeoLifeWorldStateBridge>();
        }

        private void OnEnable()
        {
            saveLoop = StartCoroutine(AutoSaveLoop());
        }

        private void OnDisable()
        {
            if (saveLoop != null) StopCoroutine(saveLoop);
            saveLoop = null;
        }

        private IEnumerator AutoSaveLoop()
        {
            var wait = new WaitForSecondsRealtime(Mathf.Max(15f, saveIntervalSeconds));
            while (true)
            {
                yield return wait;
                RequestSave("periodic autosave");
            }
        }

        private void OnApplicationPause(bool paused)
        {
            if (paused) RequestSave("app pause");
        }

        private void OnApplicationFocus(bool hasFocus)
        {
            if (!hasFocus) RequestSave("app focus lost");
        }

        private void RequestSave(string reason)
        {
            if (worldStateBridge == null || saveInProgress) return;

            saveInProgress = true;
            worldStateBridge.SaveCurrentState(
                () =>
                {
                    saveInProgress = false;
                    Debug.Log("NEO LIFE " + reason + " completed.");
                },
                error =>
                {
                    saveInProgress = false;
                    Debug.LogWarning("NEO LIFE " + reason + " failed: " + error);
                }
            );
        }
    }
}