namespace HexaRealms.Core
{
    /// <summary>
    /// Simple push-based state machine for top-level game flow.
    /// States: MainMenu → WorldMap ↔ Battle / City / HeroMenu.
    /// </summary>
    public class GameStateMachine
    {
        private IGameState currentState;

        public void Initialize(IGameState initialState)
        {
            currentState = initialState;
            currentState.OnEnter();
        }

        public void ChangeState(IGameState newState)
        {
            currentState?.OnExit();
            currentState = newState;
            currentState.OnEnter();
        }

        public void Update()
        {
            currentState?.OnUpdate();
        }
    }

    public interface IGameState
    {
        void OnEnter();
        void OnUpdate();
        void OnExit();
    }
}

// ──────────────────────────────────────────────
//  Concrete states (thin shells — delegate to managers)
// ──────────────────────────────────────────────
namespace HexaRealms.Core.States
{
    public class MainMenuState : IGameState
    {
        private readonly GameStateMachine machine;
        public MainMenuState(GameStateMachine machine) => this.machine = machine;
        public void OnEnter()  => GameManager.Instance.UIManager.ShowPanel(UI.PanelType.MainMenu);
        public void OnUpdate() { }
        public void OnExit()   => GameManager.Instance.UIManager.HidePanel(UI.PanelType.MainMenu);
    }

    public class WorldMapState : IGameState
    {
        private readonly GameStateMachine machine;
        public WorldMapState(GameStateMachine machine) => this.machine = machine;
        public void OnEnter()  { GameManager.Instance.WorldMapManager.Activate(); GameManager.Instance.UIManager.ShowPanel(UI.PanelType.WorldMap); }
        public void OnUpdate() => GameManager.Instance.WorldMapManager.Tick();
        public void OnExit()   { GameManager.Instance.WorldMapManager.Deactivate(); GameManager.Instance.UIManager.HidePanel(UI.PanelType.WorldMap); }
    }

    public class BattleState : IGameState
    {
        private readonly GameStateMachine machine;
        public BattleState(GameStateMachine machine) => this.machine = machine;
        public void OnEnter()  { GameManager.Instance.BattleManager.StartBattle(); GameManager.Instance.UIManager.ShowPanel(UI.PanelType.Battle); }
        public void OnUpdate() => GameManager.Instance.BattleManager.Tick();
        public void OnExit()   { GameManager.Instance.BattleManager.EndBattle(); GameManager.Instance.UIManager.HidePanel(UI.PanelType.Battle); }
    }

    public class CityState : IGameState
    {
        private readonly GameStateMachine machine;
        private readonly Cities.City city;
        public CityState(GameStateMachine machine, Cities.City city) { this.machine = machine; this.city = city; }
        public void OnEnter()  => GameManager.Instance.UIManager.ShowPanel(UI.PanelType.City);
        public void OnUpdate() { }
        public void OnExit()   => GameManager.Instance.UIManager.HidePanel(UI.PanelType.City);
    }
}
