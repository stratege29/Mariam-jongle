using UnityEngine;

namespace MariamJongle.Data
{
    [CreateAssetMenu(fileName = "SurvivalObjective", menuName = "MariamJongle/Objectives/Survival")]
    public class SurvivalObjective : LevelObjective
    {
        [Header("Survival Objective")]
        [Tooltip("Minimum survival time in seconds")]
        public float targetTime = 60f;

        public override bool IsCompleted(GameplayState state)
        {
            return state.elapsedTime >= targetTime;
        }

        public override float GetProgress(GameplayState state)
        {
            return Mathf.Clamp01(state.elapsedTime / targetTime);
        }

        public override string GetProgressText(GameplayState state)
        {
            int currentSec = Mathf.FloorToInt(state.elapsedTime);
            int targetSec = Mathf.FloorToInt(targetTime);
            return $"{currentSec}s / {targetSec}s";
        }

        public override int CalculateStars(GameplayState state)
        {
            if (state.elapsedTime >= star3Threshold) return 3;
            if (state.elapsedTime >= star2Threshold) return 2;
            if (state.elapsedTime >= star1Threshold) return 1;
            return 0;
        }

        public override string GetObjectiveText()
        {
            return $"Survie: {targetTime:F0} secondes";
        }

        public override float GetDifficultyContribution()
        {
            return Mathf.Clamp01(targetTime / 120f);
        }

        private void OnValidate()
        {
            if (star1Threshold < targetTime) star1Threshold = Mathf.RoundToInt(targetTime);
            if (star2Threshold < star1Threshold) star2Threshold = star1Threshold;
            if (star3Threshold < star2Threshold) star3Threshold = star2Threshold;
        }
    }
}
