using UnityEngine;

namespace MariamJongle.Data
{
    /// <summary>
    /// ScriptableObject defining a single level's configuration.
    /// Supports both legacy flat fields and new objective-based system.
    /// Create via Assets > Create > MariamJongle > Level Data.
    /// </summary>
    [CreateAssetMenu(fileName = "Level", menuName = "MariamJongle/Level Data")]
    public class LevelData : ScriptableObject
    {
        [Header("Identification")]
        public string levelId;       // "1-3"
        public string levelName;     // "Treichville"
        public string locationName;  // "Quartier Treichville"
        [TextArea(2, 4)]
        public string description;
        [Range(1, 6)]
        public int worldIndex = 1;
        [Range(1, 16)]
        public int levelIndex = 1;
        public Sprite thumbnail;

        [Header("Objective (New System)")]
        [Tooltip("Assign a LevelObjective ScriptableObject (Score, Survival, or Combo)")]
        public LevelObjective objective;

        [Tooltip("Optional secondary objective (e.g. Groove challenge). Bonus replayability.")]
        public LevelObjective secondaryObjective;

        [Header("Time Limit")]
        [Tooltip("Maximum duration in seconds - level ends when time runs out")]
        [Range(30f, 180f)]
        public float maxDuration = 60f;

        [Header("Legacy Objective (kept for compatibility)")]
        public LevelType levelType;
        public int targetScore;      // For Score type
        public float targetTime;     // For Survival type (seconds)
        public int targetStars;      // For Combo type
        public string targetMember;  // For Member type ("pied", "tete", "epaule")

        [Header("Star Thresholds (3-star system)")]
        public int star1Threshold;
        public int star2Threshold;
        public int star3Threshold;

        [Header("Difficulty")]
        [Range(0.5f, 2.0f)]
        public float baseSpeedMultiplier = 1f;
        public SpeedType speedType = SpeedType.Constant;
        public float initialSpeedMultiplier = 1f;
        public float speedIncreaseRate = 0.01f;

        [Header("Stars")]
        public StarPatternData starPattern;
        [Range(1f, 5f)]
        public float starSpawnInterval = 3f;
        public float starSpawnRate = 3f;

        [Header("Constraints")]
        public bool piedEnabled = true;
        public bool teteEnabled = true;
        public bool epauleEnabled = true;

        [Header("Rhythm")]
        [Tooltip("Rhythm pattern for the djembe. If null, every beat is a tap beat.")]
        public RhythmPatternData rhythmPattern;

        [Tooltip("Override BPM for this level. 0 = use DifficultyManager default.")]
        [Range(0f, 200f)]
        public float overrideBPM;

        [Header("Visual Identity")]
        [Tooltip("Couleur dominante des barres pour ce niveau")]
        public Color barTintColor = new Color(0.2f, 0.8f, 0.4f);
        [Tooltip("Couleur d'accent (flash, particules, UI highlights)")]
        public Color accentColor = Color.white;
        [Tooltip("Couleur du fond du bouton")]
        public Color buttonBaseColor = new Color(0.15f, 0.15f, 0.2f);

        [Header("Time of Day")]
        [Tooltip("Moment de la journee — affecte ciel, lumiere, ambiance")]
        public TimeOfDay timeOfDay = TimeOfDay.Morning;

        [Header("Forgiving Mode")]
        [Tooltip("Si true, barre vide = penalite de score au lieu de game over")]
        public bool forgivingMode = false;
        [Tooltip("Valeur de recharge auto apres depletion (% de la barre)")]
        [Range(10f, 50f)]
        public float forgivingRefillPercent = 30f;
        [Tooltip("Temps de cooldown avant recharge auto (secondes)")]
        [Range(0.5f, 3f)]
        public float forgivingCooldown = 1f;
        [Tooltip("Penalite de score quand une barre se vide")]
        [Range(0, 500)]
        public int forgivingScorePenalty = 50;

        [Header("Progressive Mechanics")]
        [Tooltip("Active le systeme de fatigue pour ce niveau")]
        public bool fatigueEnabled = true;
        [Tooltip("Active le bouton djembe pour ce niveau")]
        public bool djembeEnabled = true;
        [Tooltip("Override du combo timeout (0 = valeur par defaut du ComboSystem)")]
        [Range(0f, 15f)]
        public float comboTimeoutOverride = 0f;
        [Tooltip("Multiplicateur de star duration (1 = normal, >1 = etoiles restent plus longtemps)")]
        [Range(0.5f, 3f)]
        public float starDurationMultiplier = 1f;

