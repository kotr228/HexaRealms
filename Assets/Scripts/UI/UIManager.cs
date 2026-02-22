using System.Collections.Generic;
using UnityEngine;

namespace HexaRealms.UI
{
    public enum PanelType
    {
        MainMenu,
        WorldMap,
        Battle,
        City,
        Hero,
        EndGame,
    }

    /// <summary>
    /// Manages all UI panels. Shows/hides panels by type, keeps only one panel
    /// active at a time (unless explicitly stacked, e.g. Hero panel over WorldMap).
    /// </summary>
    public class UIManager : MonoBehaviour
    {
        [System.Serializable]
        private struct PanelEntry
        {
            public PanelType Type;
            public GameObject Panel;
        }

        [SerializeField] private PanelEntry[] panels;

        private readonly Dictionary<PanelType, GameObject> panelMap   = new();
        private readonly Stack<PanelType>                  panelStack = new();

        private void Awake()
        {
            foreach (var entry in panels)
            {
                panelMap[entry.Type] = entry.Panel;
                entry.Panel.SetActive(false);
            }
        }

        public void ShowPanel(PanelType type)
        {
            if (!panelMap.TryGetValue(type, out var panel)) return;
            panel.SetActive(true);
            panelStack.Push(type);
        }

        public void HidePanel(PanelType type)
        {
            if (panelMap.TryGetValue(type, out var panel))
                panel.SetActive(false);
        }

        public void HideAllPanels()
        {
            foreach (var panel in panelMap.Values)
                panel.SetActive(false);
            panelStack.Clear();
        }

        public void PopPanel()
        {
            if (panelStack.Count == 0) return;
            var top = panelStack.Pop();
            HidePanel(top);
        }

        public T GetPanel<T>(PanelType type) where T : Component
        {
            if (panelMap.TryGetValue(type, out var go))
                return go.GetComponent<T>();
            return null;
        }
    }
}
