using UnityEngine;
using MariamJongle.Gameplay;
using MariamJongle.UI;

namespace MariamJongle.Core
{
    /// <summary>
    /// Central game controller. Manages game state, difficulty progression,
    /// and coordinates all gameplay systems.
    /// </summary>
    public class GameManager : Singleton<GameManager>
    {
        [Header("References")]
        [SerializeField] private MariamController mariam;
        [SerializeField] private BallController ball;
        [SerializeField] private BarController[] bars;
        [SerializeField] private StarController starController;
        [SerializeField] private ScoreSystem scoreSystem;
        [SerializeField] private ComboSystem comboSystem;

        [Header("Difficulty")]
        [SerializeField] private DifficultyManager difficultyManager;

        [Header("Rhythm & Groove")]
        [SerializeField] private BeatTracker beatTracker;
        [SerializeField] private GrooveSystem grooveSystem;

        // Runtime state
        private GameState currentState = GameState.Menu;
        private bool isGriotMode;
        private bool isFeverMode;

        private void OnEnable()
        {
            GameEvents.OnBallDropped += HandleBallDropped;
        }

        private void OnDisable()
        {
            GameEvents.OnBallDropped -= HandleBallDropped;
        }

        private void HandleBallDropped()
        {
            TriggerGameOver();
        }

        // Public accessors
        public GameState CurrentState => currentState;
        public float CurrentSpeedMultiplier => difficultyManager != null ? difficultyManager.CurrentSpeedMultiplier : 1f;
        public float GameTime => difficultyManager != null ? difficultyManager.GameTime : 0f;
        public bool IsGriotMode => isGriotMode;
        public bool IsFeverMode => isFeverMode;

        // Injected references accessors (for systems that need them)
        public BarController[] Bars => bars;
        public ScoreSystem Score => scoreSystem;
        public ComboSystem Combo => comboSystem;
        public MariamController Mariam => mariam;
        public BeatTracker Beat => beatTracker;
        public GrooveSystem Groove => grooveSystem;

        private void Start()
        {
            // Auto-start the game when Gameplay scene loads
            StartGame();
        }

        private void Update()
        {
            if (currentState != GameState.Playing) return;

            if (difficultyManager != null)
            {
                difficultyManager.UpdateDifficulty(Time.deltaTime);
            }
        }

        public void SetState(GameState newState)
        {
            if (currentState == newState) return;

            currentState = newState;
            GameEvents.FireGameStateChanged(newState);

            switch (newState)
            {
                case GameState.Menu:
                    Time.timeScale = 1f;
                    break;

                case GameState.Playing:
                    Time.timeScale = 1f;
                    break;

                case GameState.Paused:
                    Time.timeScale = 0f;
                    GameEvents.FireGamePause();
                    break;

                case GameState.GameOver:
                    Time.timeScale = 1f;
                    GameEvents.FireGameOver();
                    SaveHighScore();
                    break;

                case GameState.Result:
                    Time.timeScale = 1f;
                    // Celebrate on level complete
                    if (mariam != null) mariam.PlayCelebrateAnimation();
                    if (ball != null) ball.Fall();
                    SaveHighScore();
                    break;
            }
        }

        public void StartGame()
        {
            isGriotMode = false;
            isFeverMode = false;

            // Reset core systems
            if (difficultyManager != null) difficultyManager.ResetState();
            if (scoreSystem != null) scoreSystem.ResetState();
            if (comboSystem != null) comboSystem.ResetState();

            if (bars != null)
            {
                foreach (var bar in bars)
                {
                    bar.ResetState();
                }
            }

            if (beatTracker != null) beatTracker.ResetState();
            if (grooveSystem != null) grooveSystem.ResetState();

            if (ball != null) ball.ResetState();
            if (mariam != null) mariam.ResetState();
            if (starController != null) starController.ResetState();
            if (DjembeBonusManager.Instance != null) DjembeBonusManager.Instance.ResetState();

            // Load and configure level (if LevelManager exists)
            if (LevelManager.Instance != null)
            {
                LevelManager.Instance.LoadCurrentLevel();
                LevelManager.Instance.StartLevel();
            }

            // Reset fatigue AFTER level is loaded (needs level data to check tutorial leniency)
            if (FatigueSystem.Instance != null) FatigueSystem.Instance.ResetState();

            // Check if LevelIntroUI exists in scene
            var introUI = FindFirstObjectByType<UI.LevelIntroUI>();
            if (introUI != null)
            {
                SetState(GameState.Intro);
                GameEvents.OnLevelIntroComplete += HandleIntroComplete;
            }
            else
            {
                SetState(GameState.Playing);
                GameEvents.FireGameStart();
            }
        }

        private void HandleIntroComplete()
        {
            GameEvents.OnLevelIntroComplete -= HandleIntroComplete;
            SetState(GameState.Playing);
            GameEvents.FireGameStart();
        }

        public void PauseGame()
        {
            if (currentState == GameState.Playing)
            {
                SetState(GameState.Paused);
            }
        }

        public void ResumeGame()
        {
            if (currentState == GameState.Paused)
            {
                SetState(GameState.Playing);
                GameEvents.FireGameResume();
            }
        }

        public void TriggerGameOver()
        {
            if (currentState != GameState.Playing) return;
            if (isGriotMode) return; // Invincible during Griot mode

            // Check for Bouclier bonus shield
            if (DjembeBonusManager.Instance != null && DjembeBonusManager.Instance.TryConsumeShield())
            {
                GameEvents.FireScreenFlash(new Color(1f, 1f, 0.5f), 0.5f, 0.3f);
                return;
            }

            if (mariam != null) mariam.PlayFailAnimation();
            if (ball != null) ball.Fall();

            SetState(GameState.GameOver);
        }

        public void RestartGame()
        {
            StartGame();
        }

        public void GoToMainMenu()
        {
            SetState(GameState.Menu);
            SceneLoader.LoadScene("MainMenu");
        }

        // --- Special Modes ---

        public void SetGriotMode(bool active)
        {
            isGriotMode = active;
        }

        public void SetFeverMode(bool active)
        {
            isFeverMode = active;
        }

        public void ApplyTemporarySlowdown(float multiplier)
        {
            if (difficultyManager != null)
            {
                difficultyManager.ApplyTemporarySlowdown(multiplier);
            }
        }

        public void RefillAllBars()
        {
            if (bars == null) return;
            foreach (var bar in bars)
            {
                if (bar.MemberName != "bonus")
                {
                    bar.Refill();
                }
            }
        }

        // --- Helpers ---

        private void SaveHighScore()
        {
            if (scoreSystem == null) return;

            int currentScore = scoreSystem.CurrentScore;
            int highScore = PlayerPrefs.GetInt("HighScore", 0);

            if (currentScore > highScore)
            {
                PlayerPrefs.SetInt("HighScore", currentScore);
                PlayerPrefs.Save();
            }
        }

        public int GetHighScore()
        {
            return PlayerPrefs.GetInt("HighScore", 0);
        }
    }
}
