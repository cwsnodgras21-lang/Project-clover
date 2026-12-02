using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace ProjectClover
{
    public static class CloverSaveSystem
    {
        [Serializable]
        public sealed class SaveData
        {
            public int version = 1;
            public bool questAccepted;
            public bool rewardClaimed;
            public bool berryQuestAccepted;
            public bool berryRewardClaimed;
            public List<string> collectedClovers = new();
            public bool hasPlayerPosition;
            public float playerX, playerY, playerZ;
        }

        static SaveData current;
        static string pathOverride;
        public static string SavePath => string.IsNullOrEmpty(pathOverride) ? Path.Combine(Application.persistentDataPath, "clover-save-v1.json") : pathOverride;
        public static SaveData Current => current ??= LoadFromDisk();

        static SaveData LoadFromDisk()
        {
            try
            {
                if (!File.Exists(SavePath)) return new SaveData();
                var loaded = JsonUtility.FromJson<SaveData>(File.ReadAllText(SavePath));
                if (loaded == null || loaded.version != 1) return new SaveData();
                loaded.collectedClovers ??= new List<string>();
                return loaded;
            }
            catch (Exception exception)
            {
                Debug.LogWarning($"Could not load Clover save: {exception.Message}");
                return new SaveData();
            }
        }

        public static void Save()
        {
            try
            {
                var directory = Path.GetDirectoryName(SavePath); if (!string.IsNullOrEmpty(directory)) Directory.CreateDirectory(directory);
                var temporary = SavePath + ".tmp";
                File.WriteAllText(temporary, JsonUtility.ToJson(Current, true));
                if (File.Exists(SavePath)) File.Delete(SavePath);
                File.Move(temporary, SavePath);
            }
            catch (Exception exception) { Debug.LogWarning($"Could not save Clover progress: {exception.Message}"); }
        }

        public static int CountWithPrefix(string prefix)
        {
            var count = 0;
            var list = Current.collectedClovers;
            for (var i = 0; i < list.Count; i++)
                if (!string.IsNullOrEmpty(list[i]) && list[i].StartsWith(prefix)) count++;
            return count;
        }
        public static bool HasCollected(string id) => !string.IsNullOrEmpty(id) && Current.collectedClovers.Contains(id);
        public static void MarkCollected(string id)
        {
            if (string.IsNullOrEmpty(id) || Current.collectedClovers.Contains(id)) return;
            Current.collectedClovers.Add(id); Save();
        }
        public static void SavePlayerPosition(Vector3 position)
        {
            Current.hasPlayerPosition = true; Current.playerX = position.x; Current.playerY = position.y; Current.playerZ = position.z; Save();
        }
        public static Vector3 SavedPlayerPosition => new(Current.playerX, Current.playerY, Current.playerZ);

        public static void UseStoragePath(string path, bool deleteExisting = false)
        {
            pathOverride = path; current = null;
            if (deleteExisting && File.Exists(SavePath)) File.Delete(SavePath);
        }
        public static void Reload() { current = null; }
        public static void DeleteSave()
        {
            try { if (File.Exists(SavePath)) File.Delete(SavePath); }
            catch (Exception exception) { Debug.LogWarning($"Could not delete Clover save: {exception.Message}"); }
            current = new SaveData();
        }
    }
}
