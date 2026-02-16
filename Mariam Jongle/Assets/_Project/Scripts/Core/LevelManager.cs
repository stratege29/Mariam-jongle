using UnityEngine;
using MariamJongle.Data;
using MariamJongle.Gameplay;
using MariamJongle.UI;

namespace MariamJongle.Core
{
    /// <summary>
    /// Manages level lifecycle: loading level data, configuring game systems,
    /// tracking objectives, checking win conditions, and awarding results.
    /// </summary>
    public class LevelManager : Singleton<LevelManager>
    {
        [Header("Configuration")]
        [SerializeField] private LevelData[] allLevels;
        [SerializeField] private LevelDatabase levelDatabase;
        [SerializeField] private DifficultyManager difficultyManager;

        [Header("Cauris Reward")]
        [SerializeField] private int caurisDivisor = 10;

        // Runtime state
        private LevelData currentLevel;
        private bool levelActive;
        private int memberHitCount; // Legacy, kept for backwards compatibility
        private int starsCollected;

        // Member-specific tap tracking
        private int piedTaps;
        private int teteTaps;
        private int epauleTaps;

        // Objective tracking
        private int lastStarReached;
        private bool objectiveCompleted;
        private float lastProgressFireTime;
        private const float ProgressFireInterval = 0.1f; // 10 updates/s max

        // Public accessors
        public LevelData CurrentLevel => currentLevel;
        public bool LevelActive => levelActive;
        public GameplayState CurrentGameplayState => BuildGameplayState();

        private void OnEnable()
        {
            GameEvents.OnButtonPressed += HandleButtonPressed;
            GameEvents.OnStarCollected += HandleStarCollected;
            GameEvents.OnGameOver += HandleGameOver;
        }

        private void OnDisable()
        {
            GameEvents.OnButtonPressed -= HandleButtonPressed;
            GameEvents.OnStarCollected -= HandleStarCollected;
            GameEvents.OnGameOver -= HandleGameOver;
        }

        private void Update()
        {
            if (!levelActive) return;
            if (currentLevel == null) return;
            if (GameManager.Instance == null) return;
            if (GameManager.Instance.CurrentState != GameState.Playing) return;

            UpdateObjectiveProgress();
            CheckWinCondition();
        }

        /// <summary>
        /// Loads the level stored in PlayerPrefs "CurrentLevel" key.
        /// </summary>
        public void LoadCurrentLevel()
        {
            string levelId = PlayerPrefs.GetString("CurrentLevel", "1-1");
            LoadLevel(levelId);
        }

        /// <summary>
        /// Finds the LevelData matching the given ID and prepares it.
        /// Falls back to "1-1" if the requested level doesn't exist.
        /// </summary>
        public void LoadLevel(string levelId)
        {
            currentLevel = FindLevelData(levelId);

            if (currentLevel == null)
            {
                Debug.LogWarning($"[LevelManager] Level '{levelId}' not found. Falling back to 1-1.");
                PlayerPrefs.SetString("CurrentLevel", "1-1");
                currentLevel = FindLevelData("1-1");

                if (currentLevel == null)
                {
                    Debug.LogError("[LevelManager] Even level 1-1 not found! Check LevelDatabase.");
                    return;
                }
            }

            GameEvents.FireLevelLoaded(currentLevel);
        }

