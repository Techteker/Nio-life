using UnityEngine;

namespace NeoLife.World
{
    public sealed class NeoLifeSeaCreatureSwimAI : MonoBehaviour
    {
        [SerializeField] private Transform swimCenter;
        [SerializeField, Min(0.1f)] private float swimRadius = 8f;
        [SerializeField, Min(0.1f)] private float swimSpeed = 1.5f;
        [SerializeField, Min(0f)] private float turnSpeed = 3f;
        [SerializeField, Min(0.1f)] private float reachDistance = 0.5f;
        [SerializeField, Min(0f)] private float idleMin = 0.5f;
        [SerializeField, Min(0f)] private float idleMax = 2f;

        private Vector3 target;
        private float idleUntil;

        private void Start()
        {
            if (swimCenter == null) swimCenter = transform.parent != null ? transform.parent : transform;
            PickTarget();
        }

        private void Update()
        {
            if (Time.time < idleUntil) return;
            Vector3 delta = target - transform.position;
            if (delta.magnitude <= reachDistance)
            {
                idleUntil = Time.time + Random.Range(idleMin, Mathf.Max(idleMin, idleMax));
                PickTarget();
                return;
            }

            Vector3 direction = delta.normalized;
            if (direction.sqrMagnitude > 0.001f)
            {
                Quaternion look = Quaternion.LookRotation(direction, Vector3.up);
                transform.rotation = Quaternion.Slerp(transform.rotation, look, turnSpeed * Time.deltaTime);
            }
            transform.position = Vector3.MoveTowards(transform.position, target, swimSpeed * Time.deltaTime);
        }

        private void PickTarget()
        {
            Vector3 center = swimCenter != null ? swimCenter.position : transform.position;
            target = center + Random.insideUnitSphere * swimRadius;
        }

        private void OnDrawGizmosSelected()
        {
            Vector3 center = swimCenter != null ? swimCenter.position : transform.position;
            Gizmos.DrawWireSphere(center, swimRadius);
        }
    }
}
