using UnityEngine;
using UnityEngine.Events;

namespace NeoLife.Combat
{
    public sealed class NeoLifeEnemyAI : MonoBehaviour, NeoLifeDamageable
    {
        [SerializeField] private Transform target;
        [SerializeField] private NeoLifeCombatVitals targetVitals;
        [SerializeField, Min(1f)] private float health = 60f;
        [SerializeField, Min(0.1f)] private float detectionRange = 10f;
        [SerializeField, Min(0.1f)] private float attackRange = 1.7f;
        [SerializeField, Min(0.1f)] private float moveSpeed = 2.2f;
        [SerializeField, Min(0f)] private float attackDamage = 8f;
        [SerializeField, Min(0.1f)] private float attackInterval = 1.5f;
        [SerializeField, Min(0f)] private float turnSpeed = 5f;
        [SerializeField] private UnityEvent onEnemyDefeated = new UnityEvent();

        private float nextAttackTime;
        private bool dead;
        private NeoLifeStealthState targetStealth;

        private void Awake()
        {
            if (target == null)
            {
                var player = GameObject.FindGameObjectWithTag("Player");
                if (player != null) target = player.transform;
            }
            if (target != null && targetVitals == null)
                targetVitals = target.GetComponentInParent<NeoLifeCombatVitals>();
            if (target != null) targetStealth = target.GetComponentInParent<NeoLifeStealthState>();
        }

        private void Update()
        {
            if (dead || target == null) return;
            Vector3 delta = target.position - transform.position;
            delta.y = 0f;
            float distance = delta.magnitude;
            float effectiveDetection = detectionRange * (targetStealth != null ? targetStealth.DetectionMultiplier : 1f);
            if (distance > effectiveDetection) return;

            if (delta.sqrMagnitude > 0.001f)
            {
                Quaternion look = Quaternion.LookRotation(delta.normalized, Vector3.up);
                transform.rotation = Quaternion.Slerp(transform.rotation, look, turnSpeed * Time.deltaTime);
            }

            if (distance > attackRange)
                transform.position += transform.forward * (moveSpeed * Time.deltaTime);
            else if (Time.time >= nextAttackTime)
            {
                nextAttackTime = Time.time + attackInterval;
                if (targetVitals != null) targetVitals.ReceiveDamage(attackDamage, gameObject);
            }
        }

        public void ReceiveDamage(float amount, GameObject source)
        {
            if (dead || amount <= 0f) return;
            health = Mathf.Max(0f, health - amount);
            if (health <= 0f)
            {
                dead = true;
                onEnemyDefeated?.Invoke();
            }
        }
    }
}