        /// <summary>
        /// Configures all game systems for the current level.
        /// Called by GameManager.StartGame() after systems are reset.
        /// Does NOT call GameManager.StartGame() to avoid circular dependency.
        /// </summary>
        public void StartLevel()
        {
            if (currentLevel == null)
            {
                Debug.LogWarning("[LevelManager] No level loaded. Call LoadLevel first.");
                return;
            }

            ResetState();

            // Configure difficulty using baseSpeedMultiplier (new system) or fallback to legacy
            if (difficultyManager != null)
            {
                float speed = currentLevel.baseSpeedMultiplier > 0f
                    ? currentLevel.baseSpeedMultiplier
                    : currentLevel.initialSpeedMultiplier;
                difficultyManager.SetLevelDifficulty(speed, currentLevel.speedIncreaseRate);
            }

            // Configure star spawn rate
            StarController starCtrl = StarController.Instance;
            if (starCtrl != null)
            {
                float interval = currentLevel.starSpawnInterval > 0f
                    ? currentLevel.starSpawnInterval
                    : currentLevel.starSpawnRate;
                starCtrl.SetSpawnInterval(interval);
            }

            // Disable constrained bars
            ConfigureBarConstraints();

            // Apply visual identity
            ApplyLevelVisuals();

            // Configure SpeedType
            if (SpeedTypeController.Instance != null)
            {
                SpeedTypeController.Instance.Configure(currentLevel.speedType, currentLevel.baseSpeedMultiplier);
            }

            // Configure djembe bonuses
            if (DjembeBonusManager.Instance != null)
            {
                if (currentLevel.availableBonuses != null && currentLevel.availableBonuses.Length > 0)
                    DjembeBonusManager.Instance.SetAvailableBonuses(currentLevel.availableBonuses);

                if (currentLevel.bonusSpawnInterval > 0f)
                    DjembeBonusManager.Instance.SetSpawnInterval(currentLevel.bonusSpawnInterval);
            }

            levelActive = true;

            Debug.Log($"[LevelManager] Level {currentLevel.levelId} '{currentLevel.levelName}' started. " +
                      $"Type: {currentLevel.levelType}, Speed: {currentLevel.baseSpeedMultiplier}x");
        }

        /// <summary>
        /// Ends the level as a win, calculates stars, saves progress, fires events.
        /// </summary>
        public void CompleteLevel()
        {
            if (!levelActive) return;
            if (currentLevel == null) return;

            levelActive = false;

            // Calculate stars earned
            int score = 0;
            if (GameManager.Instance != null && GameManager.Instance.Score != null)
            {
                score = GameManager.Instance.Score.CurrentScore;
            }

            int starsEarned = CalculateStarsEarned(score);

            // Save progress (only upgrades, never downgrades)
            PlayerProgress.SetLevelStars(currentLevel.levelId, starsEarned);

            // Award cauris: use LevelData rewards if available, fallback to score-based
            int caurisReward = CalculateCaurisReward(score, starsEarned);
            if (caurisReward > 0)
            {
                PlayerProgress.AddCauris(caurisReward);
                GameEvents.FireCaurisEarned(caurisReward);
            }

            Debug.Log($"[LevelManager] Level {currentLevel.levelId} COMPLETED! " +
                      $"Score: {score}, Stars: {starsEarned}/3, Cauris: {caurisReward}");

            // Transition to Result state FIRST so UIManager activates the ResultPanel
            // (ResultUI.OnEnable subscribes to OnLevelCompleted before we fire it)
            if (GameManager.Instance != null)
            {
                GameManager.Instance.SetState(GameState.Result);
            }

            // Now fire events — ResultUI is active and subscribed
            GameEvents.FireLevelCompleted(currentLevel.levelId, starsEarned);
            GameEvents.FireLevelWon(starsEarned);
        }

        private int CalculateStarsEarned(int score)
        {
            // New objective system: use objective's star thresholds
            if (currentLevel.objective != null)
            {
                var state = new GameplayState();
                state.currentScore = score;
                state.elapsedTime = GameManager.Instance != null ? GameManager.Instance.GameTime : 0f;
                state.starsCollected = starsCollected;
                return currentLevel.objective.CalculateStars(state);
            }

            // Legacy: use LevelData thresholds directly
            return currentLevel.GetStarsForScore(score);
        }

        private int CalculateCaurisReward(int score, int starsEarned)
        {
            // New system: base reward + per-star bonus
            if (currentLevel.baseCaurisReward > 0)
            {
                return currentLevel.baseCaurisReward + (currentLevel.caurisPerStar * starsEarned);
            }

            // Legacy: score-based
            return caurisDivisor > 0 ? score / caurisDivisor : 0;
        }

