using UnityEngine;
using System.Collections.Generic;

namespace MariamJongle.Data
{
    /// <summary>
    /// Static utility for reading/writing player progress via PlayerPrefs.
    /// Handles: level stars, cauris, equipment, lives, high scores.
    /// </summary>
    public static class PlayerProgress
    {
        // --- Keys ---
        private const string KEY_CAURIS = "Cauris";
        private const string KEY_HIGH_SCORE = "HighScore";
        private const string KEY_LIVES = "Lives";
        private const string KEY_LIVES_TIMESTAMP = "LivesTimestamp";
        private const string KEY_TOTAL_GAMES = "TotalGames";
        private const string KEY_NO_ADS = "NoAds";

        private const int MAX_LIVES = 5;
        private const int LIFE_REGEN_MINUTES = 20;

        // --- Level Stars ---

        public static int GetLevelStars(string levelId)
        {
            return PlayerPrefs.GetInt($"Level_{levelId}_Stars", 0);
        }

        public static void SetLevelStars(string levelId, int stars)
        {
            int current = GetLevelStars(levelId);
            if (stars > current)
            {
                PlayerPrefs.SetInt($"Level_{levelId}_Stars", stars);
                PlayerPrefs.Save();
            }
        }

        public static int GetWorldStars(int worldNumber)
        {
            int total = 0;
            for (int level = 1; level <= 16; level++)
            {
                total += GetLevelStars($"{worldNumber}-{level}");
            }
            return total;
        }

        public static int GetTotalStars()
        {
            int total = 0;
            for (int world = 1; world <= 6; world++)
            {
                total += GetWorldStars(world);
            }
            return total;
        }

        // --- Cauris (Currency) ---

        public static int GetCauris()
        {
            return PlayerPrefs.GetInt(KEY_CAURIS, 0);
        }

        public static void AddCauris(int amount)
        {
            int current = GetCauris();
            PlayerPrefs.SetInt(KEY_CAURIS, current + amount);
            PlayerPrefs.Save();
        }

        public static bool SpendCauris(int amount)
        {
            int current = GetCauris();
            if (current < amount) return false;

            PlayerPrefs.SetInt(KEY_CAURIS, current - amount);
            PlayerPrefs.Save();
            return true;
        }

        // --- Lives ---

        public static int GetLives()
        {
            RegenerateLives();
            return PlayerPrefs.GetInt(KEY_LIVES, MAX_LIVES);
        }

        public static void UseLive()
        {
            int lives = GetLives();
            if (lives > 0)
            {
                PlayerPrefs.SetInt(KEY_LIVES, lives - 1);

                // Record timestamp for regen if this is the first lost life
                if (lives == MAX_LIVES)
                {
                    string timestamp = System.DateTime.UtcNow.ToBinary().ToString();
                    PlayerPrefs.SetString(KEY_LIVES_TIMESTAMP, timestamp);
                }

                PlayerPrefs.Save();
            }
        }

        public static void AddLive()
        {
            int lives = GetLives();
            if (lives < MAX_LIVES)
            {
                PlayerPrefs.SetInt(KEY_LIVES, lives + 1);
                PlayerPrefs.Save();
            }
        }

        public static void RefillLives()
        {
            PlayerPrefs.SetInt(KEY_LIVES, MAX_LIVES);
            PlayerPrefs.DeleteKey(KEY_LIVES_TIMESTAMP);
            PlayerPrefs.Save();
        }

        public static int GetMinutesUntilNextLife()
        {
            if (GetLives() >= MAX_LIVES) return 0;

            string timestampStr = PlayerPrefs.GetString(KEY_LIVES_TIMESTAMP, "");
            if (string.IsNullOrEmpty(timestampStr)) return 0;

            long binary = long.Parse(timestampStr);
            System.DateTime lastLostTime = System.DateTime.FromBinary(binary);
            System.TimeSpan elapsed = System.DateTime.UtcNow - lastLostTime;

            int minutesSinceLost = (int)elapsed.TotalMinutes;
            int remainder = minutesSinceLost % LIFE_REGEN_MINUTES;

            return LIFE_REGEN_MINUTES - remainder;
        }

