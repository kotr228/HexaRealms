using System.Collections.Generic;
using UnityEngine;

namespace HexaRealms.Grid
{
    /// <summary>
    /// A* pathfinding on the hex grid.
    /// Returns the shortest passable path respecting movement costs and unit blocking.
    /// </summary>
    public static class HexPathfinding
    {
        /// <summary>
        /// Find shortest path from <paramref name="start"/> to <paramref name="goal"/>.
        /// Returns null if no path exists.
        /// </summary>
        public static List<HexCell> FindPath(HexGrid grid, HexCell start, HexCell goal, bool ignoreUnits = false)
        {
            if (start == null || goal == null) return null;

            // Reset pathfinding state on all cells
            foreach (var cell in grid.Cells.Values)
                cell.ResetPathfindingData();

            var openSet   = new List<HexCell> { start };
            var closedSet = new HashSet<HexCoordinates>();

            start.GCost = 0;
            start.HCost = start.Coordinates.DistanceTo(goal.Coordinates);

            while (openSet.Count > 0)
            {
                var current = GetLowestFCost(openSet);
                if (current == goal) return ReconstructPath(current);

                openSet.Remove(current);
                closedSet.Add(current.Coordinates);

                foreach (var neighbour in grid.GetNeighbours(current))
                {
                    if (closedSet.Contains(neighbour.Coordinates)) continue;
                    if (!ignoreUnits && !neighbour.IsPassable && neighbour != goal) continue;

                    int tentativeG = current.GCost + neighbour.MovementCost;
                    if (tentativeG < neighbour.GCost)
                    {
                        neighbour.Parent = current;
                        neighbour.GCost  = tentativeG;
                        neighbour.HCost  = neighbour.Coordinates.DistanceTo(goal.Coordinates);

                        if (!openSet.Contains(neighbour))
                            openSet.Add(neighbour);
                    }
                }
            }

            return null; // no path found
        }

        /// <summary>
        /// Returns all cells reachable within <paramref name="maxMovement"/> movement points.
        /// </summary>
        public static List<HexCell> GetReachableCells(HexGrid grid, HexCell start, int maxMovement, bool flying = false)
        {
            var reachable = new List<HexCell>();
            var visited   = new Dictionary<HexCoordinates, int>(); // coord → cost spent
            var queue     = new Queue<(HexCell cell, int costLeft)>();

            queue.Enqueue((start, maxMovement));
            visited[start.Coordinates] = maxMovement;

            while (queue.Count > 0)
            {
                var (current, movLeft) = queue.Dequeue();
                if (current != start) reachable.Add(current);

                foreach (var neighbour in grid.GetNeighbours(current))
                {
                    if (!flying && !neighbour.IsPassable) continue;

                    int cost = flying ? 1 : neighbour.MovementCost;
                    int remaining = movLeft - cost;
                    if (remaining < 0) continue;

                    if (!visited.TryGetValue(neighbour.Coordinates, out int prev) || remaining > prev)
                    {
                        visited[neighbour.Coordinates] = remaining;
                        queue.Enqueue((neighbour, remaining));
                    }
                }
            }
            return reachable;
        }

        // ── Helpers ───────────────────────────────────────────────────────────
        private static HexCell GetLowestFCost(List<HexCell> openSet)
        {
            var best = openSet[0];
            foreach (var cell in openSet)
                if (cell.FCost < best.FCost || (cell.FCost == best.FCost && cell.HCost < best.HCost))
                    best = cell;
            return best;
        }

        private static List<HexCell> ReconstructPath(HexCell endCell)
        {
            var path    = new List<HexCell>();
            var current = endCell;
            while (current != null)
            {
                path.Add(current);
                current = current.Parent;
            }
            path.Reverse();
            return path;
        }
    }
}
