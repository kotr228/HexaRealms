using System.Collections.Generic;
using UnityEngine;

namespace HexaRealms.Units
{
    /// <summary>
    /// Runtime unit stack on the battlefield or world map.
    /// Owns a stat block, occupies a HexCell, and can execute abilities.
    /// </summary>
    [RequireComponent(typeof(Animator))]
    public class UnitBase : MonoBehaviour
    {
        // ── Data ──────────────────────────────────────────────────────────────
        [Header("Unit Identity")]
        [SerializeField] private Data.ScriptableObjects.UnitData unitData;

        [Header("Runtime State")]
        public UnitStats Stats;
        public bool IsPlayerOwned   = true;
        public bool HasActedThisTurn;
        public bool IsDefending;

        [Header("Status Effects")]
        public List<Combat.StatusEffect> ActiveEffects = new();

        // ── References ────────────────────────────────────────────────────────
        private Grid.HexCell occupiedCell;
        private Animator animator;

        // ── Properties ────────────────────────────────────────────────────────
        public Data.ScriptableObjects.UnitData Data       => unitData;
        public Grid.HexCell OccupiedCell                  => occupiedCell;
        public bool IsAlive                               => Stats != null && Stats.Count > 0;
        public Races.RaceType Race                        => unitData != null ? unitData.Race  : default;
        public Races.MovementType Movement                => unitData != null ? unitData.MovementType : default;

        // ── Unity Lifecycle ───────────────────────────────────────────────────
        private void Awake()
        {
            animator = GetComponent<Animator>();
        }

        public void Initialize(Data.ScriptableObjects.UnitData data, int count, bool playerOwned)
        {
            unitData    = data;
            IsPlayerOwned = playerOwned;
            Stats       = data.BaseStats.Clone();
            Stats.Count = count;
            Stats.Initialize();
        }

        // ── Movement ─────────────────────────────────────────────────────────
        public void PlaceOnCell(Grid.HexCell cell)
        {
            if (occupiedCell != null) occupiedCell.ClearUnit();
            occupiedCell = cell;
            cell.SetUnit(this);
            transform.position = cell.transform.position;
        }

        // ── Damage / Healing ─────────────────────────────────────────────────
        /// <summary>
        /// Apply damage to the stack. Returns actual HP lost.
        /// Calculates defence reduction and destroys creatures as HP depletes.
        /// </summary>
        public int TakeDamage(int rawDamage, Races.DamageType damageType = Races.DamageType.Physical, bool ignoreDefence = false)
        {
            int effective = ignoreDefence ? rawDamage : CalculateEffectiveDamage(rawDamage, damageType);
            effective = Mathf.Max(1, effective);

            int hpBefore = Stats.TotalCurrentHp;

            // Deplete top creature first
            Stats.CurrentHpTopUnit -= effective;
            while (Stats.CurrentHpTopUnit <= 0 && Stats.Count > 0)
            {
                Stats.Count--;
                if (Stats.Count > 0)
                    Stats.CurrentHpTopUnit += Stats.MaxHpPerUnit;
                else
                    Stats.CurrentHpTopUnit = 0;
            }

            int dealt = hpBefore - Stats.TotalCurrentHp;

            if (!IsAlive)
            {
                Core.EventBus.Publish(new Core.OnUnitDied { Unit = this });
                Die();
            }

            return dealt;
        }

        public int Heal(int amount)
        {
            int maxPossible = Stats.MaxHpPerUnit - Stats.CurrentHpTopUnit;
            int actual      = Mathf.Min(amount, maxPossible);
            Stats.CurrentHpTopUnit += actual;
            return actual;
        }

        private int CalculateEffectiveDamage(int raw, Races.DamageType type)
        {
            float resist = type switch
            {
                Races.DamageType.Fire      => Stats.FireResist      / 100f,
                Races.DamageType.Ice       => Stats.IceResist       / 100f,
                Races.DamageType.Lightning => Stats.LightningResist / 100f,
                Races.DamageType.Poison    => Stats.PoisonResist    / 100f,
                Races.DamageType.Magical   => Stats.MagicResist     / 100f,
                _                          => 0f
            };

            float defReduction = type == Races.DamageType.Physical
                ? Stats.Defence / (Stats.Defence + 20f)
                : 0f;

            return Mathf.RoundToInt(raw * (1f - resist) * (1f - defReduction));
        }

        // ── Status Effects ────────────────────────────────────────────────────
        public void AddEffect(Combat.StatusEffect effect)
        {
            ActiveEffects.Add(effect);
            effect.Apply(this);
        }

        public void RemoveEffect(Combat.StatusEffect effect)
        {
            if (ActiveEffects.Remove(effect))
                effect.Remove(this);
        }

        public void TickEffects()
        {
            for (int i = ActiveEffects.Count - 1; i >= 0; i--)
            {
                ActiveEffects[i].Tick(this);
                if (ActiveEffects[i].IsExpired)
                    RemoveEffect(ActiveEffects[i]);
            }
        }

        // ── Turn Lifecycle ────────────────────────────────────────────────────
        public void OnTurnStart()
        {
            HasActedThisTurn = false;
            IsDefending      = false;
            TickEffects();
        }

        public void Defend()
        {
            IsDefending      = true;
            HasActedThisTurn = true;
            // Defending grants a temporary Defence buff — handled by CombatAbility
        }

        // ── Death ─────────────────────────────────────────────────────────────
        private void Die()
        {
            if (occupiedCell != null) occupiedCell.ClearUnit();
            animator.SetTrigger("Die");
            // Actual object destruction is deferred to allow death animation
            Destroy(gameObject, 1.5f);
        }

        // ── Animation Helpers ─────────────────────────────────────────────────
        public void PlayAttackAnimation() => animator.SetTrigger("Attack");
        public void PlayMoveAnimation(bool moving) => animator.SetBool("Moving", moving);
    }
}
