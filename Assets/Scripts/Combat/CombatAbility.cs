using System.Collections.Generic;
using UnityEngine;

namespace HexaRealms.Combat
{
    /// <summary>
    /// Runtime executor for a unit ability defined by UnitAbilityData.
    /// Each UnitBase can own multiple CombatAbility instances (one per ability slot).
    /// </summary>
    public class CombatAbility
    {
        public Data.ScriptableObjects.UnitAbilityData Data { get; }
        private int shotsRemaining;

        public CombatAbility(Data.ScriptableObjects.UnitAbilityData data)
        {
            Data = data;
        }

        // ── Entry Points (called by BattleManager / TurnManager) ─────────────
        public void OnUnitAttacks(Units.UnitBase attacker, Units.UnitBase target, int rawDamage)
        {
            if (Data.Trigger != Data.ScriptableObjects.AbilityTrigger.OnAttack) return;
            if (!ProcCheck()) return;
            Execute(attacker, target, rawDamage);
        }

        public void OnUnitDefends(Units.UnitBase defender, Units.UnitBase attacker, int rawDamage)
        {
            if (Data.Trigger != Data.ScriptableObjects.AbilityTrigger.OnDefend) return;
            if (!ProcCheck()) return;
            Execute(defender, attacker, rawDamage);
        }

        public void OnTurnStart(Units.UnitBase owner)
        {
            if (Data.Trigger != Data.ScriptableObjects.AbilityTrigger.OnTurnStart) return;
            Execute(owner, null, 0);
        }

        public void OnDeath(Units.UnitBase owner)
        {
            if (Data.Trigger != Data.ScriptableObjects.AbilityTrigger.OnDeath) return;
            Execute(owner, null, 0);
        }

        // ── Core Execute ─────────────────────────────────────────────────────
        private void Execute(Units.UnitBase source, Units.UnitBase primaryTarget, int contextDamage)
        {
            // Instant kill
            if (Data.KillsInstantly && primaryTarget != null && primaryTarget.IsAlive)
            {
                primaryTarget.TakeDamage(primaryTarget.Stats.TotalCurrentHp, Units.Races.DamageType.Pure, ignoreDefence: true);
                return;
            }

            // Status effect application
            if (Data.DurationTurns > 0 && primaryTarget != null)
            {
                var effectType = DetermineEffectType();
                if (effectType.HasValue)
                    primaryTarget.AddEffect(new StatusEffect(effectType.Value, Data.DurationTurns, Data.EffectValue, source));
            }

            // Direct damage
            if (Data.EffectValue > 0 && primaryTarget != null && Data.DurationTurns == 0)
            {
                primaryTarget.TakeDamage(Data.EffectValue * source.Stats.Count, Units.Races.DamageType.Magical, Data.IgnoresDefence);
            }

            // Self heal (e.g. Кривавий Жнець — lifesteal)
            if (Data.EffectMultiplier > 0 && Data.EffectMultiplier < 1 && contextDamage > 0)
            {
                int healAmount = Mathf.RoundToInt(contextDamage * Data.EffectMultiplier);
                source.Heal(healAmount);
            }
        }

        private System.Nullable<StatusEffectType> DetermineEffectType()
        {
            // Map ability name keywords → status effect (extensible)
            var name = Data.AbilityName?.ToLower() ?? "";
            if (name.Contains("stun"))    return StatusEffectType.Stun;
            if (name.Contains("fear"))    return StatusEffectType.Fear;
            if (name.Contains("blind"))   return StatusEffectType.Blind;
            if (name.Contains("poison"))  return StatusEffectType.Poison;
            if (name.Contains("burn"))    return StatusEffectType.Burn;
            if (name.Contains("slow"))    return StatusEffectType.Slow;
            if (name.Contains("root") || name.Contains("коріння")) return StatusEffectType.Root;
            if (name.Contains("silence") || name.Contains("мовчанк")) return StatusEffectType.Silence;
            if (name.Contains("кар"))     return StatusEffectType.Curse;
            return null;
        }

        private bool ProcCheck() =>
            Data.ProcChance >= 100 || Random.Range(0, 100) < Data.ProcChance;
    }
}
