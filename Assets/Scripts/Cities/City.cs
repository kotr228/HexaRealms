using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace HexaRealms.Cities
{
    /// <summary>
    /// A city on the world map. Owns a building tree, produces units each week,
    /// and generates resource income based on built structures.
    /// </summary>
    public class City : MonoBehaviour
    {
        [Header("Identity")]
        [SerializeField] private string cityName;
        [SerializeField] private Units.Races.RaceType race;
        [SerializeField] private Data.ScriptableObjects.BuildingData[] availableBuildings;

        [Header("Garrison")]
        public List<Combat.UnitStackData> GarrisonStacks = new();

        private List<Building> buildings = new();
        private bool playerOwned;

        public string CityName  => cityName;
        public Units.Races.RaceType Race => race;
        public bool PlayerOwned => playerOwned;
        public IReadOnlyList<Building> Buildings => buildings;

        private void Awake()
        {
            foreach (var data in availableBuildings)
                buildings.Add(new Building(data));
        }

        public void Capture(bool byPlayer)
        {
            playerOwned = byPlayer;
            Debug.Log($"[City] {cityName} captured by {(byPlayer ? "player" : "enemy")}.");
        }

        // ── Building ──────────────────────────────────────────────────────────
        public bool TryBuild(Data.ScriptableObjects.BuildingData buildingData)
        {
            var building = buildings.Find(b => b.Data == buildingData);
            return building != null && building.Build(this);
        }

        public bool IsBuildingConstructed(Data.ScriptableObjects.BuildingData data) =>
            buildings.Any(b => b.Data == data && b.IsBuilt);

        public List<Building> GetAvailableBuildings() =>
            buildings.Where(b => !b.IsBuilt && b.CanBuild(this)).ToList();

        // ── Weekly Cycle ──────────────────────────────────────────────────────
        public void OnNewWeek()
        {
            GrowUnits();
            ApplyIncome();
        }

        private void GrowUnits()
        {
            foreach (var b in buildings.Where(b => b.IsBuilt && b.Data.GrantsUnitDwelling != null))
            {
                var unitData   = b.Data.GrantsUnitDwelling;
                var existing   = GarrisonStacks.Find(s => s.Data == unitData);
                if (existing != null)
                    existing.Count += b.Data.UnitGrowthPerWeek;
                else
                    GarrisonStacks.Add(new Combat.UnitStackData { Data = unitData, Count = b.Data.UnitGrowthPerWeek });
            }
        }

        private void ApplyIncome()
        {
            if (!playerOwned) return;
            var rm = Core.GameManager.Instance.ResourceManager;
            foreach (var b in buildings.Where(b => b.IsBuilt))
                foreach (var income in b.Data.WeeklyIncome)
                    rm.Add(income);
        }

        // ── Hire ──────────────────────────────────────────────────────────────
        public bool HireUnits(Data.ScriptableObjects.UnitData unitData, int count, Heroes.Hero hero)
        {
            var stack = GarrisonStacks.Find(s => s.Data == unitData);
            if (stack == null || stack.Count < count) return false;

            var totalCost = new Economy.ResourceAmount(Economy.ResourceType.Gold,
                unitData.HiringCost.Amount * count);
            if (!Core.GameManager.Instance.ResourceManager.Spend(totalCost)) return false;

            stack.Count -= count;
            if (stack.Count <= 0) GarrisonStacks.Remove(stack);

            hero.AddUnitStack(unitData, count);
            return true;
        }

        // ── Save ──────────────────────────────────────────────────────────────
        public CitySaveData ToSaveData() => new()
        {
            CityName    = cityName,
            PlayerOwned = playerOwned,
            BuiltBuildings = buildings.Where(b => b.IsBuilt).Select(b => b.Data.name).ToArray(),
        };
    }

    [System.Serializable]
    public class CitySaveData
    {
        public string   CityName;
        public bool     PlayerOwned;
        public string[] BuiltBuildings;
    }
}
