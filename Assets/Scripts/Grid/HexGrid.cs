using System.Collections.Generic;
using UnityEngine;

namespace HexaRealms.Grid
{
    /// <summary>
    /// Manages the hex grid: instantiation, cell lookup, neighbour queries.
    /// Works for both the World Map grid and the Battle grid.
    /// </summary>
    public class HexGrid : MonoBehaviour
    {
        [Header("Grid Dimensions")]
        [SerializeField] private int width  = 20;
        [SerializeField] private int height = 20;

        [Header("Cell Settings")]
        [SerializeField] private float hexSize = 1f;
        [SerializeField] private HexCell cellPrefab;

        private Dictionary<HexCoordinates, HexCell> cells = new();

        public int Width  => width;
        public int Height => height;
        public float HexSize => hexSize;
        public IReadOnlyDictionary<HexCoordinates, HexCell> Cells => cells;

        private void Awake() => GenerateGrid();

        // ── Grid Generation ───────────────────────────────────────────────────
        public void GenerateGrid()
        {
            cells.Clear();
            for (int r = 0; r < height; r++)
            for (int q = 0; q < width;  q++)
            {
                var coords = HexCoordinates.FromOffsetCoordinates(q, r);
                var worldPos = coords.ToWorldPosition(hexSize);
                var cell = Instantiate(cellPrefab, worldPos, Quaternion.identity, transform);
                cell.name = $"Cell_{coords}";
                cell.Coordinates = coords;
                cells[coords] = cell;
            }
        }

        // ── Lookup ────────────────────────────────────────────────────────────
        public HexCell GetCell(HexCoordinates coords) =>
            cells.TryGetValue(coords, out var cell) ? cell : null;

        public HexCell GetCellFromWorldPos(Vector3 worldPos) =>
            GetCell(HexCoordinates.FromWorldPosition(worldPos, hexSize));

        // ── Neighbours ────────────────────────────────────────────────────────
        public List<HexCell> GetNeighbours(HexCell cell)
        {
            var result = new List<HexCell>(6);
            foreach (var n in cell.Coordinates.AllNeighbours())
            {
                var neighbour = GetCell(n);
                if (neighbour != null) result.Add(neighbour);
            }
            return result;
        }

        public List<HexCell> GetNeighboursInRange(HexCell origin, int range)
        {
            var result  = new List<HexCell>();
            var visited = new HashSet<HexCoordinates>();
            var queue   = new Queue<(HexCell cell, int dist)>();

            queue.Enqueue((origin, 0));
            visited.Add(origin.Coordinates);

            while (queue.Count > 0)
            {
                var (current, dist) = queue.Dequeue();
                if (dist > 0) result.Add(current);
                if (dist >= range) continue;

                foreach (var neighbour in GetNeighbours(current))
                {
                    if (visited.Add(neighbour.Coordinates))
                        queue.Enqueue((neighbour, dist + 1));
                }
            }
            return result;
        }

        // ── Line of Sight ─────────────────────────────────────────────────────
        public bool HasLineOfSight(HexCell from, HexCell to)
        {
            var line = HexCoordinates.LineBetween(from.Coordinates, to.Coordinates);
            for (int i = 1; i < line.Length - 1; i++)
            {
                var cell = GetCell(line[i]);
                if (cell != null && cell.Terrain == TerrainType.Mountain) return false;
            }
            return true;
        }

        // ── Highlight Helpers (for UI) ────────────────────────────────────────
        public void HighlightCells(IEnumerable<HexCell> highlightCells, Color colour)
        {
            foreach (var c in highlightCells)
                if (c.TryGetComponent<Renderer>(out var r))
                    r.material.color = colour;
        }

        public void ClearHighlights()
        {
            foreach (var c in cells.Values)
                if (c.TryGetComponent<Renderer>(out var r))
                    r.material.color = Color.white;
        }
    }
}
