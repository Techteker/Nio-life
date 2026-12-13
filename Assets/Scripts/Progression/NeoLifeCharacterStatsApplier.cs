using System;
using System.Collections.Generic;
using UnityEngine;
using NeoLife.Backend;
using NeoLife.Combat;
using NeoLife.Player;

namespace NeoLife.Progression
{
    public sealed class NeoLifeCharacterStatsApplier : MonoBehaviour
    {
        [SerializeField] private NeoLifePlayerProgression progression;
        [SerializeField] private NeoLifeInventoryClient inventoryClient;
        [SerializeField] private NeoLifeThirdPersonController movement;
        [SerializeField] private NeoLifeCombatController combat;
        [SerializeField] private NeoLifeCombatVitals vitals;
        [SerializeField] private List<NeoLifeEquipmentBonus> equipmentBonuses = new List<NeoLifeEquipmentBonus>();
        [SerializeField, Range(0f, 0.25f)] private float speedPerProgressionPoint = 0.05f;
        [SerializeField, Range(0f, 0.5f)] private float healthPerDefencePoint = 0.1f;

        private float equipmentStrength;
        private float equipmentSpeed;
        private float equipmentDefence;
        private float equipmentHealth;
        private bool loading;

        private void Awake()
        {
            if (progression == null) progression = GetComponent<NeoLifePlayerProgression>();
            if (movement == null) movement = GetComponent<NeoLifeThirdPersonController>();
            if (combat == null) combat = GetComponent<NeoLifeCombatController>();
            if (vitals == null) vitals = GetComponent<NeoLifeCombatVitals>();
        }

        private void OnEnable()
        {
            if (progression != null) progression.Changed += ApplyStats;
            ApplyStats();
            RefreshEquipment();
        }

        private void OnDisable()
        {
            if (progression != null) progression.Changed -= ApplyStats;
        }

        public void RefreshEquipment()
        {
            if (loading || inventoryClient == null) return;
            loading = true;
            inventoryClient.LoadCatalog(catalog =>
            {
                inventoryClient.LoadInventory(records =>
                {
                    equipmentStrength = equipmentSpeed = equipmentDefence = equipmentHealth = 0f;
                    if (records != null)
                    {
                        foreach (var record in records)
                        {
                            if (record == null || !record.equipped) continue;
                            var item = Array.Find(catalog, x => x != null && x.id == record.item_id);
                            if (item == null) continue;
                            var bonus = equipmentBonuses.Find(x => x != null && x.itemId == item.id);
                            if (bonus == null) continue;
                            equipmentStrength += bonus.strengthBonus;
                            equipmentSpeed += bonus.speedBonus;
                            equipmentDefence += bonus.defenceBonus;
                            equipmentHealth += bonus.maxHealthBonus;
                        }
                    }
                    loading = false;
                    ApplyStats();
                }, error => { loading = false; Debug.LogWarning("[NEO LIFE Stats] " + error); });
            }, error => { loading = false; Debug.LogWarning("[NEO LIFE Stats] " + error); });
        }

        public void ApplyStats()
        {
            if (progression == null) return;
            float strength = Mathf.Clamp(progression.Strength + equipmentStrength, 1f, 5f);
            float speed = Mathf.Clamp(1f + (progression.Speed - 1f) * speedPerProgressionPoint + equipmentSpeed, 0.5f, 2f);
            float defence = Mathf.Clamp(progression.Defence + equipmentDefence, 1f, 5f);
            if (combat != null) combat.SetStrengthMultiplier(strength);
            if (movement != null) movement.SetProgressionSpeedMultiplier(speed);
            if (vitals != null)
            {
                vitals.SetDefenceMultiplier(defence);
                vitals.SetMaxHealthMultiplier(1f + (progression.Defence - 1f) * healthPerDefencePoint + equipmentHealth);
            }
        }
    }
}
