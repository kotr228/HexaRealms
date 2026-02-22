using UnityEngine;

namespace HexaRealms.Combat
{
    public enum StatusEffectType
    {
        Stun,        // пропускає хід
        Silence,     // не може використовувати магічні здатності
        Fear,        // знижує атаку та ініціативу
        Blind,       // знижує точність
        Poison,      // отрута — шкода кожен хід
        Burn,        // вогонь — шкода кожен хід
        Slow,        // знижує швидкість та ініціативу
        Root,        // не може рухатись
        Petrified,   // не може рухатись і атакувати (часткове скам'яніння)
        Curse,       // шкода при спробі ходу (Кара)
        ManaLeech,   // краде ману
        Blessed,     // бонус до атаки
        Shielded,    // бонус до захисту
        Regeneration,// відновлення HP
        Haste,       // підвищена ініціатива
        Weakened,    // знижена атака
        Armored,     // підвищений захист
    }

    /// <summary>
    /// Runtime status effect applied to a UnitBase.
    /// Tracks duration and applies/removes stat changes.
    /// </summary>
    [System.Serializable]
    public class StatusEffect
    {
        public StatusEffectType Type;
        public int DurationTurns;
        public int EffectValue;
        public Units.UnitBase Caster;

        private int turnsRemaining;

        public bool IsExpired => turnsRemaining <= 0;

        public StatusEffect(StatusEffectType type, int duration, int value, Units.UnitBase caster = null)
        {
            Type           = type;
            DurationTurns  = duration;
            EffectValue    = value;
            Caster         = caster;
            turnsRemaining = duration;
        }

        public void Apply(Units.UnitBase target)
        {
            switch (Type)
            {
                case StatusEffectType.Slow:     target.Stats.Initiative -= EffectValue; target.Stats.Speed -= EffectValue; break;
                case StatusEffectType.Haste:    target.Stats.Initiative += EffectValue; break;
                case StatusEffectType.Weakened: target.Stats.Attack     -= EffectValue; break;
                case StatusEffectType.Shielded: target.Stats.Defence    += EffectValue; break;
                case StatusEffectType.Armored:  target.Stats.Armour     += EffectValue; break;
            }
        }

        public void Tick(Units.UnitBase target)
        {
            if (turnsRemaining <= 0) return;
            switch (Type)
            {
                case StatusEffectType.Poison:
                case StatusEffectType.Burn:
                    target.TakeDamage(EffectValue, Type == StatusEffectType.Burn
                        ? Units.Races.DamageType.Fire
                        : Units.Races.DamageType.Poison, ignoreDefence: true);
                    break;
                case StatusEffectType.Regeneration:
                    target.Heal(EffectValue);
                    break;
            }
            turnsRemaining--;
        }

        public void Remove(Units.UnitBase target)
        {
            // Reverse stat changes
            switch (Type)
            {
                case StatusEffectType.Slow:     target.Stats.Initiative += EffectValue; target.Stats.Speed += EffectValue; break;
                case StatusEffectType.Haste:    target.Stats.Initiative -= EffectValue; break;
                case StatusEffectType.Weakened: target.Stats.Attack     += EffectValue; break;
                case StatusEffectType.Shielded: target.Stats.Defence    -= EffectValue; break;
                case StatusEffectType.Armored:  target.Stats.Armour     -= EffectValue; break;
            }
        }
    }
}
