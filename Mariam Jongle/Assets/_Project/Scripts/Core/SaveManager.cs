using UnityEngine;
using System;
using System.Collections.Generic;
using System.Text;
using MariamJongle.Data;

namespace MariamJongle.Core
{
    /// <summary>
    /// Manages save/load of all game state to PlayerPrefs as JSON.
    /// Provides checksum validation and export/import for future cloud sync.
    /// </summary>
    public class SaveManager : PersistentSingleton<SaveManager>
    {
        private const string SAVE_KEY = "SaveData";

        [Serializable]
        public class SaveData
        {
            public int cauris;
            public int highScore;
            public int lives;
            public int totalGames;
            public List<LevelStarEntry> levelStars = new List<LevelStarEntry>();
            public List<string> ownedEquipment = new List<string>();
            public List<EquippedEntry> equippedItems = new List<EquippedEntry>();
            public float musicVolume;
            public float sfxVolume;
            public bool noAds;
            public string language;
            public long lastSaveTimestamp;
            public string checksum;
        }

        [Serializable]
        public class LevelStarEntry
        {
            public string levelId;
            public int stars;
        }

        [Serializable]
        public class EquippedEntry
        {
            public string type;
            public string equipmentId;
        }

        private void OnEnable()
        {
            GameEvents.OnLevelCompleted += HandleLevelCompleted;
            GameEvents.OnCaurisEarned += HandleCaurisEarned;
            GameEvents.OnItemPurchased += HandleItemPurchased;
        }

        private void OnDisable()
        {
            GameEvents.OnLevelCompleted -= HandleLevelCompleted;
            GameEvents.OnCaurisEarned -= HandleCaurisEarned;
            GameEvents.OnItemPurchased -= HandleItemPurchased;
        }

        private void HandleLevelCompleted(string levelId, int stars)
        {
            AutoSave();
        }

        private void HandleCaurisEarned(int amount)
        {
            AutoSave();
        }

        private void HandleItemPurchased(string itemId)
        {
            AutoSave();
        }

        public void Save()
        {
            SaveData data = CollectSaveData();
            data.lastSaveTimestamp = DateTime.UtcNow.ToBinary();
            data.checksum = CalculateChecksum(data);

            string json = JsonUtility.ToJson(data, false);
            PlayerPrefs.SetString(SAVE_KEY, json);
            PlayerPrefs.Save();

            GameEvents.FireSaveCompleted();
            Debug.Log("[SaveManager] Game saved.");
        }

        public void Load()
        {
            string json = PlayerPrefs.GetString(SAVE_KEY, "");
            if (string.IsNullOrEmpty(json))
            {
                Debug.Log("[SaveManager] No save data found.");
                return;
            }

            SaveData data = JsonUtility.FromJson<SaveData>(json);
            if (data == null)
            {
                Debug.LogWarning("[SaveManager] Failed to parse save data.");
                return;
            }

            if (!ValidateChecksum(data))
            {
                Debug.LogWarning("[SaveManager] Save data checksum mismatch - data may be corrupted.");
                return;
            }

            ApplySaveData(data);
            Debug.Log("[SaveManager] Game loaded.");
        }

        public string ExportSaveData()
        {
            SaveData data = CollectSaveData();
            data.lastSaveTimestamp = DateTime.UtcNow.ToBinary();
            data.checksum = CalculateChecksum(data);
            return JsonUtility.ToJson(data, true);
        }

        public bool ImportSaveData(string json)
        {
            if (string.IsNullOrEmpty(json))
            {
                Debug.LogWarning("[SaveManager] Import: empty JSON.");
                return false;
            }

            try
            {
                SaveData data = JsonUtility.FromJson<SaveData>(json);
                if (data == null) return false;

                if (!ValidateChecksum(data))
                {
                    Debug.LogWarning("[SaveManager] Import: checksum mismatch.");
                    return false;
                }

                ApplySaveData(data);
                Save();
                Debug.Log("[SaveManager] Save data imported.");
                return true;
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[SaveManager] Import failed: {e.Message}");
                return false;
            }
        }

        public void AutoSave()
        {
            Save();
        }

        public void DeleteSave()
        {
            PlayerPrefs.DeleteKey(SAVE_KEY);
            PlayerProgress.ResetAll();
            Debug.Log("[SaveManager] Save data deleted.");
        }

        private SaveData CollectSaveData()
        {
            SaveData data = new SaveData
            {
                cauris = PlayerProgress.GetCauris(),
                highScore = PlayerProgress.GetHighScore(),
                lives = PlayerProgress.GetLives(),
                totalGames = PlayerProgress.GetTotalGames(),
                musicVolume = PlayerPrefs.GetFloat("MusicVolume", 1f),
                sfxVolume = PlayerPrefs.GetFloat("SFXVolume", 1f),
                noAds = PlayerProgress.HasNoAds(),
                language = PlayerPrefs.GetString("Language", "fr")
            };

            // Collect level stars for all worlds/levels
            for (int world = 1; world <= 6; world++)
            {
                for (int level = 1; level <= 16; level++)
                {
                    string levelId = $"{world}-{level}";
                    int stars = PlayerProgress.GetLevelStars(levelId);
                    if (stars > 0)
                    {
                        data.levelStars.Add(new LevelStarEntry { levelId = levelId, stars = stars });
                    }
                }
            }

            // Collect equipped items
            foreach (EquipmentType type in Enum.GetValues(typeof(EquipmentType)))
            {
                string equipped = PlayerProgress.GetEquippedItem(type);
                if (!string.IsNullOrEmpty(equipped))
                {
                    data.equippedItems.Add(new EquippedEntry { type = type.ToString(), equipmentId = equipped });
                }
            }

            return data;
        }

        private void ApplySaveData(SaveData data)
        {
            // Apply basic values
            PlayerPrefs.SetInt("Cauris", data.cauris);
            PlayerPrefs.SetInt("HighScore", data.highScore);
            PlayerPrefs.SetInt("Lives", data.lives);
            PlayerPrefs.SetInt("TotalGames", data.totalGames);
            PlayerPrefs.SetFloat("MusicVolume", data.musicVolume);
            PlayerPrefs.SetFloat("SFXVolume", data.sfxVolume);
            PlayerPrefs.SetInt("NoAds", data.noAds ? 1 : 0);
            PlayerPrefs.SetString("Language", data.language);

            // Apply level stars
            foreach (var entry in data.levelStars)
            {
                PlayerPrefs.SetInt($"Level_{entry.levelId}_Stars", entry.stars);
            }

            // Apply equipped items
            foreach (var entry in data.equippedItems)
            {
                PlayerPrefs.SetString($"Equipped_{entry.type}", entry.equipmentId);
            }

            PlayerPrefs.Save();
        }

        public string CalculateChecksum(SaveData data)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append(data.cauris);
            sb.Append(data.highScore);
            sb.Append(data.lives);
            sb.Append(data.totalGames);
            sb.Append(data.noAds);
            sb.Append(data.lastSaveTimestamp);

            foreach (var entry in data.levelStars)
            {
                sb.Append(entry.levelId);
                sb.Append(entry.stars);
            }

            // Simple hash
            string raw = sb.ToString();
            int hash = 0;
            unchecked
            {
                for (int i = 0; i < raw.Length; i++)
                {
                    hash = hash * 31 + raw[i];
                }
            }

            return hash.ToString("X8");
        }

        public bool ValidateChecksum(SaveData data)
        {
            string stored = data.checksum;
            data.checksum = null;
            string calculated = CalculateChecksum(data);
            data.checksum = stored;
            return calculated == stored;
        }
    }
}