        private static void RegenerateLives()
        {
            int currentLives = PlayerPrefs.GetInt(KEY_LIVES, MAX_LIVES);
            if (currentLives >= MAX_LIVES) return;

            string timestampStr = PlayerPrefs.GetString(KEY_LIVES_TIMESTAMP, "");
            if (string.IsNullOrEmpty(timestampStr)) return;

            long binary = long.Parse(timestampStr);
            System.DateTime lastLostTime = System.DateTime.FromBinary(binary);
            System.TimeSpan elapsed = System.DateTime.UtcNow - lastLostTime;

            int livesToRestore = (int)(elapsed.TotalMinutes / LIFE_REGEN_MINUTES);
            if (livesToRestore > 0)
            {
                int newLives = Mathf.Min(currentLives + livesToRestore, MAX_LIVES);
                PlayerPrefs.SetInt(KEY_LIVES, newLives);

                if (newLives >= MAX_LIVES)
                {
                    PlayerPrefs.DeleteKey(KEY_LIVES_TIMESTAMP);
                }
                else
                {
                    // Update timestamp to account for partial regen
                    System.DateTime newTimestamp = lastLostTime.AddMinutes(livesToRestore * LIFE_REGEN_MINUTES);
                    PlayerPrefs.SetString(KEY_LIVES_TIMESTAMP, newTimestamp.ToBinary().ToString());
                }

                PlayerPrefs.Save();
            }
        }

        // --- Equipment ---

        public static bool IsEquipmentOwned(string equipmentId)
        {
            return PlayerPrefs.GetInt($"Equip_{equipmentId}", 0) == 1;
        }

        public static void UnlockEquipment(string equipmentId)
        {
            PlayerPrefs.SetInt($"Equip_{equipmentId}", 1);
            PlayerPrefs.Save();
        }

        public static string GetEquippedItem(EquipmentType type)
        {
            return PlayerPrefs.GetString($"Equipped_{type}", "");
        }

        public static void SetEquippedItem(EquipmentType type, string equipmentId)
        {
            PlayerPrefs.SetString($"Equipped_{type}", equipmentId);
            PlayerPrefs.Save();
        }

        // --- High Scores ---

        public static int GetHighScore()
        {
            return PlayerPrefs.GetInt(KEY_HIGH_SCORE, 0);
        }

        public static void SetHighScore(int score)
        {
            if (score > GetHighScore())
            {
                PlayerPrefs.SetInt(KEY_HIGH_SCORE, score);
                PlayerPrefs.Save();
            }
        }

        // --- Game Stats ---

        public static int GetTotalGames()
        {
            return PlayerPrefs.GetInt(KEY_TOTAL_GAMES, 0);
        }

        public static void IncrementTotalGames()
        {
            PlayerPrefs.SetInt(KEY_TOTAL_GAMES, GetTotalGames() + 1);
            PlayerPrefs.Save();
        }

        public static bool IsFirstPlay()
        {
            return GetTotalGames() == 0;
        }

        // --- Infinite Lives (first 10 levels) ---

        public static bool HasInfiniteLives(string levelId)
        {
            // Parse level number from id like "1-3"
            string[] parts = levelId.Split('-');
            if (parts.Length == 2 && int.TryParse(parts[0], out int world) && int.TryParse(parts[1], out int level))
            {
                // First 10 levels = world 1, levels 1-10
                return world == 1 && level <= 10;
            }
            return false;
        }

        // --- Ads ---

        public static bool HasNoAds()
        {
            return PlayerPrefs.GetInt(KEY_NO_ADS, 0) == 1;
        }

        public static void PurchaseNoAds()
        {
            PlayerPrefs.SetInt(KEY_NO_ADS, 1);
            PlayerPrefs.Save();
        }

        // --- Reset (debug) ---

        public static void ResetAll()
        {
            PlayerPrefs.DeleteAll();
            PlayerPrefs.Save();
        }
    }
}
