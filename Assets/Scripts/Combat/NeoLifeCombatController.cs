using UnityEngine;
using UnityEngine.Events;
using NeoLife.Player;

namespace NeoLife.Combat
{
    public sealed class NeoLifeCombatController : MonoBehaviour
    {
        [SerializeField] private NeoLifeThirdPersonController playerController;
        [SerializeField] private NeoLifeCombatVitals vitals;
        [SerializeField] private Transform attackOrigin;
        [SerializeField] private LayerMask targetLayers = ~0;
        [SerializeField, Min(0.1f)] private float humanRange = 5f;
        [SerializeField, Min(0.1f)] private float snakeRange = 1.6f;
        [SerializeField, Min(0.1f)] private float dragonRange = 4f;
        [SerializeField, Min(0f)] private float humanDamage = 18f;
        [SerializeField, Min(0f)] private float snakeDamage = 28f;
        [SerializeField, Min(0f)] private float dragonDamage = 35f;
        [SerializeField, Min(0f)] private float attackCooldown = 0.8f;
        [SerializeField, Min(0f)] private float staminaCost = 12f;
        [SerializeField, Min(0f)] private float forwardAngle = 100f;
        [SerializeField] private UnityEvent onAttack = new UnityEvent();
        [SerializeField] private UnityEvent<string> onAttackResult = new UnityEvent<string>();

        private float nextAttackTime;
        private float strengthMultiplier = 1f;
        private readonly Collider[] hits = new Collider[24];

        private void Awake()
        {
            if (playerController == null) playerController = GetComponentInParent<NeoLifeThirdPersonController>();
            if (vitals == null) vitals = GetComponentInParent<NeoLifeCombatVitals>();
            if (attackOrigin == null) attackOrigin = transform;
        }

        public void Attack()
        {
            if (Time.time < nextAttackTime || playerController == null || vitals == null) return;
            if (!vitals.SpendStamina(staminaCost))
            {
                onAttackResult?.Invoke("Not enough stamina.");
                return;
            }

            nextAttackTime = Time.time + attackCooldown;
            float range, damage;
            switch (playerController.CurrentForm)
            {
                case NeoLifeForm.Snake: range = snakeRange; damage = snakeDamage; break;
                case NeoLifeForm.Dragon: range = dragonRange; damage = dragonDamage; break;
                default: range = humanRange; damage = humanDamage; break;
            }

            damage *= strengthMultiplier;
            int count = Physics.OverlapSphereNonAlloc(attackOrigin.position, range, hits, targetLayers, QueryTriggerInteraction.Ignore);
            bool hitAny = false;
            for (int i = 0; i < count; i++)
            {
                Collider hit = hits[i];
                if (hit == null || hit.transform.root == transform.root) continue;
                Vector3 direction = hit.bounds.center - attackOrigin.position;
                if (direction.sqrMagnitude > 0.01f && Vector3.Angle(transform.forward, direction) > forwardAngle * 0.5f) continue;

                NeoLifeDamageable damageable = null;
                var behaviours = hit.GetComponentsInParent<MonoBehaviour>();
                for (int b = 0; b < behaviours.Length; b++)
                {
                    if (behaviours[b] is NeoLifeDamageable candidate)
                    {
                        damageable = candidate;
                        break;
                    }
                }
                if (damageable == null) continue;
                damageable.ReceiveDamage(damage, gameObject);
                hitAny = true;
            }

            for (int i = 0; i < count; i++) hits[i] = null;
            onAttack?.Invoke();
            onAttackResult?.Invoke(hitAny ? "Attack hit!" : "Attack missed.");
        }

        public void SetStrengthMultiplier(float value) => strengthMultiplier = Mathf.Clamp(value, 1f, 5f);

        private void OnDrawGizmosSelected()
        {
            float range = snakeRange;
            var controller = playerController != null ? playerController : GetComponentInParent<NeoLifeThirdPersonController>();
            if (controller != null)
                range = controller.CurrentForm == NeoLifeForm.Dragon ? dragonRange :
                    controller.CurrentForm == NeoLifeForm.Human ? humanRange : snakeRange;
            Gizmos.DrawWireSphere(attackOrigin != null ? attackOrigin.position : transform.position, range);
        }
    }
}