        /// <summary>
        /// Returns the next level ID (e.g. "1-3" -> "1-4", "1-16" -> "2-1").
        /// Returns null if the next level doesn't exist in the database.
        /// If no ID is provided, uses the current level.
        /// </summary>
        public string GetNextLevelId(string currentId = null)
        {
            int world, level;

            if (!string.IsNullOrEmpty(currentId))
            {
                string[] parts = currentId.Split('-');
                if (parts.Length != 2 ||
                    !int.TryParse(parts[0], out world) ||
                    !int.TryParse(parts[1], out level))
                {
                    return null;
                }
            }
            else if (currentLevel != null)
            {
                world = currentLevel.worldIndex;
                level = currentLevel.levelIndex;
            }
            else
            {
                return "1-1";
            }

            level++;
            if (level > 16)
            {
                level = 1;
                world++;
            }

            if (world > 6) return null;

            // Verify the next level actually exists in our database
            string nextId = $"{world}-{level}";
            if (FindLevelData(nextId) == null)
            {
                Debug.Log($"[LevelManager] Next level '{nextId}' not found in database. No more levels available.");
                return null;
            }

            return nextId;
        }

        public void ResetState()
        {
            levelActive = false;
            memberHitCount = 0;
            starsCollected = 0;
            piedTaps = 0;
            teteTaps = 0;
            epauleTaps = 0;
            lastStarReached = 0;
            objectiveCompleted = false;
            lastProgressFireTime = 0f;
        }

        // --- Event Handlers ---

        private void HandleButtonPressed(string member)
        {
            if (!levelActive) return;
            if (currentLevel == null) return;

            // Track all member taps separately
            switch (member.ToLower())
            {
                case "pied":
                    piedTaps++;
                    break;
                case "tete":
                    teteTaps++;
                    break;
                case "epaule":
                    epauleTaps++;
                    break;
            }

            // Legacy: Count member hits for Member-type levels
            if (currentLevel.levelType == LevelType.Member &&
                member == currentLevel.targetMember)
            {
                memberHitCount++;
            }

            // Check if objective completed after each button press
            CheckWinCondition();
        }

        private void HandleStarCollected(string member)
        {
            if (!levelActive) return;

            starsCollected++;

            // Check if objective completed after each star collected
            CheckWinCondition();
        }

        private void HandleGameOver()
        {
            levelActive = false;
        }

        // --- Objective Tracking ---

        private void UpdateObjectiveProgress()
        {
            // Throttle to 10 updates/s max
            if (Time.time - lastProgressFireTime < ProgressFireInterval) return;
            lastProgressFireTime = Time.time;

            float progress = GetObjectiveProgress();
            GameEvents.FireLevelObjectiveProgress(progress);

            // Check star thresholds
            int starsEarned = CalculateStarsForProgress(progress);
            if (starsEarned > lastStarReached)
            {
                lastStarReached = starsEarned;
                GameEvents.FireStarThresholdReached(starsEarned);
            }

            // Check objective completion
            if (progress >= 1f && !objectiveCompleted)
            {
                objectiveCompleted = true;
                GameEvents.FireObjectiveCompleted();
            }
        }

        private int CalculateStarsForProgress(float progress)
        {
            if (progress >= 1f) return 3;
            if (progress >= 0.7f) return 2;
            if (progress >= 0.4f) return 1;
            return 0;
        }

        private GameplayState BuildGameplayState()
        {
            var state = new GameplayState();

            if (GameManager.Instance != null)
            {
                if (GameManager.Instance.Score != null)
                    state.currentScore = GameManager.Instance.Score.CurrentScore;
                state.elapsedTime = GameManager.Instance.GameTime;
            }

            state.starsCollected = starsCollected;

            // Populate member tap counts
            state.piedTaps = piedTaps;
            state.teteTaps = teteTaps;
            state.epauleTaps = epauleTaps;

            return state;
        }

