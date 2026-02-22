using UnityEngine;

namespace HexaRealms.Data.ScriptableObjects
{
    public enum BuildingCategory
    {
        Dwelling,     // виробляє юнітів
        Resource,     // збільшує прибуток ресурсів
        Magic,        // магія: гільдія магів, вівтар
        Defence,      // оборонна башта, ров
        Special,      // спеціальні: ринок, кузня, конюшня
        HeroSupport,  // підсилює героя: зал слави, бібліотека
    }

    [CreateAssetMenu(fileName = "BuildingData_New", menuName = "HexaRealms/Building Data")]
    public class BuildingData : ScriptableObject
    {
        [Header("Identity")]
        public string BuildingName;
        [TextArea(2, 4)]
        public string Description;
        public Sprite Icon;
        public GameObject Prefab;

        [Header("Classification")]
        public BuildingCategory Category;
        public Units.Races.RaceType RequiredRace;

        [Header("Build Cost")]
        public Economy.ResourceAmount[] BuildCost;

        [Header("Prerequisites (must be built first)")]
        public BuildingData[] RequiredBuildings;

        [Header("Weekly Production")]
        public Economy.ResourceAmount[] WeeklyIncome;
        public UnitData GrantsUnitDwelling; // якщо Dwelling — який юніт
        public int      UnitGrowthPerWeek;

        [Header("Bonuses")]
        public int AttackBonus     = 0;
        public int DefenceBonus    = 0;
        public int SpellPowerBonus = 0;
        [TextArea(1, 3)]
        public string SpecialBonus;
    }
}
