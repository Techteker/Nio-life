using UnityEngine;
using NeoLife.Player;

namespace NeoLife.World
{
    [RequireComponent(typeof(Collider))]
    public sealed class NeoLifeUnderwaterZone : MonoBehaviour
    {
        [SerializeField] private Transform waterSurface;
        [SerializeField] private float surfaceHeightOffset;
        [SerializeField] private bool useThisTransformY = true;

        private void Reset() => GetComponent<Collider>().isTrigger = true;

        private float SurfaceY
        {
            get
            {
                float y = waterSurface != null ? waterSurface.position.y :
                    (useThisTransformY ? transform.position.y : 0f);
                return y + surfaceHeightOffset;
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            var swimmer = other.GetComponentInParent<NeoLifeUnderwaterController>();
            if (swimmer != null) swimmer.EnterWater(SurfaceY);
        }

        private void OnTriggerExit(Collider other)
        {
            var swimmer = other.GetComponentInParent<NeoLifeUnderwaterController>();
            if (swimmer != null) swimmer.ExitWater();
        }
    }
}
