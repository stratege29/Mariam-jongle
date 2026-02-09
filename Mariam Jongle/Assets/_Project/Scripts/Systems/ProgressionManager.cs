using UnityEngine;
using UnityEngine.Events;
using System.Collections.Generic;
using MariamJongle.Data;
using MariamJongle.Core;

namespace MariamJongle.Systems
{
    /// <summary>
    /// Manages player progression: star counts, cauris, level unlock state.
    /// Persists across scene loads. Delegates storage to PlayerProgress.
    /// </summary>
    public class ProgressionManager : PersistentSingleton<ProgressionManager>
    {
        [Header("Database")]
        [SerializeField] private LevelDatabase levelDatabase;

        [Header("Events")]
        public UnityEvent<int> OnStarsChanged;
        public UnityEvent<int> OnCaurisChanged;
        public UnityEvent<string, int> OnLevelProgressSaved;

        public int TotalStars => PlayerProgress.GetTotalStars();
        public int TotalCauris => PlayerProgress.GetCauris();

        /// <summary>
        /// Saves level completion: stars and high score. Only upgrades, never downgrades.
        /// </summary>
        public void SaveLevelProgress(string levelId, int stars, int score)
        {
            int previousStars = PlayerProgress.GetLevelStars(levelId);

            PlayerProgress.SetLevelStars(levelId, stars);
            PlayerProgress.SetHighScore(score);

            if (stars > previousStars)
            {
                OnStarsChanged?.Invoke(TotalStars);
            }

            GameEvents.FireLevelCompleted(levelId, stars);
            OnLevelProgressSaved?.Invoke(levelId, stars);
        }

        /// <summary>
        /// Awards cauris to the player.
        /// </summary>
        public void AddCauris(int amount)
        {
            PlayerProgress.AddCauris(amount);
            OnCaurisChanged?.Invoke(TotalCauris);
            GameEvents.FireCaurisEarned(amount);
        }

        /// <summary>
        /// Spends cauris. Returns false if insufficient funds.
        /// </summary>
        public bool SpendCauris(int amount)
        {
            bool success = PlayerProgress.SpendCauris(amount);
            if (success)
            {
                OnCaurisChanged?.Invoke(TotalCauris);
            }
            return success;
        }

        /// <summary>
        /// Returns stars earned for a specific level.
        /// </summary>
        public int GetLevelStars(string levelId)
        {
            return PlayerProgress.GetLevelStars(levelId);
        }

        /// <summary>
        /// Returns whether a level has been completed (at least 1 star).
        /// </summary>
        public bool IsLevelCompleted(string levelId)
        {
            return PlayerProgress.GetLevelStars(levelId) > 0;
        }

        /// <summary>
        /// Checks if a level is unlocked (world unlocked + previous level completed).
        /// </summary>
        public bool IsLevelUnlocked(LevelData level)
        {
            if (level == null) return false;
            if (!IsWorldUnlocked(level.worldIndex)) return false;
            // First level of each world is always unlocked
            if (level.levelIndex == 1) return true;

            string previousLevelId = $"{level.worldIndex}-{level.levelIndex - 1}";
            return IsLevelCompleted(previousLevelId);
        }

        /// <summary>
        /// Checks if a world is unlocked based on total stars.
        /// </summary>
        public bool IsWorldUnlocked(int worldIndex)
        {
            if (levelDatabase == null) return worldIndex == 1;
            return levelDatabase.IsWorldUnlocked(worldIndex, TotalStars);
        }

        /// <summary>
        /// Returns total stars earned in a specific world.
        /// </summary>
        public int GetWorldStars(int worldIndex)
        {
            return PlayerProgress.GetWorldStars(worldIndex);
        }

        /// <summary>
        /// Resets all player progression (debug only).
        /// </summary>
        [ContextMenu("Reset All Progress")]
        public void ResetAllProgress()
        {
            PlayerProgress.ResetAll();
            OnStarsChanged?.Invoke(0);
            OnCaurisChanged?.Invoke(0);
            Debug.Log("All progress reset!");
        }
    }
}
