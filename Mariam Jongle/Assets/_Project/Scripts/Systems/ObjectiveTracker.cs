using UnityEngine;
using UnityEngine.Events;
using MariamJongle.Data;
using MariamJongle.Core;

namespace MariamJongle.Systems
{
    /// <summary>
    /// Tracks level objective progress and fires events when milestones are reached.
    /// Reads from GameplayState and evaluates against the current LevelObjective.
    /// </summary>
    public class ObjectiveTracker : Singleton<ObjectiveTracker>
    {
        [Header("Current Objective")]
        [SerializeField] private LevelObjective currentObjective;

        [Header("State")]
        [SerializeField] private GameplayState gameState;

        [Header("Events")]
        public UnityEvent<float> OnProgressChanged;
        public UnityEvent<string> OnProgressTextChanged;
        public UnityEvent OnObjectiveCompleted;

        private bool hasNotifiedCompletion = false;

        public LevelObjective CurrentObjective => currentObjective;
        public GameplayState GameState => gameState;

        /// <summary>
        /// Sets the objective to track.
        /// </summary>
        public void SetObjective(LevelObjective objective)
        {
            currentObjective = objective;
            hasNotifiedCompletion = false;
            UpdateProgress();
        }

        /// <summary>
        /// Sets the gameplay state reference.
        /// </summary>
        public void SetGameState(GameplayState state)
        {
            gameState = state;
        }

        /// <summary>
        /// Initializes for a new game: resets state and sets objective.
        /// </summary>
        public void InitializeNewGame(LevelObjective objective)
        {
            if (gameState == null)
                gameState = new GameplayState();

            gameState.ResetState();
            SetObjective(objective);
        }

        private void Update()
        {
            if (currentObjective == null || gameState == null) return;
            if (!gameState.isPlaying) return;

            UpdateProgress();
            CheckCompletion();
        }

        private void UpdateProgress()
        {
            if (currentObjective == null || gameState == null) return;

            float progress = currentObjective.GetProgress(gameState);
            string progressText = currentObjective.GetProgressText(gameState);

            OnProgressChanged?.Invoke(progress);
            OnProgressTextChanged?.Invoke(progressText);

            GameEvents.FireLevelObjectiveProgress(progress);
        }

        private void CheckCompletion()
        {
            if (hasNotifiedCompletion) return;

            if (currentObjective.IsCompleted(gameState))
            {
                hasNotifiedCompletion = true;
                OnObjectiveCompleted?.Invoke();
            }
        }

        /// <summary>
        /// Returns the objective display text.
        /// </summary>
        public string GetObjectiveText()
        {
            return currentObjective?.GetObjectiveText() ?? "";
        }

        /// <summary>
        /// Returns stars earned based on current state.
        /// </summary>
        public int GetCurrentStars()
        {
            if (currentObjective == null || gameState == null) return 0;
            return currentObjective.CalculateStars(gameState);
        }

        /// <summary>
        /// Returns whether the objective is completed.
        /// </summary>
        public bool IsObjectiveCompleted()
        {
            if (currentObjective == null || gameState == null) return false;
            return currentObjective.IsCompleted(gameState);
        }
    }
}
