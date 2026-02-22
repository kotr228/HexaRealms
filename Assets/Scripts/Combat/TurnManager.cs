using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace HexaRealms.Combat
{
    /// <summary>
    /// Manages the turn order queue for a battle.
    /// Units act in descending Initiative order; ties broken by unit ID.
    /// Supports "wait" (defer to end of round) and morale double-turns.
    /// </summary>
    public class TurnManager
    {
        private List<Units.UnitBase> turnQueue  = new();
        private int currentIndex               = 0;
        private int roundNumber                = 0;

        public int  RoundNumber    => roundNumber;
        public Units.UnitBase ActiveUnit => turnQueue.Count > 0 ? turnQueue[currentIndex] : null;

        // ── Initialisation ────────────────────────────────────────────────────
        public void BuildQueue(IEnumerable<Units.UnitBase> allUnits)
        {
            turnQueue = allUnits
                .Where(u => u != null && u.IsAlive)
                .OrderByDescending(u => u.Stats.Initiative)
                .ThenBy(u => u.GetInstanceID())
                .ToList();
            currentIndex = 0;
            roundNumber  = 1;
        }

        // ── Turn Progression ──────────────────────────────────────────────────
        public void BeginTurn()
        {
            CleanDeadUnits();
            if (turnQueue.Count == 0) return;

            ActiveUnit.OnTurnStart();
            Core.EventBus.Publish(new Core.OnTurnStarted { Unit = ActiveUnit });
        }

        public void EndTurn()
        {
            if (ActiveUnit != null)
                Core.EventBus.Publish(new Core.OnTurnEnded { Unit = ActiveUnit });

            currentIndex++;
            if (currentIndex >= turnQueue.Count)
                StartNewRound();
            else
                BeginTurn();
        }

        /// <summary>Active unit defers its turn to the end of the current round.</summary>
        public void Wait()
        {
            if (turnQueue.Count == 0) return;
            var unit = turnQueue[currentIndex];
            turnQueue.RemoveAt(currentIndex);
            turnQueue.Add(unit);
            // Don't advance index — next unit slides into current position
            BeginTurn();
        }

        // ── Morale ────────────────────────────────────────────────────────────
        /// <summary>High morale grants an immediate extra turn.</summary>
        public void CheckMorale(Units.UnitBase unit)
        {
            if (unit.Stats.Morale >= 3 && Random.value < 0.25f)
            {
                Debug.Log($"[TurnManager] {unit.Data.UnitName} gets a morale bonus turn!");
                // Insert same unit again right after current position
                turnQueue.Insert(currentIndex + 1, unit);
            }
        }

        // ── Internal ─────────────────────────────────────────────────────────
        private void StartNewRound()
        {
            roundNumber++;
            BuildQueue(turnQueue); // re-sort surviving units
        }

        private void CleanDeadUnits()
        {
            int removed = turnQueue.RemoveAll(u => u == null || !u.IsAlive);
            if (removed > 0 && currentIndex >= turnQueue.Count)
                currentIndex = 0;
        }
    }
}
