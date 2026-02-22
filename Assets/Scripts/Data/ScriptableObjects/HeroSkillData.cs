using UnityEngine;

namespace HexaRealms.Data.ScriptableObjects
{
    [CreateAssetMenu(fileName = "HeroSkillData_New", menuName = "HexaRealms/Hero Skill Data")]
    public class HeroSkillData : ScriptableObject
    {
        [Header("Identity")]
        public string SkillName;
        [TextArea(2, 4)]
        public string Description;
        public Sprite Icon;
        public Heroes.SkillCategory Category;

        [Header("Bonuses per Skill Level (Basic/Advanced/Expert)")]
        [Tooltip("Added to hero Attack per level")]
        public int AttackPerLevel     = 0;
        [Tooltip("Added to hero Defence per level")]
        public int DefencePerLevel    = 0;
        [Tooltip("Added to hero Spell Power per level")]
        public int SpellPowerPerLevel = 0;
        [Tooltip("Added to hero Knowledge per level")]
        public int KnowledgePerLevel  = 0;
        [Tooltip("World map movement points bonus per level")]
        public int MovementPerLevel   = 0;

        [Header("Special")]
        [TextArea(1, 3)]
        public string SpecialEffectDescription;
        public bool UnlocksAbility;
    }
}
