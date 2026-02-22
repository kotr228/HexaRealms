using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace HexaRealms.Data.ScriptableObjects
{
    /// <summary>
    /// Registry that groups all UnitData assets for one race/subrace.
    /// Used by the city and recruitment screens to enumerate available units.
    /// Create one asset per subrace in Assets/Resources/Races/.
    /// </summary>
    [CreateAssetMenu(fileName = "RaceRegistry_New", menuName = "HexaRealms/Race Registry")]
    public class RaceRegistry : ScriptableObject
    {
        [Header("Race Identity")]
        public string RaceName;
        [TextArea(1, 3)]
        public string Lore;
        public Sprite Banner;
        public Units.Races.RaceType RaceType;

        [Header("Hero Classes available for this race")]
        public HeroData[] AvailableHeroes;

        [Header("Units — Tier 1 to 9 (Base & Upgraded)")]
        [Tooltip("9 entries: index 0 = Tier 1 base, paired with its Upgraded version in UnitData")]
        public UnitData[] Units; // 9 base units; upgraded version referenced via UnitData.UpgradedVersion

        [Header("Buildings available in this race's city")]
        public BuildingData[] CityBuildings;

        // ── Helpers ───────────────────────────────────────────────────────────
        public UnitData GetUnit(Units.Races.UnitTier tier) =>
            Units != null && (int)tier - 1 < Units.Length ? Units[(int)tier - 1] : null;

        public UnitData GetUpgradedUnit(Units.Races.UnitTier tier)
        {
            var base_ = GetUnit(tier);
            return base_?.UpgradedVersion;
        }

        public List<UnitData> GetAllUnits(bool includeUpgrades = true)
        {
            var result = new List<UnitData>(Units ?? System.Array.Empty<UnitData>());
            if (includeUpgrades)
                result.AddRange(result.Select(u => u?.UpgradedVersion).Where(u => u != null));
            return result;
        }
    }
}
