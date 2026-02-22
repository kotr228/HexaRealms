using UnityEngine;

namespace HexaRealms.Data.ScriptableObjects
{
    public enum AbilityTrigger
    {
        Passive,          // always active
        OnAttack,         // triggers on attacking
        OnDefend,         // triggers on taking damage
        OnTurnStart,      // triggers at start of unit's turn
        OnDeath,          // triggers when unit dies
        ActiveManual,     // player manually activates
    }

    public enum AbilityTargetType
    {
        Self,
        Ally,
        Enemy,
        AnyUnit,
        Cell,
        AllEnemies,
        AllAllies,
        None,
    }

    /// <summary>
    /// ScriptableObject that describes an ability without runtime state.
    /// The Combat.CombatAbility component implements execution logic.
    /// </summary>
    [CreateAssetMenu(fileName = "AbilityData_New", menuName = "HexaRealms/Ability Data")]
    public class UnitAbilityData : ScriptableObject
    {
        [Header("Identity")]
        public string AbilityName;
        [TextArea(2, 5)]
        public string Description;
        public Sprite Icon;

        [Header("Trigger")]
        public AbilityTrigger Trigger;
        public AbilityTargetType TargetType;

        [Header("Effect Parameters")]
        [Tooltip("Percentage chance to proc (100 = always)")]
        [Range(0, 100)] public int ProcChance = 100;
        [Tooltip("How many turns the effect lasts (0 = instant)")]
        public int DurationTurns = 0;
        [Tooltip("Radius in hex cells (0 = single target)")]
        public int AreaRadius = 0;
        [Tooltip("Flat damage/heal value if applicable")]
        public int EffectValue = 0;
        [Tooltip("Percentage modifier if applicable")]
        public float EffectMultiplier = 1f;

        [Header("Stat Modifiers")]
        public int AttackModifier    = 0;
        public int DefenceModifier   = 0;
        public int SpeedModifier     = 0;
        public int InitiativeModifier = 0;

        [Header("Special Flags")]
        public bool IgnoresDefence;
        public bool IgnoresCounterAttack;
        public bool KillsInstantly;        // instant kill abilities
        public bool AffectsUndead;
        public bool AffectsDemonsOnly;
        public bool CannotBeStunned;       // unit is immune to stun
        public bool RegeneratesHP;         // unit heals each turn
    }
}
