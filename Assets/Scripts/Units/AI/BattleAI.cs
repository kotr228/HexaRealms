using System.Linq;
using UnityEngine;

namespace HexaRealms.Units.AI
{
    /// <summary>
    /// Simple greedy AI for enemy-controlled units.
    /// Priority: attack weakest reachable enemy, else move towards nearest enemy.
    /// </summary>
    public static class BattleAI
    {
        public static void TakeTurn(UnitBase unit, Combat.BattleManager battleManager)
        {
            if (!unit.IsAlive || unit.HasActedThisTurn) return;

            var grid      = battleManager.BattleGrid;
            var enemies   = GetLivingEnemies(unit);

            if (enemies.Length == 0) { battleManager.TurnManager.EndTurn(); return; }

            // Find reachable cells
            var reachable = Grid.HexPathfinding.GetReachableCells(
                grid, unit.OccupiedCell, unit.Stats.Speed, unit.Movement == Races.MovementType.Flying);

            // Try to find an attackable enemy adjacent to a reachable cell
            UnitBase attackTarget = null;
            Grid.HexCell moveTarget = null;

            foreach (var enemy in enemies.OrderBy(e => e.Stats.TotalCurrentHp))
            {
                var adjacentToEnemy = grid.GetNeighbours(enemy.OccupiedCell);
                var reachableAdjacent = adjacentToEnemy
                    .Where(c => !c.IsOccupied && reachable.Contains(c))
                    .OrderBy(c => c.Coordinates.DistanceTo(unit.OccupiedCell.Coordinates))
                    .FirstOrDefault();

                if (reachableAdjacent != null || grid.GetNeighbours(unit.OccupiedCell).Contains(enemy.OccupiedCell))
                {
                    attackTarget = enemy;
                    moveTarget   = reachableAdjacent;
                    break;
                }
            }

            // Move if needed
            if (moveTarget != null && moveTarget != unit.OccupiedCell)
                battleManager.MoveUnit(unit, moveTarget);

            // Attack if adjacent
            if (attackTarget != null && IsAdjacent(grid, unit, attackTarget))
            {
                battleManager.ExecuteAttack(unit, attackTarget);
            }
            else
            {
                // Move towards nearest enemy even if can't attack
                var nearest = enemies.OrderBy(e => e.OccupiedCell.Coordinates.DistanceTo(unit.OccupiedCell.Coordinates)).First();
                var path    = Grid.HexPathfinding.FindPath(grid, unit.OccupiedCell, nearest.OccupiedCell, ignoreUnits: false);
                if (path != null && path.Count > 1)
                {
                    int steps     = Mathf.Min(unit.Stats.Speed, path.Count - 1);
                    var dest      = path[steps];
                    if (!dest.IsOccupied) battleManager.MoveUnit(unit, dest);
                }
            }

            battleManager.TurnManager.EndTurn();
        }

        private static UnitBase[] GetLivingEnemies(UnitBase unit) =>
            Object.FindObjectsByType<UnitBase>(FindObjectsSortMode.None)
                  .Where(u => u.IsAlive && u.IsPlayerOwned != unit.IsPlayerOwned)
                  .ToArray();

        private static bool IsAdjacent(Grid.HexGrid grid, UnitBase a, UnitBase b) =>
            grid.GetNeighbours(a.OccupiedCell).Contains(b.OccupiedCell);
    }
}
