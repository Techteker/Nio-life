using System;
using UnityEngine;
using UnityEngine.Events;

namespace NeoLife.Combat
{
    [Serializable] public sealed class FloatValueEvent : UnityEvent<float> { }

    public sealed class NeoLifeCombatVitals : MonoBehaviour, NeoLifeDamageable
    {
        [SerializeField, Min(1f)] private float maxHealth = 100f;
        [SerializeField, Min(0f)] private float maxStamina = 100f;
        [SerializeField, Min(0f)] private float staminaRecoveryPerSecond = 12f;
        [SerializeField] private FloatValueEvent onHealthChanged = new FloatValueEvent();
        [SerializeField] private FloatValueEvent onStaminaChanged = new FloatValueEvent();
        [SerializeField] private UnityEvent onDefeated = new UnityEvent();

        private float health;
        private float stamina;
        private bool defeated;
        private float defenceMultiplier = 1f;
        private float baseMaxHealth;
        private float maxHealthMultiplier = 1f;

        public float Health01 => maxHealth <= 0f ? 0f : health / maxHealth;
        public float Stamina01 => maxStamina <= 0f ? 0f : stamina / maxStamina;
        public bool IsDefeated => defeated;
        public float CurrentHealth => health;
        public float CurrentStamina => stamina;

        private void Awake()
        {
            baseMaxHealth = maxHealth;
            health = maxHealth;
            stamina = maxStamina;
            Publish();
        }

        private void Update()
        {
            if (defeated || stamina >= maxStamina) return;
            stamina = Mathf.MoveTowards(stamina, maxStamina, staminaRecoveryPerSecond * Time.deltaTime);
            onStaminaChanged?.Invoke(Stamina01);
        }

        public bool SpendStamina(float amount)
        {
            if (defeated || amount < 0f || stamina < amount) return false;
            stamina -= amount;
            onStaminaChanged?.Invoke(Stamina01);
            return true;
        }

        public void ReceiveDamage(float amount, GameObject source)
        {
            if (defeated || amount <= 0f) return;
            health = Mathf.Max(0f, health - amount / Mathf.Max(1f, defenceMultiplier));
            onHealthChanged?.Invoke(Health01);
            if (health <= 0f)
            {
                defeated = true;
                onDefeated?.Invoke();
            }
        }

        public void SetDefenceMultiplier(float value) => defenceMultiplier = Mathf.Clamp(value, 1f, 5f);

        public void SetMaxHealthMultiplier(float value)
        {
            float fraction = maxHealth > 0f ? health / maxHealth : 1f;
            maxHealthMultiplier = Mathf.Clamp(value, 1f, 5f);
            maxHealth = baseMaxHealth * maxHealthMultiplier;
            health = Mathf.Clamp(maxHealth * fraction, 0f, maxHealth);
            onHealthChanged?.Invoke(Health01);
        }

        public void RestoreHealth(float amount)
        {
            if (defeated || amount <= 0f) return;
            health = Mathf.Min(maxHealth, health + amount);
            onHealthChanged?.Invoke(Health01);
        }

        public void RestoreStamina(float amount)
        {
            if (defeated || amount <= 0f) return;
            stamina = Mathf.Min(maxStamina, stamina + amount);
            onStaminaChanged?.Invoke(Stamina01);
        }

        public void Revive(float healthFraction = 1f)
        {
            defeated = false;
            health = maxHealth * Mathf.Clamp01(healthFraction);
            stamina = maxStamina;
            Publish();
        }

        private void Publish()
        {
            onHealthChanged?.Invoke(Health01);
            onStaminaChanged?.Invoke(Stamina01);
        }
    }
}
