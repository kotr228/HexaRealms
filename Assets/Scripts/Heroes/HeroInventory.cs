using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace HexaRealms.Heroes
{
    /// <summary>
    /// Manages a hero's artifact collection (backpack + equipped slots).
    /// Max one artifact per slot type; unlimited backpack.
    /// </summary>
    [System.Serializable]
    public class HeroInventory
    {
        private Hero owner;
        private readonly Dictionary<ArtifactSlot, Artifact> equipped = new();
        private readonly List<Artifact> backpack = new();

        public IReadOnlyDictionary<ArtifactSlot, Artifact> Equipped => equipped;
        public IReadOnlyList<Artifact>                       Backpack => backpack;

        public void Initialize(Hero hero) => owner = hero;

        public bool Equip(Artifact artifact)
        {
            if (artifact == null || artifact.IsEquipped) return false;

            // Unequip existing in that slot
            if (equipped.TryGetValue(artifact.Data.Slot, out var existing))
                Unequip(existing);

            artifact.Equip(owner);
            equipped[artifact.Data.Slot] = artifact;
            backpack.Remove(artifact);
            return true;
        }

        public bool Unequip(Artifact artifact)
        {
            if (artifact == null || !artifact.IsEquipped) return false;
            artifact.Unequip(owner);
            equipped.Remove(artifact.Data.Slot);
            backpack.Add(artifact);
            return true;
        }

        public void AddToBackpack(Artifact artifact)
        {
            if (artifact != null && !backpack.Contains(artifact))
                backpack.Add(artifact);
        }

        public void RemoveFromBackpack(Artifact artifact) => backpack.Remove(artifact);

        public Artifact GetEquipped(ArtifactSlot slot) =>
            equipped.TryGetValue(slot, out var a) ? a : null;

        public List<Artifact> GetAllArtifacts()
        {
            var all = new List<Artifact>(equipped.Values);
            all.AddRange(backpack);
            return all;
        }
    }
}
