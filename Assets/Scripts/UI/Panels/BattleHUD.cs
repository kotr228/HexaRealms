using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace HexaRealms.UI.Panels
{
    /// <summary>
    /// HUD displayed during battle: turn queue, selected unit info,
    /// action buttons (Attack, Move, Defend, Wait, Spell).
    /// </summary>
    public class BattleHUD : MonoBehaviour
    {
        [Header("Turn Info")]
        [SerializeField] private TextMeshProUGUI roundLabel;
        [SerializeField] private TextMeshProUGUI activeUnitLabel;
        [SerializeField] private Image           activeUnitPortrait;

        [Header("Selected Unit Info")]
        [SerializeField] private TextMeshProUGUI selectedUnitName;
        [SerializeField] private TextMeshProUGUI selectedUnitHp;
        [SerializeField] private TextMeshProUGUI selectedUnitCount;
        [SerializeField] private Image           selectedUnitPortrait;

        [Header("Action Buttons")]
        [SerializeField] private Button defendButton;
        [SerializeField] private Button waitButton;
        [SerializeField] private Button surrenderButton;
        [SerializeField] private Button castSpellButton;

        [Header("Hero Panels")]
        [SerializeField] private Image playerHeroPortrait;
        [SerializeField] private Image enemyHeroPortrait;

        private Combat.BattleManager battleManager;

        private void Awake()
        {
            defendButton.onClick.AddListener(OnDefendClicked);
            waitButton.onClick.AddListener(OnWaitClicked);
            surrenderButton.onClick.AddListener(OnSurrenderClicked);
        }

        private void OnEnable()
        {
            Core.EventBus.Subscribe<Core.OnTurnStarted>(OnTurnStarted);
            Core.EventBus.Subscribe<Core.OnUnitAttacked>(OnUnitAttacked);
        }

        private void OnDisable()
        {
            Core.EventBus.Unsubscribe<Core.OnTurnStarted>(OnTurnStarted);
            Core.EventBus.Unsubscribe<Core.OnUnitAttacked>(OnUnitAttacked);
        }

        public void Initialize(Combat.BattleManager bm)
        {
            battleManager = bm;
        }

        // ── Refresh ───────────────────────────────────────────────────────────
        private void OnTurnStarted(Core.OnTurnStarted evt)
        {
            roundLabel.text      = $"Round {battleManager.TurnManager.RoundNumber}";
            activeUnitLabel.text = evt.Unit.Data.UnitName;
            if (evt.Unit.Data.Portrait != null)
                activeUnitPortrait.sprite = evt.Unit.Data.Portrait;
        }

        private void OnUnitAttacked(Core.OnUnitAttacked evt)
        {
            // Could show floating damage numbers — delegate to a separate DamagePopup system
        }

        public void ShowSelectedUnit(Units.UnitBase unit)
        {
            if (unit == null) return;
            selectedUnitName.text  = unit.Data.UnitName;
            selectedUnitHp.text    = $"HP: {unit.Stats.TotalCurrentHp}/{unit.Stats.TotalMaxHp}";
            selectedUnitCount.text = $"×{unit.Stats.Count}";
            if (unit.Data.Portrait != null)
                selectedUnitPortrait.sprite = unit.Data.Portrait;
        }

        // ── Button Handlers ───────────────────────────────────────────────────
        private void OnDefendClicked()
        {
            battleManager.TurnManager.ActiveUnit?.Defend();
            battleManager.TurnManager.EndTurn();
        }

        private void OnWaitClicked()   => battleManager.TurnManager.Wait();
        private void OnSurrenderClicked() => Core.GameManager.Instance.ReturnToWorldMap();
    }
}