        private float GetObjectiveProgress()
        {
            if (currentLevel == null) return 0f;

            // New objective system
            if (currentLevel.objective != null)
            {
                return currentLevel.objective.GetProgress(BuildGameplayState());
            }

            // Legacy fallback
            int score = 0;
            float gameTime = 0f;

            if (GameManager.Instance != null)
            {
                if (GameManager.Instance.Score != null)
                    score = GameManager.Instance.Score.CurrentScore;
                gameTime = GameManager.Instance.GameTime;
            }

            return currentLevel.levelType switch
            {
                LevelType.Score => currentLevel.targetScore > 0
                    ? Mathf.Clamp01((float)score / currentLevel.targetScore) : 0f,

                LevelType.Survival => currentLevel.targetTime > 0f
                    ? Mathf.Clamp01(gameTime / currentLevel.targetTime) : 0f,

                LevelType.Combo => currentLevel.targetStars > 0
                    ? Mathf.Clamp01((float)starsCollected / currentLevel.targetStars) : 0f,

                LevelType.Member => currentLevel.targetScore > 0
                    ? Mathf.Clamp01((float)memberHitCount / currentLevel.targetScore) : 0f,

                LevelType.Constraint => currentLevel.targetScore > 0
                    ? Mathf.Clamp01((float)score / currentLevel.targetScore) : 0f,

                LevelType.Boss => currentLevel.targetTime > 0f
                    ? Mathf.Clamp01(gameTime / currentLevel.targetTime) : 0f,

                _ => 0f
            };
        }

        private void CheckWinCondition()
        {
            if (currentLevel == null) return;

            bool complete;

            // New objective system
            if (currentLevel.objective != null)
            {
                complete = currentLevel.objective.IsCompleted(BuildGameplayState());
            }
            else
            {
                // Legacy fallback
                int score = 0;
                float gameTime = 0f;

                if (GameManager.Instance != null)
                {
                    if (GameManager.Instance.Score != null)
                        score = GameManager.Instance.Score.CurrentScore;
                    gameTime = GameManager.Instance.GameTime;
                }

                complete = currentLevel.IsObjectiveComplete(
                    score, gameTime, starsCollected, memberHitCount
                );
            }

            if (complete)
            {
                CompleteLevel();
            }
        }

        // --- Helpers ---

        private void ConfigureBarConstraints()
        {
            if (GameManager.Instance == null) return;

            BarController[] bars = GameManager.Instance.Bars;
            if (bars == null) return;

            int activeMemberCount = 0;

            foreach (var bar in bars)
            {
                if (bar == null || bar.MemberName == "bonus") continue;

                bool enabled = bar.MemberName switch
                {
                    "pied"   => currentLevel.piedEnabled,
                    "tete"   => currentLevel.teteEnabled,
                    "epaule" => currentLevel.epauleEnabled,
                    _        => true
                };

                bar.SetBarActive(enabled);
                bar.SetBlockVisible(enabled);
                if (enabled) activeMemberCount++;
            }

            GameEvents.FireMemberLayoutChanged(activeMemberCount);
        }

        private void ApplyLevelVisuals()
        {
            if (currentLevel == null) return;
            if (GameManager.Instance == null) return;

            BarController[] bars = GameManager.Instance.Bars;
            if (bars == null) return;

            foreach (var bar in bars)
            {
                if (bar == null) continue;
                bar.ApplyLevelTint(currentLevel.barTintColor);

                var button = bar.GetComponent<UI.GameButtonUI>();
                if (button == null) button = bar.GetComponentInChildren<UI.GameButtonUI>();
                if (button != null)
                    button.ApplyLevelColors(currentLevel.buttonBaseColor, currentLevel.accentColor);
            }

            ApplyTimeOfDay(currentLevel.timeOfDay);
        }

        private void ApplyTimeOfDay(Data.TimeOfDay tod)
        {
            var settings = EnvironmentData.GetTimeOfDaySettings(tod);

            if (Camera.main != null)
                Camera.main.backgroundColor = settings.skyColor;

            RenderSettings.ambientLight = settings.ambientColor;

            var sun = RenderSettings.sun;
            if (sun != null)
            {
                sun.intensity = settings.lightIntensity;
                sun.color = settings.lightColor;
            }

            RenderSettings.fog = settings.fogDensity > 0f;
            RenderSettings.fogDensity = settings.fogDensity;
            RenderSettings.fogColor = settings.fogColor;
        }

        private LevelData FindLevelData(string levelId)
        {
            // Search in directly assigned array first
            if (allLevels != null)
            {
                foreach (var level in allLevels)
                {
                    if (level != null && level.levelId == levelId)
                        return level;
                }
            }

            // Fallback: search in LevelDatabase
            if (levelDatabase != null)
            {
                return levelDatabase.GetLevelById(levelId);
            }

            return null;
        }
    }
}
