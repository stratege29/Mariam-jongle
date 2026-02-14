using UnityEngine;

namespace MariamJongle.Data
{
    /// <summary>
    /// Level objective based on groove performance.
    /// Conditions: maintain groove above threshold, reach Flow State, average groove,
    /// perfect beats on djembe, or chain combos.
    /// Tracks its own runtime state via UpdateTracking() and Record*() calls from LevelManager.
    /// </summary>
    [CreateAssetMenu(fileName = "GrooveObjective", menuName = "MariamJongle/Objectives/Groove")]
    public class GrooveObjective : LevelObjective
    {
        public enum GrooveCondition
        {
            MaintainAbove,       // Groove >= threshold for X cumulative seconds
            ReachFlowState,      // Reach Flow State X times
            AverageGroove,       // Average groove over the level >= threshold
            PerfectBeats,        // X perfect beats on the djembe
            ChainCombos          // Complete X chain combos
        }

        [Header("Groove Objective")]
        public GrooveCondition condition;

        [Header("Threshold")]
        [Range(0f, 100f)]
        public float grooveThreshold = 75f;

        [Header("Target")]
        public int targetCount = 1;
        public float targetDuration = 30f;

        // --- Runtime tracking (non-serialized) ---
        [System.NonSerialized] public float maintainTimer;
        [System.NonSerialized] public int flowStateCount;
        [System.NonSerialized] public float grooveSum;
        [System.NonSerialized] public int grooveSamples;
        [System.NonSerialized] public int perfectBeatCount;
        [System.NonSerialized] public int chainComboCount;

        public override bool IsCompleted(GameplayState state)
        {
            return GetProgress(state) >= 1f;
        }

        public override float GetProgress(GameplayState state)
        {
            return condition switch
            {
                GrooveCondition.MaintainAbove =>
                    targetDuration > 0f ? Mathf.Clamp01(maintainTimer / targetDuration) : 0f,
                GrooveCondition.ReachFlowState =>
                    targetCount > 0 ? Mathf.Clamp01((float)flowStateCount / targetCount) : 0f,
                GrooveCondition.AverageGroove =>
                    grooveSamples > 0 && grooveThreshold > 0f
                        ? Mathf.Clamp01((grooveSum / grooveSamples) / grooveThreshold)
                        : 0f,
                GrooveCondition.PerfectBeats =>
                    targetCount > 0 ? Mathf.Clamp01((float)perfectBeatCount / targetCount) : 0f,
                GrooveCondition.ChainCombos =>
                    targetCount > 0 ? Mathf.Clamp01((float)chainComboCount / targetCount) : 0f,
                _ => 0f
            };
        }

        public override string GetProgressText(GameplayState state)
        {
            return condition switch
            {
                GrooveCondition.MaintainAbove =>
                    $"{maintainTimer:F1}s / {targetDuration:F0}s",
                GrooveCondition.ReachFlowState =>
                    $"{flowStateCount} / {targetCount}",
                GrooveCondition.AverageGroove =>
                    grooveSamples > 0
                        ? $"{(grooveSum / grooveSamples):F0}% / {grooveThreshold:F0}%"
                        : $"0% / {grooveThreshold:F0}%",
                GrooveCondition.PerfectBeats =>
                    $"{perfectBeatCount} / {targetCount}",
                GrooveCondition.ChainCombos =>
                    $"{chainComboCount} / {targetCount}",
                _ => "0%"
            };
        }

        public override int CalculateStars(GameplayState state)
        {
            int metric = GetMetricValue();
            if (metric >= star3Threshold) return 3;
            if (metric >= star2Threshold) return 2;
            if (metric >= star1Threshold) return 1;
            return 0;
        }

        public override string GetObjectiveText()
        {
            return condition switch
            {
                GrooveCondition.MaintainAbove =>
                    $"Groove {grooveThreshold}%+ pendant {targetDuration}s",
                GrooveCondition.ReachFlowState =>
                    $"Atteins le Flow State {targetCount} fois",
                GrooveCondition.AverageGroove =>
                    $"Groove moyen > {grooveThreshold}%",
                GrooveCondition.PerfectBeats =>
                    $"{targetCount} perfect beats",
                GrooveCondition.ChainCombos =>
                    $"{targetCount} chain combos",
                _ => "Objectif groove"
            };
        }

        public override float GetDifficultyContribution()
        {
            return condition switch
            {
                GrooveCondition.MaintainAbove => 0.7f,
                GrooveCondition.ReachFlowState => 0.9f,
                GrooveCondition.AverageGroove => 0.5f,
                GrooveCondition.PerfectBeats => 0.6f,
                GrooveCondition.ChainCombos => 0.8f,
                _ => 0.5f
            };
        }

        /// <summary>
        /// Called each frame by LevelManager during gameplay to track groove metrics.
        /// </summary>
        public void UpdateTracking(float currentGroove, float deltaTime)
        {
            grooveSum += currentGroove;
            grooveSamples++;

            if (condition == GrooveCondition.MaintainAbove)
            {
                if (currentGroove >= grooveThreshold)
                    maintainTimer += deltaTime;
            }
        }

        public void RecordFlowState()
        {
            flowStateCount++;
        }

        public void RecordPerfectBeat()
        {
            perfectBeatCount++;
        }

        public void RecordChainCombo()
        {
            chainComboCount++;
        }

        public void ResetTracking()
        {
            maintainTimer = 0f;
            flowStateCount = 0;
            grooveSum = 0f;
            grooveSamples = 0;
            perfectBeatCount = 0;
            chainComboCount = 0;
        }

        /// <summary>
        /// Returns the integer metric value used for star threshold comparison.
        /// </summary>
        private int GetMetricValue()
        {
            return condition switch
            {
                GrooveCondition.MaintainAbove => (int)maintainTimer,
                GrooveCondition.ReachFlowState => flowStateCount,
                GrooveCondition.AverageGroove =>
                    grooveSamples > 0 ? (int)(grooveSum / grooveSamples) : 0,
                GrooveCondition.PerfectBeats => perfectBeatCount,
                GrooveCondition.ChainCombos => chainComboCount,
                _ => 0
            };
        }

        private void OnValidate()
        {
            if (star1Threshold == 0 && star2Threshold == 0 && star3Threshold == 0)
            {
                // Auto-populate sensible defaults based on condition
                switch (condition)
                {
                    case GrooveCondition.MaintainAbove:
                        star1Threshold = (int)targetDuration;
                        star2Threshold = (int)(targetDuration * 1.5f);
                        star3Threshold = (int)(targetDuration * 2f);
                        break;
                    case GrooveCondition.ReachFlowState:
                        star1Threshold = targetCount;
                        star2Threshold = targetCount + 1;
                        star3Threshold = targetCount + 2;
                        break;
                    case GrooveCondition.AverageGroove:
                        star1Threshold = (int)grooveThreshold;
                        star2Threshold = (int)(grooveThreshold + 10);
                        star3Threshold = (int)(grooveThreshold + 20);
                        break;
                    case GrooveCondition.PerfectBeats:
                        star1Threshold = targetCount;
                        star2Threshold = targetCount * 2;
                        star3Threshold = targetCount * 3;
                        break;
                    case GrooveCondition.ChainCombos:
                        star1Threshold = targetCount;
                        star2Threshold = targetCount + 1;
                        star3Threshold = targetCount + 2;
                        break;
                }
            }
        }
    }
}
