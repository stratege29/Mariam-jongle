using UnityEngine;
using MariamJongle.Data;
using MariamJongle.Gameplay;

namespace MariamJongle.Core
{
    /// <summary>
    /// Manages difficulty progression: speed multiplier, phase transitions,
    /// and BPM track changes. Extracted from GameManager for single-responsibility.
    /// </summary>
    public class DifficultyManager : Singleton<DifficultyManager>
    {
        [Header("Configuration")]
        [SerializeField] private GameData gameData;

        // Runtime state
        private float currentSpeedMultiplier;
        private int currentPhase;
        private string currentBPMTrack = "";
        private float gameTime;

        // Public accessors
        public float CurrentSpeedMultiplier => currentSpeedMultiplier;
        public float GameTime => gameTime;
        public int CurrentPhase => currentPhase;

        /// <summary>
        /// Called each frame from GameManager.Update while game is playing.
        /// </summary>
        public void UpdateDifficulty(float deltaTime)
        {
            gameTime += deltaTime;

            UpdateSpeedMultiplier();
            UpdatePhase();
            UpdateMusicBPM();
        }

        /// <summary>
        /// Resets all difficulty state to initial values. Called on game start.
        /// </summary>
        public void ResetState()
        {
            gameTime = 0f;
            currentPhase = 1;
            currentBPMTrack = "";

            if (gameData != null)
            {
                currentSpeedMultiplier = gameData.baseSpeedMultiplier;
            }
            else
            {
                currentSpeedMultiplier = 1f;
            }
        }

        /// <summary>
        /// Applies a temporary speed multiplier (e.g. from combo slowdown).
        /// </summary>
        public void ApplyTemporarySlowdown(float multiplier)
        {
            currentSpeedMultiplier *= multiplier;
        }

        /// <summary>
        /// Sets level-specific difficulty parameters, overriding GameData defaults.
        /// </summary>
        public void SetLevelDifficulty(float initialSpeed, float increaseRate)
        {
            currentSpeedMultiplier = initialSpeed;
            // Store override rate if needed; for now GameData's rate is used
            // but the initial speed is set per-level.
        }

        /// <summary>
        /// Returns the drain rate for a specific member bar, scaled by current speed multiplier.
        /// </summary>
        public float GetMemberDrainRate(string member)
        {
            if (gameData == null) return 12f;

            float baseRate = member switch
            {
                "pied"   => gameData.piedDrainRate,
                "tete"   => gameData.teteDrainRate,
                "epaule" => gameData.epauleDrainRate,
                _        => 12f
            };

            float staggered = 1f;
            if (SpeedTypeController.Instance != null)
                staggered = SpeedTypeController.Instance.GetStaggeredMemberMultiplier(member);

            return baseRate * currentSpeedMultiplier * staggered;
        }

        /// <summary>
        /// Returns the raw drain rate for a member (before groove modifier).
        /// Used by UI to show "base" drain speed.
        /// </summary>
        public float GetRawMemberDrainRate(string member)
        {
            if (gameData == null) return 12f;
            float baseRate = member switch
            {
                "pied"   => gameData.piedDrainRate,
                "tete"   => gameData.teteDrainRate,
                "epaule" => gameData.epauleDrainRate,
                _        => 12f
            };
            return baseRate * currentSpeedMultiplier;
        }

        private void UpdateSpeedMultiplier()
        {
            if (gameData == null) return;

            float newMultiplier = Mathf.Min(
                gameData.baseSpeedMultiplier + (gameTime * gameData.speedIncreaseRate),
                gameData.maxSpeedMultiplier
            );

            // Apply SpeedType modulation
            if (SpeedTypeController.Instance != null)
            {
                newMultiplier = SpeedTypeController.Instance.GetModifiedSpeed(newMultiplier, Time.deltaTime);
            }

            if (!Mathf.Approximately(newMultiplier, currentSpeedMultiplier))
            {
                currentSpeedMultiplier = newMultiplier;
                GameEvents.FireSpeedMultiplierChanged(currentSpeedMultiplier);
            }
        }

        private void UpdatePhase()
        {
            if (gameData == null) return;

            int newPhase = 1;

            if (gameTime >= gameData.phase5Time)
                newPhase = 5;
            else if (gameTime >= gameData.phase4Time)
                newPhase = 4;
            else if (gameTime >= gameData.phase3Time)
                newPhase = 3;
            else if (gameTime >= gameData.phase2Time)
                newPhase = 2;

            if (newPhase != currentPhase)
            {
                currentPhase = newPhase;
                GameEvents.FireDifficultyPhaseChanged(currentPhase);
            }
        }

        private void UpdateMusicBPM()
        {
            if (gameData == null) return;

            string targetTrack;
            if (gameTime > gameData.phase3Time)
            {
                targetTrack = "Gameplay_150BPM";
            }
            else if (gameTime > gameData.phase2Time)
            {
                targetTrack = "Gameplay_120BPM";
            }
            else
            {
                return;
            }

            if (targetTrack != currentBPMTrack)
            {
                currentBPMTrack = targetTrack;
                GameEvents.FireMusicBPMChanged(targetTrack);
            }
        }
    }
}
