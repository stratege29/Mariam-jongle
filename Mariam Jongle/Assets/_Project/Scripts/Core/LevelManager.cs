using UnityEngine;
using MariamJongle.Data;
using MariamJongle.Gameplay;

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
        [SerializeField] private DifficultyManager difficultyManager;

        [Header("Cauris Reward")]
        [SerializeField] private int caurisDivisor = 10;

        // Runtime state
        private LevelData currentLevel;
        private bool levelActive;
        private int memberHitCount;
        private int starsCollected;

        // Public accessors
        public LevelData CurrentLevel => currentLevel;
        public bool LevelActive => levelActive;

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
        /// </summary>
        public void LoadLevel(string levelId)
        {
            currentLevel = FindLevelData(levelId);

            if (currentLevel == null)
            {
                Debug.LogWarning($"[LevelManager] Level '{levelId}' not found in allLevels array.");
                return;
            }

            GameEvents.FireLevelLoaded(currentLevel);
        }

        /// <summary>
        /// Configures all game systems for the current level, then starts the game.
        /// Call after LoadLevel.
        /// </summary>
        public void StartLevel()
        {
            if (currentLevel == null)
            {
                Debug.LogWarning("[LevelManager] No level loaded. Call LoadLevel first.");
                return;
            }

            ResetState();

            // Configure difficulty
            if (difficultyManager != null)
            {
                difficultyManager.SetLevelDifficulty(
                    currentLevel.initialSpeedMultiplier,
                    currentLevel.speedIncreaseRate
                );
            }

            // Configure star spawn rate
            if (GameManager.Instance != null)
            {
                StarController starCtrl = StarController.Instance;
                if (starCtrl != null)
                {
                    starCtrl.SetSpawnInterval(currentLevel.starSpawnRate);
                }
            }

            // Disable constrained bars
            ConfigureBarConstraints();

            levelActive = true;

            // Start the game through GameManager
            if (GameManager.Instance != null)
            {
                GameManager.Instance.StartGame();
            }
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

            int starsEarned = currentLevel.GetStarsForScore(score);

            // Save progress (only upgrades, never downgrades)
            PlayerProgress.SetLevelStars(currentLevel.levelId, starsEarned);

            // Award cauris based on score
            int caurisReward = caurisDivisor > 0 ? score / caurisDivisor : 0;
            if (caurisReward > 0)
            {
                PlayerProgress.AddCauris(caurisReward);
                GameEvents.FireCaurisEarned(caurisReward);
            }

            // Fire events
            GameEvents.FireLevelCompleted(currentLevel.levelId, starsEarned);
            GameEvents.FireLevelWon(starsEarned);

            // Transition to Result state
            if (GameManager.Instance != null)
            {
                GameManager.Instance.SetState(GameState.Result);
            }
        }

        /// <summary>
        /// Returns the next level ID (e.g. "1-3" -> "1-4", "1-16" -> "2-1").
        /// Returns null if already at the last level (6-16).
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

            return $"{world}-{level}";
        }

        public void ResetState()
        {
            levelActive = false;
            memberHitCount = 0;
            starsCollected = 0;
        }

        // --- Event Handlers ---

        private void HandleButtonPressed(string member)
        {
            if (!levelActive) return;
            if (currentLevel == null) return;

            // Count member hits for Member-type levels
            if (currentLevel.levelType == LevelType.Member &&
                member == currentLevel.targetMember)
            {
                memberHitCount++;
            }
        }

        private void HandleStarCollected(string member)
        {
            if (!levelActive) return;

            starsCollected++;
        }

        private void HandleGameOver()
        {
            levelActive = false;
        }

        // --- Objective Tracking ---

        private void UpdateObjectiveProgress()
        {
            float progress = GetObjectiveProgress();
            GameEvents.FireLevelObjectiveProgress(progress);
        }

        private float GetObjectiveProgress()
        {
            if (currentLevel == null) return 0f;

            int score = 0;
            float gameTime = 0f;

            if (GameManager.Instance != null)
            {
                if (GameManager.Instance.Score != null)
                {
                    score = GameManager.Instance.Score.CurrentScore;
                }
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

            int score = 0;
            float gameTime = 0f;

            if (GameManager.Instance != null)
            {
                if (GameManager.Instance.Score != null)
                {
                    score = GameManager.Instance.Score.CurrentScore;
                }
                gameTime = GameManager.Instance.GameTime;
            }

            bool complete = currentLevel.IsObjectiveComplete(
                score, gameTime, starsCollected, memberHitCount
            );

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

            foreach (var bar in bars)
            {
                if (bar == null) continue;

                string member = bar.MemberName;

                if (member == "pied")
                    bar.SetBarActive(currentLevel.piedEnabled);
                else if (member == "tete")
                    bar.SetBarActive(currentLevel.teteEnabled);
                else if (member == "epaule")
                    bar.SetBarActive(currentLevel.epauleEnabled);
            }
        }

        private LevelData FindLevelData(string levelId)
        {
            if (allLevels == null) return null;

            foreach (var level in allLevels)
            {
                if (level != null && level.levelId == levelId)
                {
                    return level;
                }
            }

            return null;
        }
    }
}
