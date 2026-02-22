using UnityEngine;

namespace HexaRealms.Data.ScriptableObjects
{
    public enum HeroClass
    {
        Knight,     // Лицар — бойовий
        Mage,       // Маг — магія
        Ranger,     // Лісовий Страж — ельфи
        Warlock,    // Чорнокнижник — темні ельфи
        Barbarian,  // Варвар — дворфи
        Alchemist,  // Алхімік — техноманти
        Demonist,   // Демоніст — демони
        Necromant,  // Некромант (резерв)
    }

    [CreateAssetMenu(fileName = "HeroData_New", menuName = "HexaRealms/Hero Data")]
    public class HeroData : ScriptableObject
    {
        [Header("Identity")]
        public string HeroName;
        [TextArea(2, 4)]
        public string Biography;
        public Sprite Portrait;
        public GameObject Prefab;
        public HeroClass Class;
        public Units.Races.RaceType AssociatedRace;

        [Header("Base Stats")]
        public int BaseAttack    = 1;
        public int BaseDefence   = 1;
        public int BaseSpellPower = 1;
        public int BaseKnowledge = 1;
        public int BaseMovement  = 2000;

        [Header("Per-Level Growth")]
        public int AttackGrowth     = 1;
        public int DefenceGrowth    = 1;
        public int SpellPowerGrowth = 0;
        public int KnowledgeGrowth  = 0;

        [Header("Starting Skills")]
        public HeroSkillData[] StartingSkills;

        [Header("Starting Army")]
        public UnitData[] StartingUnits;
        public int[]      StartingUnitCounts;

        [Header("Specialisation (passive bonus)")]
        [TextArea(1, 3)]
        public string SpecialisationDescription;
    }
}
