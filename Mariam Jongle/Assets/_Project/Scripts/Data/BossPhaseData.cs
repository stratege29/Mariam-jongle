using UnityEngine;

namespace MariamJongle.Data
{
    /// <summary>
    /// Defines a phase schedule for boss levels with pattern rotation.
    /// Each phase specifies a pattern to use and duration before transitioning.
    /// </summary>
    [CreateAssetMenu(fileName = "BossPhase_", menuName = "Mariam Jongle/Data/Boss Phase Data")]
    public class BossPhaseData : ScriptableObject
    {
        [System.Serializable]
        public class Phase
        {
            [Tooltip("Pattern to use during this phase")]
            public StarPatternData pattern;

            [Tooltip("Duration of this phase in seconds")]
            public float duration = 15f;

            [Tooltip("Custom star spawn interval for this phase (0 = use pattern default)")]
            public float customInterval = 0f;

            [Tooltip("Custom speed multiplier for this phase (0 = use level default)")]
            public float customSpeed = 0f;
        }

        [Header("Boss Phase Configuration")]
        [Tooltip("Sequential phases for this boss level")]
        public Phase[] phases = new Phase[8];

        [Header("Final Phase (Mixed Mode)")]
        [Tooltip("Enable pattern mixing in the final phase")]
        public bool enableMixedFinalPhase = true;

        [Tooltip("Patterns to randomly mix in the final phase")]
        public StarPatternData[] mixedPatterns;

        [Tooltip("Interval between pattern switches in mixed mode (seconds)")]
        public float mixedModeInterval = 2f;

        [Header("Progression")]
        [Tooltip("Total duration of boss fight (should match sum of phase durations)")]
        public float totalDuration = 120f;

        /// <summary>
        /// Get the phase at a specific index.
        /// </summary>
        public Phase GetPhase(int index)
        {
            if (index < 0 || index >= phases.Length)
                return null;
            return phases[index];
        }

        /// <summary>
        /// Get the phase for a given time in the boss fight.
        /// </summary>
        public int GetPhaseAtTime(float elapsedTime)
        {
            float accumulated = 0f;
            for (int i = 0; i < phases.Length; i++)
            {
                accumulated += phases[i].duration;
                if (elapsedTime < accumulated)
                    return i;
            }
            // Return last phase if time exceeded
            return phases.Length - 1;
        }

        /// <summary>
        /// Check if currently in the final mixed phase.
        /// </summary>
        public bool IsInMixedPhase(float elapsedTime)
        {
            if (!enableMixedFinalPhase || mixedPatterns == null || mixedPatterns.Length == 0)
                return false;

            int currentPhase = GetPhaseAtTime(elapsedTime);
            return currentPhase == phases.Length - 1;
        }
    }
}
