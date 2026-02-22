using System.Collections.Generic;
using UnityEngine;

namespace HexaRealms.Heroes
{
    /// <summary>
    /// A Hero that moves on the world map, commands unit stacks in battle,
    /// gains experience and levels up, learns skills and equips artifacts.
    /// </summary>
    public class Hero : MonoBehaviour
    {
        // ── Data ──────────────────────────────────────────────────────────────
        [SerializeField] private Data.ScriptableObjects.HeroData heroData;

        // ── Runtime State ─────────────────────────────────────────────────────
        public HeroStats Stats = new();
        public HeroInventory Inventory { get; private set; } = new();
        public List<HeroSkill> LearnedSkills { get; private set; } = new();
        public List<Combat.UnitStackData> Army { get; private set; } = new();

        [Header("Progression")]
        public int  Level      = 1;
        public int  Experience = 0;
        public bool IsPlayerHero = true;

        [Header("World Map")]
        public int MovementPointsMax     = 2000;
        public int MovementPointsRemaining;
        public Grid.HexCell CurrentCell;

        // ── Properties ────────────────────────────────────────────────────────
        public Data.ScriptableObjects.HeroData Data => heroData;
        public string HeroName => heroData != null ? heroData.HeroName : "Unknown";

        // ── Initialisation ────────────────────────────────────────────────────
        private void Awake()
        {
            Inventory.Initialize(this);
        }

        public void Initialize(Data.ScriptableObjects.HeroData data, bool playerHero)
        {
            heroData                  = data;
            IsPlayerHero              = playerHero;
            Stats.Attack              = data.BaseAttack;
            Stats.Defence             = data.BaseDefence;
            Stats.SpellPower          = data.BaseSpellPower;
            Stats.Knowledge           = data.BaseKnowledge;
            MovementPointsMax         = data.BaseMovement;
            MovementPointsRemaining   = MovementPointsMax;
        }

        // ── Movement ─────────────────────────────────────────────────────────
        public bool TryMove(Grid.HexCell destination, List<Grid.HexCell> path)
        {
            if (path == null || path.Count == 0) return false;

            int cost = CalculateMovementCost(path);
            if (cost > MovementPointsRemaining) return false;

            MovementPointsRemaining -= cost;
            CurrentCell = destination;
            transform.position = destination.transform.position;
            Core.EventBus.Publish(new Core.OnHeroEnteredCell { Hero = this, Cell = destination });
            return true;
        }

        private int CalculateMovementCost(List<Grid.HexCell> path)
        {
            int cost = 0;
            foreach (var cell in path) cost += cell.MovementCost * 100; // base 100 per cell
            cost -= Stats.MovementBonus * path.Count;
            return Mathf.Max(cost, path.Count * 50);
        }

        public void RestoreMovement() => MovementPointsRemaining = MovementPointsMax + Stats.MovementBonus * 100;

        // ── Experience & Levelling ────────────────────────────────────────────
        private static readonly int[] ExpThresholds = { 0, 1000, 2000, 3200, 4600, 6200, 8000, 10000, 12200, 14700 };

        public void GainExperience(int amount)
        {
            Experience += amount;
            while (Level < ExpThresholds.Length && Experience >= ExpThresholds[Level])
                LevelUp();
        }

        private void LevelUp()
        {
            Level++;
            // Base stats grow on level-up
            Stats.Attack    += heroData != null ? heroData.AttackGrowth    : 0;
            Stats.Defence   += heroData != null ? heroData.DefenceGrowth   : 0;
            Stats.SpellPower += heroData != null ? heroData.SpellPowerGrowth : 0;
            Stats.Knowledge += heroData != null ? heroData.KnowledgeGrowth : 0;

            Core.EventBus.Publish(new Core.OnHeroLevelUp { Hero = this, NewLevel = Level });
            Debug.Log($"[Hero] {HeroName} levelled up to {Level}!");
        }

        // ── Skills ────────────────────────────────────────────────────────────
        public bool LearnSkill(Data.ScriptableObjects.HeroSkillData skillData, SkillLevel level = SkillLevel.Basic)
        {
            var existing = LearnedSkills.Find(s => s.Data == skillData);
            if (existing != null)
            {
                if (existing.Level >= SkillLevel.Expert) return false;
                existing.RemoveFromHero(this);
                existing.Level = existing.Level + 1;
                existing.ApplyToHero(this);
                return true;
            }

            if (LearnedSkills.Count >= 8) return false; // max 8 skills

            var skill = new HeroSkill(skillData, level);
            LearnedSkills.Add(skill);
            skill.ApplyToHero(this);
            return true;
        }

        // ── Army ──────────────────────────────────────────────────────────────
        public bool AddUnitStack(Data.ScriptableObjects.UnitData unitData, int count)
        {
            if (Army.Count >= 7) return false; // 7 stacks max
            Army.Add(new Combat.UnitStackData { Data = unitData, Count = count });
            return true;
        }

        public void RemoveUnitStack(Combat.UnitStackData stack) => Army.Remove(stack);

        // ── Save ──────────────────────────────────────────────────────────────
        public HeroSaveData ToSaveData() => new()
        {
            HeroDataPath = heroData != null ? heroData.name : "",
            Level        = Level,
            Experience   = Experience,
            AttackStat   = Stats.Attack,
            DefenceStat  = Stats.Defence,
        };
    }

    [System.Serializable]
    public class HeroStats
    {
        public int Attack;
        public int Defence;
        public int SpellPower;
        public int Knowledge;
        public int MovementBonus; // extra movement per day (in raw points)
        public int Morale;
        public int Luck;

        public int MaxMana => Knowledge * 10;
    }

    [System.Serializable]
    public class HeroSaveData
    {
        public string HeroDataPath;
        public int    Level;
        public int    Experience;
        public int    AttackStat;
        public int    DefenceStat;
    }
}
