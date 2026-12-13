using UnityEngine;

namespace NeoLife.World
{
    public enum NeoLifeWildlifeBehaviour { Wander, Flee }

    public sealed class NeoLifeWildlifeAI : MonoBehaviour
    {
        [SerializeField] private NeoLifeWildlifeBehaviour behaviour = NeoLifeWildlifeBehaviour.Wander;
        [SerializeField] private Transform habitatCenter;
        [SerializeField] private Transform player;
        [SerializeField, Min(0.1f)] private float habitatRadius = 12f;
        [SerializeField, Min(0.1f)] private float moveSpeed = 1.8f;
        [SerializeField, Min(0.1f)] private float fleeSpeed = 4f;
        [SerializeField, Min(0.1f)] private float fleeDistance = 5f;
        [SerializeField, Min(0.1f)] private float turnSpeed = 4f;
        [SerializeField, Min(0.1f)] private float arriveDistance = 0.6f;
        [SerializeField, Min(0f)] private float idleMin = 1f;
        [SerializeField, Min(0f)] private float idleMax = 3f;

        private Vector3 destination;
        private float idleUntil;

        private void Start()
        {
            if (habitatCenter == null) habitatCenter = transform;
            if (player == null)
            {
                var playerObject = GameObject.FindGameObjectWithTag("Player");
                if (playerObject != null) player = playerObject.transform;
            }
            ChooseDestination();
        }

        private void Update()
        {
            Vector3 current = transform.position;
            if (behaviour == NeoLifeWildlifeBehaviour.Flee && player != null &&
                Vector3.Distance(current, player.position) <= fleeDistance)
            {
                Vector3 away = current - player.position;
                away.y = 0f;
                if (away.sqrMagnitude > 0.01f)
                    destination = current + away.normalized * habitatRadius;
                idleUntil = 0f;
            }
            else if (Time.time >= idleUntil && Vector3.Distance(current, destination) <= arriveDistance)
            {
                idleUntil = Time.time + Random.Range(idleMin, Mathf.Max(idleMin, idleMax));
                ChooseDestination();
            }

            if (Time.time < idleUntil) return;
            Vector3 delta = destination - current;
            delta.y = 0f;
            if (delta.sqrMagnitude < 0.001f) return;

            Quaternion look = Quaternion.LookRotation(delta.normalized, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, look, turnSpeed * Time.deltaTime);
            float speed = behaviour == NeoLifeWildlifeBehaviour.Flee && player != null &&
                          Vector3.Distance(current, player.position) <= fleeDistance ? fleeSpeed : moveSpeed;
            transform.position += transform.forward * speed * Time.deltaTime;
        }

        private void ChooseDestination()
        {
            Vector3 center = habitatCenter != null ? habitatCenter.position : transform.position;
            Vector2 offset = Random.insideUnitCircle * habitatRadius;
            destination = center + new Vector3(offset.x, 0f, offset.y);
        }

        private void OnDrawGizmosSelected()
        {
            Vector3 center = habitatCenter != null ? habitatCenter.position : transform.position;
            Gizmos.DrawWireSphere(center, habitatRadius);
        }
    }
}
