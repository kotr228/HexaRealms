using System;
using UnityEngine;

namespace HexaRealms.Units
{
    /// <summary>
    /// All numeric attributes of a unit stack. Values apply per individual creature.
    /// The stack's effective stats scale with Count.
    /// </summary>
    [Serializable]
    public class UnitStats
    {
        [Header("Stack")]
        [Tooltip("Number of creatures in the stack")]
        public int Count = 1;

        [Header("Offence")]
        [Tooltip("Minimum attack damage per creature")]
        public int AttackMin = 1;
        [Tooltip("Maximum attack damage per creature")]
        public int AttackMax = 3;
        [Tooltip("Attack skill — affects hit chance and damage vs defence")]
        public int Attack   = 5;

        [Header("Defence")]
        [Tooltip("Defence skill — reduces incoming damage")]
        public int Defence   = 5;
        [Tooltip("Armour flat damage reduction")]
        public int Armour    = 0;

        [Header("Vitality")]
        [Tooltip("Max HP of a single creature in the stack")]
        public int MaxHpPerUnit = 10;
        [Tooltip("Current HP of the top creature in the stack")]
        public int CurrentHpTopUnit;

        [Header("Speed & Initiative")]
        [Tooltip("Cells the unit can move per turn")]
        public int Speed      = 4;
        [Tooltip("Initiative — determines turn order (higher acts first)")]
        public int Initiative = 10;

        [Header("Ranged")]
        [Tooltip("Number of ranged shots per combat")]
        public int Shots     = 0;
        [Tooltip("Ranged attack range in hex cells")]
        public int RangeMax  = 0;

        [Header("Luck & Morale")]
        [Range(-3, 3)] public int Luck   = 0;
        [Range(-3, 3)] public int Morale = 0;

        [Header("Magic Resistances (%)")]
        [Range(0, 100)] public int FireResist      = 0;
        [Range(0, 100)] public int IceResist       = 0;
        [Range(0, 100)] public int LightningResist = 0;
        [Range(0, 100)] public int PoisonResist    = 0;
        [Range(0, 100)] public int MagicResist     = 0;

        // ── Derived properties ────────────────────────────────────────────────
        public int TotalMaxHp    => MaxHpPerUnit * Count;
        public int AverageAttack => (AttackMin + AttackMax) / 2;

        /// <summary>
        /// Current effective HP of the entire stack (top creature may be partially damaged).
        /// </summary>
        public int TotalCurrentHp
        {
            get
            {
                if (Count <= 0) return 0;
                return CurrentHpTopUnit + MaxHpPerUnit * (Count - 1);
            }
        }

        public void Initialize()
        {
            CurrentHpTopUnit = MaxHpPerUnit;
        }

        public UnitStats Clone()
        {
            return (UnitStats)MemberwiseClone();
        }
    }
}
