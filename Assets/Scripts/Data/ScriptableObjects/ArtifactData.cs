using UnityEngine;

namespace HexaRealms.Data.ScriptableObjects
{
    [CreateAssetMenu(fileName = "ArtifactData_New", menuName = "HexaRealms/Artifact Data")]
    public class ArtifactData : ScriptableObject
    {
        [Header("Identity")]
        public string ArtifactName;
        [TextArea(2, 4)]
        public string Description;
        public Sprite Icon;

        [Header("Classification")]
        public Heroes.ArtifactSlot   Slot;
        public Heroes.ArtifactRarity Rarity;

        [Header("Hero Stat Bonuses")]
        public int AttackBonus     = 0;
        public int DefenceBonus    = 0;
        public int SpellPowerBonus = 0;
        public int KnowledgeBonus  = 0;

        [Header("Unit Bonuses (applied to all stacks)")]
        public int UnitSpeedBonus    = 0;
        public int UnitAttackBonus   = 0;
        public int UnitDefenceBonus  = 0;

        [Header("Special Effects")]
        [TextArea(1, 3)]
        public string SpecialEffectDescription;

        [Header("Cost to purchase")]
        public Economy.ResourceAmount PurchaseCost;
    }
}
