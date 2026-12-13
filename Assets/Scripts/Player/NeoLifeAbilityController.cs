using UnityEngine;
using UnityEngine.Events;
using NeoLife.Combat;
using NeoLife.Progression;

namespace NeoLife.Player
{
    public sealed class NeoLifeAbilityController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private NeoLifeThirdPersonController playerController;
        [SerializeField] private NeoLifeCombatVitals vitals;
        [SerializeField] private NeoLifeUnderwaterController underwaterController;
        [SerializeField] private NeoLifeStealthState stealthState;
        [SerializeField] private NeoLifePlayerProgression progression;
        [Header("Optional skill gates — leave blank to keep an ability unlocked")]
        [SerializeField] private string humanMagicSkillId;
        [SerializeField] private string dragonBoostSkillId;
        [SerializeField] private string snakeStealthSkillId;
        [SerializeField] private string dodgeSkillId;
        [SerializeField] private string underwaterAttackSkillId;
        [SerializeField] private Transform abilityOrigin;
        [SerializeField] private GameObject humanMagicProjectilePrefab;

        [Header("Ability tuning")]
        [SerializeField, Min(0f)] private float abilityStaminaCost = 15f;
        [SerializeField, Min(0.1f)] private float humanMagicCooldown = 2f;
        [SerializeField, Min(0.1f)] private float dragonBoostCooldown = 5f;
        [SerializeField, Min(0.1f)] private float dragonBoostDuration = 1.8f;
        [SerializeField, Range(1f, 3f)] private float dragonBoostMultiplier = 1.8f;
        [SerializeField, Min(0.1f)] private float snakeStealthCooldown = 8f;
        [SerializeField, Min(0.1f)] private float snakeStealthDuration = 4f;
        [SerializeField, Min(0.1f)] private float dodgeCooldown = 1.2f;
        [SerializeField, Min(0.1f)] private float dodgeDuration = 0.28f;
        [SerializeField, Min(0f)] private float dodgeSpeed = 9f;
        [SerializeField, Min(0.1f)] private float underwaterAttackCooldown = 1.5f;
        [SerializeField, Min(0.1f)] private float underwaterAttackRange = 2.5f;
        [SerializeField, Min(0f)] private float underwaterAttackDamage = 16f;
        [SerializeField] private LayerMask underwaterTargetLayers = ~0;

        [Header("Events")]
        [SerializeField] private UnityEvent<string> onAbilityStatus = new UnityEvent<string>();
        [SerializeField] private UnityEvent<float> onCooldownProgress = new UnityEvent<float>();

        private CharacterController characterController;
        private Renderer[] playerRenderers;
        private bool[] rendererStates;
        private float magicReadyAt, boostReadyAt, stealthReadyAt, dodgeReadyAt, swimAttackReadyAt;
        private float boostEndsAt, stealthEndsAt, dodgeEndsAt;
        private Vector3 dodgeDirection;
        private readonly Collider[] overlapResults = new Collider[24];

        private void Awake()
        {
            if (playerController == null) playerController = GetComponent<NeoLifeThirdPersonController>();
            if (vitals == null) vitals = GetComponent<NeoLifeCombatVitals>();
            if (underwaterController == null) underwaterController = GetComponent<NeoLifeUnderwaterController>();
            if (stealthState == null) stealthState = GetComponent<NeoLifeStealthState>();
            if (progression == null) progression = GetComponent<NeoLifePlayerProgression>();
            characterController = GetComponent<CharacterController>();
            if (abilityOrigin == null) abilityOrigin = transform;
            playerRenderers = GetComponentsInChildren<Renderer>(true);
            rendererStates = new bool[playerRenderers.Length];
        }

        private void Update()
        {
            if (boostEndsAt > 0f && Time.time >= boostEndsAt)
            {
                boostEndsAt = 0f;
                if (playerController != null) playerController.SetAbilitySpeedMultiplier(1f);
                onAbilityStatus?.Invoke("Dragon boost ended.");
            }

            if (stealthEndsAt > 0f && Time.time >= stealthEndsAt)
                SetStealth(false);

            if (dodgeEndsAt > 0f)
            {
                if (Time.time >= dodgeEndsAt) dodgeEndsAt = 0f;
                else if (characterController != null && characterController.enabled)
                    characterController.Move(dodgeDirection * (dodgeSpeed * Time.deltaTime));
            }
        }

        public void HumanMagic()
        {
            if (!CanUse(NeoLifeForm.Human, magicReadyAt, "Human magic", humanMagicSkillId) || humanMagicProjectilePrefab == null) return;
            if (!SpendAbilityCost()) return;
            Vector3 direction = abilityOrigin.forward;
            var projectile = Instantiate(humanMagicProjectilePrefab, abilityOrigin.position + direction * 0.6f, Quaternion.LookRotation(direction));
            var magic = projectile.GetComponent<NeoLifeMagicProjectile>();
            if (magic == null)
            {
                Debug.LogWarning("NEO LIFE: Magic projectile prefab needs NeoLifeMagicProjectile.", projectile);
                Destroy(projectile);
                return;
            }
            magic.Launch(gameObject, direction, 24f);
            magicReadyAt = Time.time + humanMagicCooldown;
            onAbilityStatus?.Invoke("Magic cast!");
        }

