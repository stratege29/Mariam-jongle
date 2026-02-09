using UnityEngine;

namespace MariamJongle.Data
{
    /// <summary>
    /// ScriptableObject defining a single level's configuration.
    /// Create via Assets > Create > MariamJongle > Level Data.
    /// </summary>
    [CreateAssetMenu(fileName = "Level", menuName = "MariamJongle/Level Data")]
    public class LevelData : ScriptableObject
    {
        [Header("Identification")]
        public string levelId;       // "1-3"
        public string levelName;     // "Treichville"
        public int worldIndex;       // 1
        public int levelIndex;       // 3

        [Header("Objective")]
        public LevelType levelType;
        public int targetScore;      // For Score type
        public float targetTime;     // For Survival type (seconds)
        public int targetStars;      // For Combo type
        public string targetMember;  // For Member type ("pied", "tete", "epaule")

        [Header("Star Thresholds (3-star system)")]
        public int star1Threshold;   // e.g. 2000 pts
        public int star2Threshold;   // e.g. 3500 pts
        public int star3Threshold;   // e.g. 5000 pts

        [Header("Difficulty")]
        public float initialSpeedMultiplier = 1f;
        public float speedIncreaseRate = 0.01f;
        public float starSpawnRate = 3f;

        [Header("Constraints")]
        public bool piedEnabled = true;
        public bool teteEnabled = true;
        public bool epauleEnabled = true;

        [Header("Visual & Audio")]
        public string stagePrefabName;  // "Stage_Abidjan"
        public string musicTrackName;   // "Gameplay_90BPM"

        /// <summary>
        /// Returns how many stars the player earns for a given score.
        /// </summary>
        public int GetStarsForScore(int score)
        {
            if (score >= star3Threshold) return 3;
            if (score >= star2Threshold) return 2;
            if (score >= star1Threshold) return 1;
            return 0;
        }

        /// <summary>
        /// Checks if the level objective is completed.
        /// </summary>
        public bool IsObjectiveComplete(int score, float survivalTime, int starsCollected, int memberHits)
        {
            return levelType switch
            {
                LevelType.Score => score >= targetScore,
                LevelType.Survival => survivalTime >= targetTime,
                LevelType.Combo => starsCollected >= targetStars,
                LevelType.Member => memberHits >= targetScore, // reuse targetScore for member hit count
                LevelType.Constraint => score >= targetScore,
                LevelType.Boss => survivalTime >= targetTime,
                _ => false
            };
        }
    }

    public enum LevelType
    {
        Score,
        Survival,
        Combo,
        Member,
        Constraint,
        Boss
    }
}