        [Header("Djembe Bonuses")]
        [Tooltip("Available bonus types for this level (empty = no bonuses)")]
        public DjembeBonusType[] availableBonuses;
        [Tooltip("Override default bonus spawn interval in seconds (0 = use default)")]
        [Range(0f, 30f)]
        public float bonusSpawnInterval;

        [Header("Environment")]
        public EnvironmentData environment;
        public AudioClip musicOverride;

        [Header("Legacy Visual & Audio")]
        public string stagePrefabName;  // "Stage_Abidjan"
        public string musicTrackName;   // "Gameplay_90BPM"

        [Header("Boss Configuration (Optional)")]
        [Tooltip("Boss phase data for multi-phase boss levels (Level 1-16, etc.)")]
        public BossPhaseData bossPhases;

        [Header("Rewards")]
        [Range(10, 500)]
        public int baseCaurisReward = 20;
        [Range(5, 50)]
        public int caurisPerStar = 10;

        [Header("Debug")]
        [Range(0f, 1f)]
        public float calculatedDifficulty;

        /// <summary>
        /// Returns how many stars the player earns for a given score (legacy).
        /// </summary>
        public int GetStarsForScore(int score)
        {
            if (score >= star3Threshold) return 3;
            if (score >= star2Threshold) return 2;
            if (score >= star1Threshold) return 1;
            return 0;
        }

        /// <summary>
        /// Checks if the level objective is completed (legacy).
        /// </summary>
        public bool IsObjectiveComplete(int score, float survivalTime, int starsCollected, int memberHits)
        {
            return levelType switch
            {
                LevelType.Score => score >= targetScore,
                LevelType.Survival => survivalTime >= targetTime,
                LevelType.Combo => starsCollected >= targetStars,
                LevelType.Member => memberHits >= targetScore,
                LevelType.Constraint => score >= targetScore,
                LevelType.Boss => survivalTime >= targetTime,
                _ => false
            };
        }

        /// <summary>
        /// Calculates difficulty rating (0 to 1) based on level parameters.
        /// </summary>
        public float CalculateDifficulty()
        {
            float diff = 0f;
            diff += (levelIndex - 1) / 16f * 0.3f;
            diff += (baseSpeedMultiplier - 0.5f) / 1.5f * 0.3f;

            if (objective != null)
            {
                diff += objective.GetDifficultyContribution() * 0.2f;
            }

            if (!piedEnabled) diff += 0.1f;
            if (!teteEnabled) diff += 0.1f;
            if (!epauleEnabled) diff += 0.1f;

            calculatedDifficulty = Mathf.Clamp01(diff);
            return calculatedDifficulty;
        }

        /// <summary>
        /// Returns total possible cauris for this level.
        /// </summary>
        public int GetMaxCauris()
        {
            return baseCaurisReward + (caurisPerStar * 3);
        }

        #if UNITY_EDITOR
        private bool _isValidating;
        #endif

        private void OnValidate()
        {
            #if UNITY_EDITOR
            // Guard against recursive OnValidate calls during asset reimport
            if (_isValidating) return;
            _isValidating = true;
            #endif

            if (string.IsNullOrEmpty(levelId))
            {
                levelId = $"{worldIndex}-{levelIndex}";
            }
            // Sync legacy fields
            initialSpeedMultiplier = baseSpeedMultiplier;
            starSpawnRate = starSpawnInterval;
            CalculateDifficulty();

            #if UNITY_EDITOR
            _isValidating = false;
            #endif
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

    public enum TimeOfDay
    {
        [Tooltip("Ciel bleu clair, lumiere douce et chaude")]
        Morning,
        [Tooltip("Ciel orange, ombres longues, lumiere chaude intense")]
        Afternoon,
        [Tooltip("Ciel rouge/violet, lumiere chaude basse")]
        Sunset,
        [Tooltip("Ciel sombre, lumieres de ville, ambiance neon")]
        Night,
        [Tooltip("Nuit avec eclairs et pluie, ambiance dramatique")]
        Storm
    }

    public enum SpeedType
    {
        [Tooltip("Constant speed throughout the level")]
        Constant,
        [Tooltip("Each bar has a different speed")]
        Staggered,
        [Tooltip("Speed rises and falls in waves")]
        Wave,
        [Tooltip("Calm periods then speed bursts")]
        Burst,
        [Tooltip("Starts slow and progressively speeds up")]
        Progressive,
        [Tooltip("Starts fast and gradually slows down")]
        Inverse
    }
}