        public void DragonBoost()
        {
            if (!CanUse(NeoLifeForm.Dragon, boostReadyAt, "Dragon boost", dragonBoostSkillId) || !SpendAbilityCost()) return;
            boostReadyAt = Time.time + dragonBoostCooldown;
            boostEndsAt = Time.time + dragonBoostDuration;
            if (playerController != null) playerController.SetAbilitySpeedMultiplier(dragonBoostMultiplier);
            onAbilityStatus?.Invoke("Dragon boost active!");
        }

        public void SnakeStealth()
        {
            if (!CanUse(NeoLifeForm.Snake, stealthReadyAt, "Snake stealth", snakeStealthSkillId) || !SpendAbilityCost()) return;
            stealthReadyAt = Time.time + snakeStealthCooldown;
            stealthEndsAt = Time.time + snakeStealthDuration;
            SetStealth(true);
        }

        private void SetStealth(bool active)
        {
            if (stealthState != null) stealthState.SetStealthed(active);
            for (int i = 0; i < playerRenderers.Length; i++)
            {
                if (playerRenderers[i] == null) continue;
                if (active)
                {
                    rendererStates[i] = playerRenderers[i].enabled;
                    playerRenderers[i].enabled = false;
                }
                else playerRenderers[i].enabled = rendererStates[i];
            }
            if (!active) stealthEndsAt = 0f;
            onAbilityStatus?.Invoke(active ? "Snake stealth active!" : "Stealth ended.");
        }

        public void Dodge()
        {
            if (Time.time < dodgeReadyAt || characterController == null || !characterController.enabled) return;
            if (!HasRequiredSkill(dodgeSkillId, "Dodge")) return;
            if (!SpendAbilityCost()) return;
            Vector2 move = NeoLifeMobileInput.Move;
            Vector3 direction = transform.forward * move.y + transform.right * move.x;
            if (direction.sqrMagnitude < 0.01f) direction = transform.forward;
            dodgeDirection = direction.normalized;
            dodgeReadyAt = Time.time + dodgeCooldown;
            dodgeEndsAt = Time.time + dodgeDuration;
            onAbilityStatus?.Invoke("Dodge!");
        }

        public void UnderwaterAttack()
        {
            if (underwaterController == null || !underwaterController.IsUnderwater)
            {
                onAbilityStatus?.Invoke("Underwater attack is only available underwater.");
                return;
            }
            if (Time.time < swimAttackReadyAt || !HasRequiredSkill(underwaterAttackSkillId, "Underwater attack") || !SpendAbilityCost()) return;
            swimAttackReadyAt = Time.time + underwaterAttackCooldown;
            int count = Physics.OverlapSphereNonAlloc(abilityOrigin.position, underwaterAttackRange, overlapResults, underwaterTargetLayers, QueryTriggerInteraction.Ignore);
            bool hit = false;
            for (int i = 0; i < count; i++)
            {
                Collider col = overlapResults[i];
                if (col == null || col.transform.root == transform.root) continue;
                var behaviours = col.GetComponentsInParent<MonoBehaviour>();
                for (int b = 0; b < behaviours.Length; b++)
                {
                    if (behaviours[b] is NeoLifeDamageable damageable)
                    {
                        damageable.ReceiveDamage(underwaterAttackDamage, gameObject);
                        hit = true;
                        break;
                    }
                }
                overlapResults[i] = null;
            }
            onAbilityStatus?.Invoke(hit ? "Underwater strike hit!" : "Underwater strike missed.");
        }

        private bool CanUse(NeoLifeForm requiredForm, float readyAt, string label, string requiredSkill)
        {
            if (playerController == null || playerController.CurrentForm != requiredForm)
            {
                onAbilityStatus?.Invoke(label + " requires " + requiredForm + " form.");
                return false;
            }
            if (!HasRequiredSkill(requiredSkill, label)) return false;
            if (Time.time < readyAt)
            {
                onAbilityStatus?.Invoke(label + " is cooling down.");
                return false;
            }
            return true;
        }

        private bool HasRequiredSkill(string skillId, string label)
        {
            if (string.IsNullOrWhiteSpace(skillId)) return true;
            if (progression != null && progression.HasSkill(skillId)) return true;
            onAbilityStatus?.Invoke(label + " skill is locked. Unlock it in the skill tree.");
            return false;
        }

        private bool SpendAbilityCost()
        {
            if (vitals == null || vitals.SpendStamina(abilityStaminaCost)) return true;
            onAbilityStatus?.Invoke("Not enough stamina.");
            return false;
        }

        public float GetCooldown01(string ability)
        {
            float ready = ability switch
            {
                "magic" => magicReadyAt,
                "boost" => boostReadyAt,
                "stealth" => stealthReadyAt,
                "dodge" => dodgeReadyAt,
                "underwater" => swimAttackReadyAt,
                _ => 0f
            };
            float duration = ability switch
            {
                "magic" => humanMagicCooldown,
                "boost" => dragonBoostCooldown,
                "stealth" => snakeStealthCooldown,
                "dodge" => dodgeCooldown,
                "underwater" => underwaterAttackCooldown,
                _ => 1f
            };
            float remaining = Mathf.Max(0f, ready - Time.time);
            float progress = 1f - Mathf.Clamp01(remaining / duration);
            onCooldownProgress?.Invoke(progress);
            return progress;
        }

        private void OnDisable()
        {
            if (playerController != null) playerController.SetAbilitySpeedMultiplier(1f);
            if (stealthEndsAt > 0f) SetStealth(false);
            boostEndsAt = 0f;
            dodgeEndsAt = 0f;
        }
    }
}
