using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace HexaRealms.UI.Panels
{
    /// <summary>
    /// HUD for the global world map: resources, day/week display, End Day button.
    /// Subscribes to resource change events to update displays in real-time.
    /// </summary>
    public class WorldMapHUD : MonoBehaviour
    {
        [Header("Resources")]
        [SerializeField] private TextMeshProUGUI goldLabel;
        [SerializeField] private TextMeshProUGUI woodLabel;
        [SerializeField] private TextMeshProUGUI stoneLabel;
        [SerializeField] private TextMeshProUGUI crystalLabel;

        [Header("Time")]
        [SerializeField] private TextMeshProUGUI dayLabel;
        [SerializeField] private TextMeshProUGUI weekLabel;

        [Header("Buttons")]
        [SerializeField] private Button endDayButton;
        [SerializeField] private Button mainMenuButton;

        private void Awake()
        {
            endDayButton.onClick.AddListener(OnEndDayClicked);
            mainMenuButton.onClick.AddListener(OnMainMenuClicked);
        }

        private void OnEnable()
        {
            Core.EventBus.Subscribe<Core.OnResourceChanged>(OnResourceChanged);
            RefreshAll();
        }

        private void OnDisable()
        {
            Core.EventBus.Unsubscribe<Core.OnResourceChanged>(OnResourceChanged);
        }

        private void OnResourceChanged(Core.OnResourceChanged evt) => RefreshAll();

        private void RefreshAll()
        {
            var rm = Core.GameManager.Instance?.ResourceManager;
            if (rm == null) return;

            goldLabel.text    = rm.Get(Economy.ResourceType.Gold).ToString("N0");
            woodLabel.text    = rm.Get(Economy.ResourceType.Wood).ToString();
            stoneLabel.text   = rm.Get(Economy.ResourceType.Stone).ToString();
            crystalLabel.text = rm.Get(Economy.ResourceType.Crystal).ToString();

            var wm = Core.GameManager.Instance?.WorldMapManager;
            if (wm == null) return;
            dayLabel.text  = $"Day {wm.Day}";
            weekLabel.text = $"Week {wm.Week}";
        }

        private void OnEndDayClicked()    => Core.GameManager.Instance?.WorldMapManager.EndDay();
        private void OnMainMenuClicked()  => Core.GameManager.Instance?.StartNewGame(); // or show confirm dialog
    }
}
