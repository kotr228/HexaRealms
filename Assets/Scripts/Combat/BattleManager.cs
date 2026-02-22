using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace HexaRealms.Combat
{
    /// <summary>
    /// Coordinates a single combat encounter: spawning units, running turns,
    /// resolving combat calculations, and declaring a winner.
    /// </summary>
    public class BattleManager : MonoBehaviour
    {
        [Header("Battle Grid")]
        [SerializeField] private Grid.HexGrid battleGrid;

        [Header("Spawn Points")]
        [SerializeField] private Transform[] playerSpawnPoints;
        [SerializeField] private Transform[] enemySpawnPoints;

        private TurnManager turnManager = new();
        private BattleSetupData currentSetup;
        private bool isBattleActive;

        public Grid.HexGrid BattleGrid => battleGrid;
        public TurnManager  TurnManager => turnManager;
        public bool         IsBattleActive => isBattleActive;

        // ── Setup ─────────────────────────────────────────────────────────────
        public void SetupBattle(BattleSetupData setup)
        {
            currentSetup = setup;
        }

        public void StartBattle()
        {
            isBattleActive = true;
            battleGrid.GenerateGrid();
            SpawnUnits();

            var allUnits = GetAllBattleUnits();
            turnManager.BuildQueue(allUnits);

            Core.EventBus.Publish(new Core.OnBattleStarted { Setup = currentSetup });
            turnManager.BeginTurn();
        }

        public void Tick()
        {
            // AI unit logic is ticked here when it's an AI-controlled turn
            var active = turnManager.ActiveUnit;
            if (active != null && !active.IsPlayerOwned && isBattleActive)
                Units.AI.BattleAI.TakeTurn(active, this);
        }

        public void EndBattle()
        {
            isBattleActive = false;
        }

        // ── Combat Actions ────────────────────────────────────────────────────
        /// <summary>
        /// Execute a melee or ranged attack from attacker → target stack.
        /// Returns (damage dealt, counter-attack damage).
        /// </summary>
        public (int damage, int counterDamage) ExecuteAttack(Units.UnitBase attacker, Units.UnitBase target)
        {
            if (!attacker.IsAlive || !target.IsAlive) return (0, 0);

            int damage = CalculateDamage(attacker, target);
            damage     = ApplyLuckModifier(damage, attacker.Stats.Luck);

            // Trigger attacker abilities
            foreach (var abilityData in attacker.Data.Abilities ?? System.Array.Empty<Data.ScriptableObjects.UnitAbilityData>())
            {
                var ability = new CombatAbility(abilityData);
                ability.OnUnitAttacks(attacker, target, damage);
            }

            int dealt = target.TakeDamage(damage, attacker.Data.DamageType);
            Core.EventBus.Publish(new Core.OnUnitAttacked { Attacker = attacker, Target = target, Damage = dealt });

            attacker.PlayAttackAnimation();
            attacker.HasActedThisTurn = true;
            turnManager.CheckMorale(attacker);

            // Counter-attack (if target survives, has not acted, and ability doesn't prevent it)
            int counterDealt = 0;
            bool canCounter  = target.IsAlive && !target.HasActedThisTurn && !attacker.Data.Abilities
                                   .Any(a => a != null && a.IgnoresCounterAttack);
            if (canCounter)
            {
                int counterDmg = CalculateDamage(target, attacker);
                counterDealt   = attacker.TakeDamage(counterDmg, target.Data.DamageType);
                target.HasActedThisTurn = true;
            }

            CheckBattleEnd();
            return (dealt, counterDealt);
        }

        public void MoveUnit(Units.UnitBase unit, Grid.HexCell destination)
        {
            var from = unit.OccupiedCell;
            unit.PlaceOnCell(destination);
            Core.EventBus.Publish(new Core.OnUnitMoved { Unit = unit, From = from, To = destination });
        }

        // ── Win Condition ─────────────────────────────────────────────────────
        private void CheckBattleEnd()
        {
            bool playerAlive = GetAllBattleUnits().Any(u => u.IsPlayerOwned  && u.IsAlive);
            bool enemyAlive  = GetAllBattleUnits().Any(u => !u.IsPlayerOwned && u.IsAlive);

            if (!playerAlive || !enemyAlive)
            {
                isBattleActive = false;
                bool playerWon = playerAlive;
                Core.EventBus.Publish(new Core.OnBattleEnded { PlayerWon = playerWon });
                Core.GameManager.Instance.ReturnToWorldMap();
            }
        }

        // ── Damage Calculation ────────────────────────────────────────────────
        private int CalculateDamage(Units.UnitBase attacker, Units.UnitBase defender)
        {
            // HoMM-style formula: damage * count * attackRatio
            float baseDmg    = Random.Range(attacker.Stats.AttackMin, attacker.Stats.AttackMax + 1);
            float attackRatio = attacker.Stats.Attack > defender.Stats.Defence
                ? 1f + 0.05f * (attacker.Stats.Attack - defender.Stats.Defence)
                : 1f / (1f + 0.05f * (defender.Stats.Defence - attacker.Stats.Attack));
            attackRatio = Mathf.Clamp(attackRatio, 0.1f, 8f);

            int total = Mathf.RoundToInt(baseDmg * attacker.Stats.Count * attackRatio);

            // Terrain defence bonus
            if (defender.OccupiedCell != null)
                total = Mathf.RoundToInt(total * (1f - defender.OccupiedCell.DefenceBonus / 100f));

            return Mathf.Max(1, total);
        }

        private int ApplyLuckModifier(int damage, int luck)
        {
            if (luck > 0 && Random.value < luck * 0.1f) return damage * 2; // lucky hit
            if (luck < 0 && Random.value < -luck * 0.1f) return damage / 2; // unlucky
            return damage;
        }

        // ── Helpers ───────────────────────────────────────────────────────────
        private List<Units.UnitBase> GetAllBattleUnits() =>
            FindObjectsByType<Units.UnitBase>(FindObjectsSortMode.None)
                .Where(u => u.IsAlive).ToList();

        private void SpawnUnits()
        {
            if (currentSetup == null) return;
            var factory = Units.UnitFactory.Instance;
            if (factory == null) return;

            for (int i = 0; i < currentSetup.PlayerStacks.Count && i < playerSpawnPoints.Length; i++)
            {
                var cell = battleGrid.GetCellFromWorldPos(playerSpawnPoints[i].position);
                if (cell != null)
                    factory.CreateUnit(currentSetup.PlayerStacks[i].Data, currentSetup.PlayerStacks[i].Count, true, cell);
            }

            for (int i = 0; i < currentSetup.EnemyStacks.Count && i < enemySpawnPoints.Length; i++)
            {
                var cell = battleGrid.GetCellFromWorldPos(enemySpawnPoints[i].position);
                if (cell != null)
                    factory.CreateUnit(currentSetup.EnemyStacks[i].Data, currentSetup.EnemyStacks[i].Count, false, cell);
            }
        }
    }

    // ── Setup Data ────────────────────────────────────────────────────────────
    [System.Serializable]
    public class BattleSetupData
    {
        public Heroes.Hero           PlayerHero;
        public Heroes.Hero           EnemyHero;
        public List<UnitStackData>   PlayerStacks = new();
        public List<UnitStackData>   EnemyStacks  = new();
        public Grid.TerrainType      MapTerrain;
    }

    [System.Serializable]
    public class UnitStackData
    {
        public Data.ScriptableObjects.UnitData Data;
        public int Count;
    }
}
