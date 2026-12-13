using UnityEngine;

namespace NeoLife.Vehicles
{
    /// <summary>Runtime vehicle camera with third-person, hood and overhead views.</summary>
    public sealed class NeoLifeVehicleCameraController : MonoBehaviour
    {
        public enum ViewMode { Chase, Hood, Overhead }

        [SerializeField] private Transform cameraTransform;
        [SerializeField] private Vector3 chaseOffset = new Vector3(0f, 4.2f, -7.5f);
        [SerializeField] private Vector3 hoodOffset = new Vector3(0f, 1.65f, 0.65f);
        [SerializeField] private Vector3 overheadOffset = new Vector3(0f, 11f, -2f);
        [SerializeField] private float lookHeight = 1.1f;
        [SerializeField] private float followSharpness = 8f;
        [SerializeField] private float rotationSharpness = 10f;
        [SerializeField] private float collisionRadius = 0.22f;
        [SerializeField] private LayerMask obstructionMask = ~0;

        private Transform target;
        private ViewMode viewMode;
        private bool driving;

        public ViewMode CurrentView => viewMode;

        private void Awake()
        {
            if (cameraTransform == null) cameraTransform = transform;
        }

        private void LateUpdate()
        {
            if (!driving || target == null || cameraTransform == null) return;

            Vector3 focus = target.position + Vector3.up * lookHeight;
            Vector3 localOffset = viewMode == ViewMode.Hood ? hoodOffset :
                viewMode == ViewMode.Overhead ? overheadOffset : chaseOffset;
            Vector3 desired = target.TransformPoint(localOffset);
            if (viewMode != ViewMode.Hood)
                desired = ResolveObstruction(focus, desired);

            float positionBlend = 1f - Mathf.Exp(-followSharpness * Time.deltaTime);
            float rotationBlend = 1f - Mathf.Exp(-rotationSharpness * Time.deltaTime);
            cameraTransform.position = Vector3.Lerp(cameraTransform.position, desired, positionBlend);

            Vector3 direction = focus - cameraTransform.position;
            if (direction.sqrMagnitude > 0.001f)
            {
                Quaternion look = Quaternion.LookRotation(direction.normalized, Vector3.up);
                cameraTransform.rotation = Quaternion.Slerp(cameraTransform.rotation, look, rotationBlend);
            }
        }

        private Vector3 ResolveObstruction(Vector3 from, Vector3 to)
        {
            Vector3 direction = to - from;
            float distance = direction.magnitude;
            if (distance < 0.01f) return to;

            RaycastHit[] hits = Physics.SphereCastAll(from, collisionRadius, direction.normalized,
                distance, obstructionMask, QueryTriggerInteraction.Ignore);
            float nearest = distance;
            foreach (var hit in hits)
            {
                if (hit.collider == null || hit.collider.transform == target ||
                    hit.collider.transform.IsChildOf(target)) continue;
                nearest = Mathf.Min(nearest, hit.distance - collisionRadius);
            }
            return from + direction.normalized * Mathf.Max(0.35f, nearest);
        }

        public void EnterVehicle(Transform vehicle)
        {
            if (vehicle == null) return;
            target = vehicle;
            viewMode = ViewMode.Chase;
            driving = true;
        }

        public void ExitVehicle(Transform player)
        {
            driving = false;
            target = player;
        }

        public void CycleView()
        {
            viewMode = (ViewMode)(((int)viewMode + 1) % 3);
        }

        public void SetView(ViewMode mode) => viewMode = mode;
    }
}