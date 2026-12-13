using UnityEngine;

namespace NeoLife.Combat
{
    [RequireComponent(typeof(Collider), typeof(Rigidbody))]
    public sealed class NeoLifeMagicProjectile : MonoBehaviour
    {
        [SerializeField, Min(0.1f)] private float speed = 16f;
        [SerializeField, Min(0.1f)] private float lifetime = 4f;
        [SerializeField, Min(0f)] private float damage = 24f;
        private GameObject owner;
        private Vector3 direction;

        private void Awake()
        {
            var body = GetComponent<Rigidbody>();
            body.isKinematic = true;
            body.useGravity = false;
        }

        public void Launch(GameObject source, Vector3 travelDirection, float damageAmount)
        {
            owner = source;
            direction = travelDirection.sqrMagnitude > 0.001f ? travelDirection.normalized : transform.forward;
            damage = Mathf.Max(0f, damageAmount);
            Destroy(gameObject, lifetime);
        }

        private void Update()
        {
            transform.position += direction * (speed * Time.deltaTime);
            if (direction.sqrMagnitude > 0.001f)
                transform.rotation = Quaternion.LookRotation(direction, Vector3.up);
        }

        private void OnTriggerEnter(Collider other)
        {
            if (owner != null && other.transform.root == owner.transform.root) return;
            var behaviours = other.GetComponentsInParent<MonoBehaviour>();
            for (int i = 0; i < behaviours.Length; i++)
            {
                if (behaviours[i] is NeoLifeDamageable target)
                {
                    target.ReceiveDamage(damage, owner);
                    Destroy(gameObject);
                    return;
                }
            }
            if (!other.isTrigger) Destroy(gameObject);
        }
    }
}
