using UnityEngine;

namespace HexaRealms.Units
{
    /// <summary>
    /// Instantiates unit GameObjects from UnitData ScriptableObjects.
    /// Keeps all unit creation in one place so prefab wiring is centralised.
    /// </summary>
    public class UnitFactory : MonoBehaviour
    {
        private static UnitFactory instance;
        public static UnitFactory Instance => instance;

        private void Awake()
        {
            if (instance != null && instance != this) { Destroy(gameObject); return; }
            instance = this;
        }

        /// <summary>
        /// Spawn a unit stack on the given cell.
        /// </summary>
        public UnitBase CreateUnit(Data.ScriptableObjects.UnitData data, int count, bool playerOwned, Grid.HexCell cell)
        {
            if (data == null)
            {
                Debug.LogError("[UnitFactory] UnitData is null.");
                return null;
            }
            if (data.Prefab == null)
            {
                Debug.LogErrorFormat("[UnitFactory] Prefab missing on UnitData '{0}'.", data.name);
                return null;
            }

            var go   = Instantiate(data.Prefab, cell.transform.position, Quaternion.identity);
            var unit = go.GetComponent<UnitBase>();
            if (unit == null) unit = go.AddComponent<UnitBase>();

            unit.Initialize(data, count, playerOwned);
            unit.PlaceOnCell(cell);
            return unit;
        }

        /// <summary>
        /// Load UnitData from Resources folder by race/tier path convention:
        ///   "Units/{RaceType}/Tier{N}_{Grade}"
        /// </summary>
        public Data.ScriptableObjects.UnitData LoadUnitData(Races.RaceType race, Races.UnitTier tier, Races.UnitGrade grade = Races.UnitGrade.Base)
        {
            string path = $"Units/{race}/Tier{(int)tier}_{grade}";
            var data = Resources.Load<Data.ScriptableObjects.UnitData>(path);
            if (data == null)
                Debug.LogWarningFormat("[UnitFactory] No UnitData at Resources/{0}", path);
            return data;
        }
    }
}
