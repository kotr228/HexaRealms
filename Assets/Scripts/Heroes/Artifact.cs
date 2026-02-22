using System;
using UnityEngine;

namespace HexaRealms.Heroes
{
    public enum ArtifactSlot
    {
        Helmet,
        Armor,
        Weapon,
        Shield,
        Boots,
        Ring,
        Amulet,
        Misc,
    }

    public enum ArtifactRarity
    {
        Common,
        Uncommon,
        Rare,
        Epic,
        Legendary,
    }

    /// <summary>
    /// Runtime artifact instance carried in a hero's inventory.
    /// Holds a reference to its static data and whether it is equipped.
    /// </summary>
    [Serializable]
    public class Artifact
    {
        public Data.ScriptableObjects.ArtifactData Data;
        public bool IsEquipped;

        public Artifact(Data.ScriptableObjects.ArtifactData data)
        {
            Data       = data;
            IsEquipped = false;
        }

        /// <summary>Apply stat bonuses to the hero when equipped.</summary>
        public void Equip(Hero hero)
        {
            if (IsEquipped || Data == null) return;
            IsEquipped = true;

            hero.Stats.Attack   += Data.AttackBonus;
            hero.Stats.Defence  += Data.DefenceBonus;
            hero.Stats.SpellPower += Data.SpellPowerBonus;
            hero.Stats.Knowledge  += Data.KnowledgeBonus;
        }

        /// <summary>Remove stat bonuses from the hero when unequipped.</summary>
        public void Unequip(Hero hero)
        {
            if (!IsEquipped || Data == null) return;
            IsEquipped = false;

            hero.Stats.Attack   -= Data.AttackBonus;
            hero.Stats.Defence  -= Data.DefenceBonus;
            hero.Stats.SpellPower -= Data.SpellPowerBonus;
            hero.Stats.Knowledge  -= Data.KnowledgeBonus;
        }
    }
}
