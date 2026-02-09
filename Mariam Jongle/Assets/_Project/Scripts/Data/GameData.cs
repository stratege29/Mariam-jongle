using UnityEngine;

namespace MariamJongle.Data
{
    /// <summary>
    /// ScriptableObject for global game configuration.
    /// Create one instance: Assets > Create > MariamJongle > Game Data.
    /// </summary>
    [CreateAssetMenu(fileName = "GameData", menuName = "MariamJongle/Game Data")]
    public class GameData : ScriptableObject
    {
        [Header("Game Balance")]
        public float baseSpeedMultiplier = 1f;
        public float speedIncreaseRate = 0.01f;
        public float maxSpeedMultiplier = 3f;

        [Header("Bar Drain Rates")]
        public float piedDrainRate = 12.5f;   // 8 sec to empty = 100/8 = 12.5
        public float teteDrainRate = 20f;      // 5 sec to empty = 100/5 = 20
        public float epauleDrainRate = 33.3f;  // 3 sec to empty = 100/3 = 33.3

        [Header("Star Settings")]
        public float baseStarSpawnInterval = 3f;
        public float minStarSpawnInterval = 1f;
        public float starDuration = 4f;

        [Header("Combo Thresholds")]
        public int caurisComboThreshold = 5;
        public int refillComboThreshold = 10;
        public int slowdownComboThreshold = 15;
        public int feverComboThreshold = 20;
        public int griotComboThreshold = 30;

        [Header("Score Points")]
        public int basePoints = 10;
        public int goodPoints = 30;
        public int perfectPoints = 50;
        public int clutchPoints = 100;
        public int starBaseBonus = 100;

        [Header("Difficulty Thresholds (seconds)")]
        public float phase2Time = 30f;   // 1.2x speed
        public float phase3Time = 60f;   // 1.5x speed
        public float phase4Time = 90f;   // 1.8x speed
        public float phase5Time = 120f;  // 2.0x speed

        [Header("Lives")]
        public int maxLives = 5;
        public int lifeRegenMinutes = 20;
        public int infiniteLivesUntilLevel = 10;

        [Header("Monetization")]
        public int adRewardCauris = 50;
        public int adRewardLives = 1;
        public int interstitialEveryNGames = 3;
    }
}
