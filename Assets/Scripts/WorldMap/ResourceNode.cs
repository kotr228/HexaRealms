using UnityEngine;

namespace HexaRealms.WorldMap
{
    public enum ResourceNodeType
    {
        GoldMine,
        SawMill,
        Quarry,
        CrystalCavern,
    }

    /// <summary>
    /// A capturable resource node on the world map (mine, sawmill, quarry, cavern).
    /// Generates income each week when player-controlled.
    /// </summary>
    public class ResourceNode : MonoBehaviour
    {
        [Header("Node Config")]
        [SerializeField] private ResourceNodeType nodeType;
        [SerializeField] private int weeklyYield = 1000; // for mines: gold per week; for others: resource units

        private bool playerOwned;

        public ResourceNodeType NodeType   => nodeType;
        public bool             PlayerOwned => playerOwned;

        public Economy.ResourceType ProducedResource => nodeType switch
        {
            ResourceNodeType.GoldMine      => Economy.ResourceType.Gold,
            ResourceNodeType.SawMill       => Economy.ResourceType.Wood,
            ResourceNodeType.Quarry        => Economy.ResourceType.Stone,
            ResourceNodeType.CrystalCavern => Economy.ResourceType.Crystal,
            _                              => Economy.ResourceType.Gold,
        };

        public void Capture(bool byPlayer)
        {
            playerOwned = byPlayer;
            Debug.Log($"[ResourceNode] {nodeType} captured by {(byPlayer ? "player" : "enemy")}.");
        }

        public void OnNewWeek()
        {
            if (!playerOwned) return;
            Core.GameManager.Instance.ResourceManager.Add(ProducedResource, weeklyYield);
        }
    }
}
