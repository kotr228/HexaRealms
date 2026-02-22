using System.Collections.Generic;
using UnityEngine;

namespace HexaRealms.WorldMap
{
    /// <summary>
    /// Manages the global world map: day/week cycle, hero input routing,
    /// and coordination between resource nodes and cities.
    /// </summary>
    public class WorldMapManager : MonoBehaviour
    {
        [Header("Time")]
        private int currentDay  = 1;
        private int currentWeek = 1;
        public int Day  => currentDay;
        public int Week => currentWeek;

        private bool isActive;

        // ── Activation ────────────────────────────────────────────────────────
        public void Activate()
        {
            isActive = true;
            RestoreAllHeroMovement();
        }

        public void Deactivate() => isActive = false;

        public void Tick() { /* Per-frame logic: camera pan, fog-of-war, etc. */ }

        // ── Day / Week Cycle ─────────────────────────────────────────────────
        public void EndDay()
        {
            currentDay++;
            RestoreAllHeroMovement();

            if (currentDay > 7)
            {
                currentDay = 1;
                currentWeek++;
                OnNewWeek();
            }

            Debug.Log($"[WorldMap] Day {currentDay}, Week {currentWeek}");
        }

        private void OnNewWeek()
        {
            // Resource nodes produce income
            foreach (var node in FindObjectsByType<ResourceNode>(FindObjectsSortMode.None))
                node.OnNewWeek();

            // Cities grow units and produce income
            foreach (var city in FindObjectsByType<Cities.City>(FindObjectsSortMode.None))
                city.OnNewWeek();
        }

        private void RestoreAllHeroMovement()
        {
            foreach (var hero in FindObjectsByType<Heroes.Hero>(FindObjectsSortMode.None))
                if (hero.IsPlayerHero) hero.RestoreMovement();
        }

        // ── Hero Movement Input ───────────────────────────────────────────────
        public void OnHeroMoveRequest(Heroes.Hero hero, Grid.HexCell destination)
        {
            var grid = Core.GameManager.Instance.HexGrid;
            var path = Grid.HexPathfinding.FindPath(grid, hero.CurrentCell, destination);
            if (path == null) return;

            hero.TryMove(destination, path);
        }

        // ── Save ──────────────────────────────────────────────────────────────
        public WorldMapSaveData ToSaveData() => new() { Day = currentDay, Week = currentWeek };

        public void FromSaveData(WorldMapSaveData data) { currentDay = data.Day; currentWeek = data.Week; }
    }

    [System.Serializable]
    public class WorldMapSaveData
    {
        public int Day;
        public int Week;
    }
}
