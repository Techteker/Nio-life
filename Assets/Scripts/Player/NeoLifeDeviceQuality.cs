using UnityEngine;

namespace NeoLife.Player
{
    // Conservative Android starting defaults. Tune after profiling on target devices.
    public class NeoLifeDeviceQuality : MonoBehaviour
    {
        [Range(20, 60)] public int targetFrameRate = 30;
        [Range(0, 2)] public int qualityLevel = 1;

        private void Awake()
        {
            Application.targetFrameRate = targetFrameRate;
            QualitySettings.vSyncCount = 0;
            QualitySettings.SetQualityLevel(Mathf.Clamp(qualityLevel, 0, QualitySettings.names.Length - 1), true);
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
        }
    }
}
