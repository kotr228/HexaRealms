using System.Collections.Generic;
using UnityEngine;

namespace HexaRealms.Economy
{
    /// <summary>
    /// Single source of truth for all player resources.
    /// Validates affordability, deducts costs, and publishes change events.
    /// </summary>
    public class ResourceManager : MonoBehaviour
    {
        [Header("Starting Resources")]
        [SerializeField] private int startGold    = 5000;
        [SerializeField] private int startWood    = 20;
        [SerializeField] private int startStone   = 10;
        [SerializeField] private int startCrystal = 5;

        private readonly Dictionary<ResourceType, int> resources = new();

        private void Awake() => ResetResources();

        public void ResetResources()
        {
            resources[ResourceType.Gold]    = startGold;
            resources[ResourceType.Wood]    = startWood;
            resources[ResourceType.Stone]   = startStone;
            resources[ResourceType.Crystal] = startCrystal;
        }

        // ── Getters ───────────────────────────────────────────────────────────
        public int Get(ResourceType type) =>
            resources.TryGetValue(type, out int v) ? v : 0;

        public bool CanAfford(IEnumerable<ResourceAmount> costs)
        {
            foreach (var cost in costs)
                if (Get(cost.Type) < cost.Amount) return false;
            return true;
        }

        public bool CanAfford(ResourceAmount cost) => Get(cost.Type) >= cost.Amount;

        // ── Modifiers ─────────────────────────────────────────────────────────
        public void Add(ResourceType type, int amount)
        {
            resources[type] = Mathf.Max(0, Get(type) + amount);
            Core.EventBus.Publish(new Core.OnResourceChanged { Type = type, NewAmount = resources[type] });
        }

        public void Add(ResourceAmount ra) => Add(ra.Type, ra.Amount);

        public bool Spend(ResourceAmount cost)
        {
            if (!CanAfford(cost)) return false;
            resources[cost.Type] -= cost.Amount;
            Core.EventBus.Publish(new Core.OnResourceChanged { Type = cost.Type, NewAmount = resources[cost.Type] });
            return true;
        }

        public bool Spend(IEnumerable<ResourceAmount> costs)
        {
            if (!CanAfford(costs)) return false;
            foreach (var cost in costs) Spend(cost);
            return true;
        }

        // ── Weekly Income ─────────────────────────────────────────────────────
        /// <summary>
        /// Called at start of each new week. Adds income from all controlled mines/cities.
        /// </summary>
        public void ApplyWeeklyIncome(int goldIncome, int woodIncome, int stoneIncome, int crystalIncome)
        {
            Add(ResourceType.Gold,    goldIncome);
            Add(ResourceType.Wood,    woodIncome);
            Add(ResourceType.Stone,   stoneIncome);
            Add(ResourceType.Crystal, crystalIncome);
        }

        // ── Save / Load ───────────────────────────────────────────────────────
        public ResourceSnapshot ToSnapshot() => new()
        {
            Gold    = Get(ResourceType.Gold),
            Wood    = Get(ResourceType.Wood),
            Stone   = Get(ResourceType.Stone),
            Crystal = Get(ResourceType.Crystal),
        };

        public void FromSnapshot(ResourceSnapshot snap)
        {
            resources[ResourceType.Gold]    = snap.Gold;
            resources[ResourceType.Wood]    = snap.Wood;
            resources[ResourceType.Stone]   = snap.Stone;
            resources[ResourceType.Crystal] = snap.Crystal;
        }
    }
}
