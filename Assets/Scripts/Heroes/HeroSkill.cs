using UnityEngine;

namespace HexaRealms.Heroes
{
    public enum SkillCategory
    {
        Combat,     // бойові: атака, захист, тактика
        Magic,      // магія: сила закляттів, знання
        Economy,    // економіка: логістика, дипломатія
        Leadership, // командування: лідерство, удача, мораль
        Scouting,   // розвідка: патруль, пошук
    }

    public enum SkillLevel
    {
        Basic    = 1,
        Advanced = 2,
        Expert   = 3,
    }

    /// <summary>
    /// A single hero skill slot — pairs a SkillData definition with its learned level.
    /// </summary>
    [System.Serializable]
    public class HeroSkill
    {
        public Data.ScriptableObjects.HeroSkillData Data;
        public SkillLevel Level = SkillLevel.Basic;

        public HeroSkill(Data.ScriptableObjects.HeroSkillData data, SkillLevel level = SkillLevel.Basic)
        {
            Data  = data;
            Level = level;
        }

        public void ApplyToHero(Hero hero)
        {
            if (Data == null) return;
            int mult = (int)Level;
            hero.Stats.Attack      += Data.AttackPerLevel     * mult;
            hero.Stats.Defence     += Data.DefencePerLevel    * mult;
            hero.Stats.SpellPower  += Data.SpellPowerPerLevel * mult;
            hero.Stats.Knowledge   += Data.KnowledgePerLevel  * mult;
            hero.Stats.MovementBonus += Data.MovementPerLevel * mult;
        }

        public void RemoveFromHero(Hero hero)
        {
            if (Data == null) return;
            int mult = (int)Level;
            hero.Stats.Attack      -= Data.AttackPerLevel     * mult;
            hero.Stats.Defence     -= Data.DefencePerLevel    * mult;
            hero.Stats.SpellPower  -= Data.SpellPowerPerLevel * mult;
            hero.Stats.Knowledge   -= Data.KnowledgePerLevel  * mult;
            hero.Stats.MovementBonus -= Data.MovementPerLevel * mult;
        }
    }
}
