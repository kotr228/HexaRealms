using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace HexaRealms.UI.Panels
{
    /// <summary>
    /// HUD for the city management screen.
    /// Displays the building tree and allows hiring units.
    /// </summary>
    public class CityHUD : MonoBehaviour
    {
        [Header("City Info")]
        [SerializeField] private TextMeshProUGUI cityNameLabel;
        [SerializeField] private TextMeshProUGUI raceLabel;

        [Header("Building List")]
        [SerializeField] private Transform      buildingListParent;
        [SerializeField] private GameObject     buildingEntryPrefab;

        [Header("Unit Hire")]
        [SerializeField] private Transform      unitListParent;
        [SerializeField] private GameObject     unitHireEntryPrefab;

        [Header("Navigation")]
        [SerializeField] private Button closeButton;

        private Cities.City currentCity;

        private void Awake()
        {
            closeButton.onClick.AddListener(() => Core.GameManager.Instance.ReturnToWorldMap());
        }

        public void Show(Cities.City city)
        {
            currentCity = city;
            cityNameLabel.text = city.CityName;
            raceLabel.text     = city.Race.ToString();
            RefreshBuildings();
            RefreshUnits();
        }

        // ── Buildings ─────────────────────────────────────────────────────────
        private void RefreshBuildings()
        {
            foreach (Transform child in buildingListParent) Destroy(child.gameObject);

            foreach (var building in currentCity.Buildings)
            {
                var entry = Instantiate(buildingEntryPrefab, buildingListParent);
                var label = entry.GetComponentInChildren<TextMeshProUGUI>();
                if (label != null)
                    label.text = $"{building.Data.BuildingName} {(building.IsBuilt ? "[Built]" : "[Build]")}";

                var btn = entry.GetComponentInChildren<Button>();
                if (btn != null)
                {
                    btn.interactable = !building.IsBuilt && building.CanBuild(currentCity);
                    var b = building; // capture for lambda
                    btn.onClick.AddListener(() =>
                    {
                        currentCity.TryBuild(b.Data);
                        RefreshBuildings();
                        RefreshUnits();
                    });
                }
            }
        }

        // ── Unit Hire ─────────────────────────────────────────────────────────
        private void RefreshUnits()
        {
            foreach (Transform child in unitListParent) Destroy(child.gameObject);

            foreach (var stack in currentCity.GarrisonStacks)
            {
                var entry = Instantiate(unitHireEntryPrefab, unitListParent);
                var labels = entry.GetComponentsInChildren<TextMeshProUGUI>();
                if (labels.Length > 0) labels[0].text = stack.Data.UnitName;
                if (labels.Length > 1) labels[1].text = $"Available: {stack.Count}";
            }
        }
    }
}
