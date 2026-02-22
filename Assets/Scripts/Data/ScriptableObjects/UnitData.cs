using UnityEngine;

namespace HexaRealms.Data.ScriptableObjects
{
    /// <summary>
    /// ScriptableObject holding all static data for one unit type (base or upgraded).
    /// One asset per unit, stored in Assets/Resources/Units/.
    /// </summary>
    [CreateAssetMenu(fileName = "UnitData_New", menuName = "HexaRealms/Unit Data")]
    public class UnitData : ScriptableObject
    {
        [Header("Identity")]
        public string UnitName;
        [TextArea(2, 4)]
        public string Description;
        public Sprite Portrait;
        public GameObject Prefab;

        [Header("Race & Tier")]
        public Units.Races.RaceType Race;
        public Units.Races.UnitTier Tier;
        public Units.Races.UnitGrade Grade = Units.Races.UnitGrade.Base;
        public UnitData UpgradedVersion;  // null if this IS the upgrade

        [Header("Combat Classification")]
        public Units.Races.AttackType   AttackType;
        public Units.Races.DamageType   DamageType;
        public Units.Races.MovementType MovementType;

        [Header("Base Stats")]
        public Units.UnitStats BaseStats;

        [Header("Hiring Cost")]
        public Economy.ResourceAmount HiringCost;
        public Economy.ResourceAmount WeeklyGrowth; // how many spawn per week in a built dwelling

        [Header("Abilities")]
        public UnitAbilityData[] Abilities;

        [Header("Special Flags")]
        public bool IsUndead;
        public bool IsMechanical;
        public bool IsLivingBeing = true;
        public bool IsBoss;
    }
}
