using System.IO;
using UnityEngine;

namespace HexaRealms.Core
{
    /// <summary>
    /// JSON-based save/load system. Serialises a GameSaveData snapshot
    /// and writes it to the persistent data path.
    /// </summary>
    public static class SaveSystem
    {
        private const string SaveFileName = "hexarealms_save.json";
        private static string SavePath => Path.Combine(Application.persistentDataPath, SaveFileName);

        public static void Save(GameSaveData data)
        {
            string json = JsonUtility.ToJson(data, prettyPrint: true);
            File.WriteAllText(SavePath, json);
            Debug.Log($"[SaveSystem] Game saved → {SavePath}");
        }

        public static GameSaveData Load()
        {
            if (!File.Exists(SavePath))
            {
                Debug.LogWarning("[SaveSystem] No save file found.");
                return null;
            }
            string json = File.ReadAllText(SavePath);
            return JsonUtility.FromJson<GameSaveData>(json);
        }

        public static bool SaveExists() => File.Exists(SavePath);

        public static void DeleteSave()
        {
            if (File.Exists(SavePath))
                File.Delete(SavePath);
        }
    }

    [System.Serializable]
    public class GameSaveData
    {
        public int               PlayTimeSeconds;
        public Economy.ResourceSnapshot Resources;
        public Heroes.HeroSaveData[]    Heroes;
        public Cities.CitySaveData[]    Cities;
        public WorldMap.WorldMapSaveData WorldMap;
    }
}
