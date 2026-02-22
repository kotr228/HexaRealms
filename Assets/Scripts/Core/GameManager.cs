using UnityEngine;

namespace HexaRealms.Core
{
    /// <summary>
    /// Central game manager. Singleton that bootstraps all major subsystems
    /// and coordinates transitions between game states.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [Header("Subsystem References")]
        [SerializeField] private Economy.ResourceManager resourceManager;
        [SerializeField] private Grid.HexGrid hexGrid;
        [SerializeField] private WorldMap.WorldMapManager worldMapManager;
        [SerializeField] private Combat.BattleManager battleManager;
        [SerializeField] private UI.UIManager uiManager;

        public Economy.ResourceManager ResourceManager => resourceManager;
        public Grid.HexGrid HexGrid => hexGrid;
        public WorldMap.WorldMapManager WorldMapManager => worldMapManager;
        public Combat.BattleManager BattleManager => battleManager;
        public UI.UIManager UIManager => uiManager;

        private GameStateMachine stateMachine;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            Initialize();
        }

        private void Initialize()
        {
            stateMachine = new GameStateMachine();
            stateMachine.Initialize(new States.MainMenuState(stateMachine));
        }

        private void Update()
        {
            stateMachine?.Update();
        }

        public void StartNewGame()
        {
            resourceManager.ResetResources();
            stateMachine.ChangeState(new States.WorldMapState(stateMachine));
        }

        public void EnterBattle(Combat.BattleSetupData setupData)
        {
            battleManager.SetupBattle(setupData);
            stateMachine.ChangeState(new States.BattleState(stateMachine));
        }

        public void ReturnToWorldMap()
        {
            stateMachine.ChangeState(new States.WorldMapState(stateMachine));
        }

        public void OpenCity(Cities.City city)
        {
            stateMachine.ChangeState(new States.CityState(stateMachine, city));
        }

        public void QuitGame()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
