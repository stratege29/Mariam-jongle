using UnityEngine;
using MariamJongle.Data;
using MariamJongle.Systems;

namespace MariamJongle.Core
{
    /// <summary>
    /// Controls multi-phase boss behavior with pattern rotation.
    /// Listens to game start and tracks elapsed time to transition between boss phases.
    /// </summary>
    public class BossPhaseController : Singleton<BossPhaseController>
    {
        [Header("Current Boss State")]
        [SerializeField] private BossPhaseData currentBossPhase;
        [SerializeField] private int currentPhaseIndex = -1;
        [SerializeField] private float bossElapsedTime = 0f;
        [SerializeField] private bool isBossActive = false;

        [Header("Mixed Mode State")]
        [SerializeField] private float mixedModeTimer = 0f;
        [SerializeField] private int currentMixedPatternIndex = 0;

        private StarPatternController patternController;

        protected override void Awake()
        {
            base.Awake();
            patternController = FindObjectOfType<StarPatternController>();
        }

        private void OnEnable()
        {
            GameEvents.OnGameStart += OnGameStart;
            GameEvents.OnGameOver += OnGameEnd;
            GameEvents.OnGamePause += OnGamePause;
            GameEvents.OnGameResume += OnGameResume;
        }

        private void OnDisable()
        {
            GameEvents.OnGameStart -= OnGameStart;
            GameEvents.OnGameOver -= OnGameEnd;
            GameEvents.OnGamePause -= OnGamePause;
            GameEvents.OnGameResume -= OnGameResume;
        }

        private void Update()
        {
            if (!isBossActive || currentBossPhase == null)
                return;

            bossElapsedTime += Time.deltaTime;

            // Check for phase transition
            int newPhaseIndex = currentBossPhase.GetPhaseAtTime(bossElapsedTime);
            if (newPhaseIndex != currentPhaseIndex)
            {
                TransitionToPhase(newPhaseIndex);
            }

            // Handle mixed mode pattern rotation
            if (currentBossPhase.IsInMixedPhase(bossElapsedTime))
            {
                UpdateMixedMode();
            }
        }

        private void OnGameStart()
        {
            // Check if current level is a boss level
            if (LevelManager.Instance == null || LevelManager.Instance.CurrentLevel == null)
                return;

            LevelData currentLevel = LevelManager.Instance.CurrentLevel;

            // Check if level has boss phase data (we'll add this field to LevelData)
            if (currentLevel.bossPhases != null)
            {
                StartBossFight(currentLevel.bossPhases);
            }
        }

        private void OnGameEnd()
        {
            EndBossFight();
        }

        private void OnGamePause()
        {
            // Pause is handled by Time.timeScale, no action needed
        }

        private void OnGameResume()
        {
            // Resume is handled by Time.timeScale, no action needed
        }

        /// <summary>
        /// Start a boss fight with the given phase data.
        /// </summary>
        public void StartBossFight(BossPhaseData phaseData)
        {
            if (phaseData == null)
            {
                Debug.LogWarning("[BossPhaseController] Cannot start boss fight: phase data is null");
                return;
            }

            currentBossPhase = phaseData;
            bossElapsedTime = 0f;
            currentPhaseIndex = -1;
            isBossActive = true;
            mixedModeTimer = 0f;
            currentMixedPatternIndex = 0;

            Debug.Log($"[BossPhaseController] Boss fight started with {phaseData.phases.Length} phases");

            // Immediately transition to phase 0
            TransitionToPhase(0);
        }

        /// <summary>
        /// End the current boss fight.
        /// </summary>
        public void EndBossFight()
        {
            if (!isBossActive)
                return;

            Debug.Log("[BossPhaseController] Boss fight ended");

            isBossActive = false;
            currentBossPhase = null;
            currentPhaseIndex = -1;
            bossElapsedTime = 0f;
        }

        /// <summary>
        /// Transition to a specific boss phase.
        /// </summary>
        private void TransitionToPhase(int phaseIndex)
        {
            if (currentBossPhase == null || phaseIndex < 0 || phaseIndex >= currentBossPhase.phases.Length)
                return;

            currentPhaseIndex = phaseIndex;
            var phase = currentBossPhase.GetPhase(phaseIndex);

            if (phase == null)
            {
                Debug.LogWarning($"[BossPhaseController] Phase {phaseIndex} is null");
                return;
            }

            // Check if entering mixed phase
            bool isMixedPhase = currentBossPhase.IsInMixedPhase(bossElapsedTime);
            string patternName = isMixedPhase ? "Mixed" : (phase.pattern != null ? phase.pattern.displayName : "Unknown");

            Debug.Log($"[BossPhaseController] Transitioning to Phase {phaseIndex + 1}/{currentBossPhase.phases.Length}: {patternName}");

            // Update pattern controller if not in mixed mode
            if (!isMixedPhase && phase.pattern != null && patternController != null)
            {
                patternController.SetPattern(phase.pattern);
            }

            // Fire event for UI/audio feedback
            GameEvents.FireBossPhaseChanged(phaseIndex + 1, patternName);
        }

        /// <summary>
        /// Handle mixed mode pattern rotation.
        /// </summary>
        private void UpdateMixedMode()
        {
            if (currentBossPhase.mixedPatterns == null || currentBossPhase.mixedPatterns.Length == 0)
                return;

            mixedModeTimer += Time.deltaTime;

            if (mixedModeTimer >= currentBossPhase.mixedModeInterval)
            {
                mixedModeTimer = 0f;

                // Randomly select a new pattern
                currentMixedPatternIndex = Random.Range(0, currentBossPhase.mixedPatterns.Length);
                var newPattern = currentBossPhase.mixedPatterns[currentMixedPatternIndex];

                if (newPattern != null && patternController != null)
                {
                    patternController.SetPattern(newPattern);
                    Debug.Log($"[BossPhaseController] Mixed mode: switched to {newPattern.displayName}");
                }
            }
        }

        /// <summary>
        /// Get the current boss phase index (1-based for UI display).
        /// </summary>
        public int GetCurrentPhaseNumber()
        {
            return currentPhaseIndex + 1;
        }

        /// <summary>
        /// Get the total number of phases in the current boss fight.
        /// </summary>
        public int GetTotalPhases()
        {
            return currentBossPhase != null ? currentBossPhase.phases.Length : 0;
        }

        /// <summary>
        /// Get elapsed time in the current boss fight.
        /// </summary>
        public float GetBossElapsedTime()
        {
            return bossElapsedTime;
        }

        /// <summary>
        /// Check if a boss fight is currently active.
        /// </summary>
        public bool IsBossActive()
        {
            return isBossActive;
        }
    }
}
