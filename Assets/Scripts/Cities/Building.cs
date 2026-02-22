using UnityEngine;

namespace HexaRealms.Cities
{
    /// <summary>
    /// Runtime instance of a constructed building inside a City.
    /// Tracks whether it is built and applies its bonuses to the owning city.
    /// </summary>
    [System.Serializable]
    public class Building
    {
        public Data.ScriptableObjects.BuildingData Data;
        public bool IsBuilt;

        public Building(Data.ScriptableObjects.BuildingData data)
        {
            Data    = data;
            IsBuilt = false;
        }

        public bool CanBuild(City city)
        {
            if (IsBuilt) return false;
            if (!Core.GameManager.Instance.ResourceManager.CanAfford(Data.BuildCost)) return false;

            foreach (var prereq in Data.RequiredBuildings)
                if (!city.IsBuildingConstructed(prereq)) return false;

            return true;
        }

        public bool Build(City city)
        {
            if (!CanBuild(city)) return false;

            Core.GameManager.Instance.ResourceManager.Spend(Data.BuildCost);
            IsBuilt = true;
            Core.EventBus.Publish(new Core.OnBuildingBuilt { Building = this, City = city });
            Debug.Log($"[Building] Built '{Data.BuildingName}' in {city.CityName}");
            return true;
        }
    }
}
