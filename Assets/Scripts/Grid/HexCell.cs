using System.Collections.Generic;
using UnityEngine;

namespace HexaRealms.Grid
{
    public enum TerrainType
    {
        Plains   = 0,
        Forest   = 1,
        Mountain = 2,
        Water    = 3,
        Sand     = 4,
        Snow     = 5,
        Swamp    = 6,
        Road     = 7,
    }

    /// <summary>
    /// A single hexagonal cell on either the world map or the battle grid.
    /// Stores terrain, occupancy, passability and movement cost.
    /// </summary>
    public class HexCell : MonoBehaviour
    {
        [Header("Identity")]
        public HexCoordinates Coordinates;

        [Header("Terrain")]
        public TerrainType Terrain = TerrainType.Plains;

        [Header("Occupancy")]
        public Units.UnitBase OccupyingUnit;
        public WorldMap.ResourceNode ResourceNode;
        public Cities.City City;

        // Pathfinding metadata (cleared each path query)
        [System.NonSerialized] public int    GCost;
        [System.NonSerialized] public int    HCost;
        [System.NonSerialized] public HexCell Parent;

        public int FCost => GCost + HCost;

        public bool IsPassable       => Terrain != TerrainType.Water && OccupyingUnit == null;
        public bool IsOccupied       => OccupyingUnit != null;
        public bool HasResourceNode  => ResourceNode != null;
        public bool HasCity          => City != null;

        /// <summary>Base movement cost to enter this cell (before unit modifiers).</summary>
        public int MovementCost => Terrain switch
        {
            TerrainType.Road     => 1,
            TerrainType.Plains   => 1,
            TerrainType.Sand     => 2,
            TerrainType.Forest   => 2,
            TerrainType.Swamp    => 3,
            TerrainType.Mountain => 3,
            TerrainType.Snow     => 2,
            _                    => 1
        };

        /// <summary>Defence bonus granted to unit occupying this terrain (%).</summary>
        public int DefenceBonus => Terrain switch
        {
            TerrainType.Forest   => 15,
            TerrainType.Mountain => 25,
            _                    => 0
        };

        public void SetUnit(Units.UnitBase unit)    => OccupyingUnit = unit;
        public void ClearUnit()                     => OccupyingUnit = null;

        public void ResetPathfindingData()
        {
            GCost  = int.MaxValue;
            HCost  = 0;
            Parent = null;
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = Terrain switch
            {
                TerrainType.Forest   => Color.green,
                TerrainType.Mountain => Color.gray,
                TerrainType.Water    => Color.blue,
                TerrainType.Road     => Color.yellow,
                _                    => Color.white
            };
            Gizmos.DrawWireSphere(transform.position, 0.4f);
        }
    }
}
