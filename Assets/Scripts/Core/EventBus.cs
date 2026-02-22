using System;
using System.Collections.Generic;

namespace HexaRealms.Core
{
    /// <summary>
    /// Decoupled event system. Systems publish events and subscribe without
    /// direct references to each other, keeping the architecture modular.
    /// </summary>
    public static class EventBus
    {
        private static readonly Dictionary<Type, List<Delegate>> handlers = new();

        public static void Subscribe<T>(Action<T> handler)
        {
            var type = typeof(T);
            if (!handlers.ContainsKey(type))
                handlers[type] = new List<Delegate>();
            handlers[type].Add(handler);
        }

        public static void Unsubscribe<T>(Action<T> handler)
        {
            var type = typeof(T);
            if (handlers.TryGetValue(type, out var list))
                list.Remove(handler);
        }

        public static void Publish<T>(T eventData)
        {
            var type = typeof(T);
            if (!handlers.TryGetValue(type, out var list)) return;
            foreach (var del in list.ToArray())
                (del as Action<T>)?.Invoke(eventData);
        }

        public static void Clear()
        {
            handlers.Clear();
        }
    }

    // ──────────────────────────────────────────────
    //  Game-wide event definitions
    // ──────────────────────────────────────────────

    public struct OnTurnStarted      { public Units.UnitBase Unit; }
    public struct OnTurnEnded        { public Units.UnitBase Unit; }
    public struct OnUnitDied         { public Units.UnitBase Unit; public Units.UnitBase Killer; }
    public struct OnUnitMoved        { public Units.UnitBase Unit; public Grid.HexCell From; public Grid.HexCell To; }
    public struct OnUnitAttacked     { public Units.UnitBase Attacker; public Units.UnitBase Target; public int Damage; }
    public struct OnBattleStarted    { public Combat.BattleSetupData Setup; }
    public struct OnBattleEnded      { public bool PlayerWon; }
    public struct OnResourceChanged  { public Economy.ResourceType Type; public int NewAmount; }
    public struct OnHeroLevelUp      { public Heroes.Hero Hero; public int NewLevel; }
    public struct OnBuildingBuilt    { public Cities.Building Building; public Cities.City City; }
    public struct OnHeroEnteredCell  { public Heroes.Hero Hero; public Grid.HexCell Cell; }
}
