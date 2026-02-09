using UnityEngine;

namespace MariamJongle.Data
{
    [CreateAssetMenu(fileName = "ScoreObjective", menuName = "MariamJongle/Objectives/Score")]
    public class ScoreObjective : LevelObjective
    {
        [Header("Score Objective")]
        [Tooltip("Minimum score to complete the level")]
        public int targetScore = 1000;

        public override bool IsCompleted(GameplayState state)
        {
            return state.currentScore >= targetScore;
        }

        public override float GetProgress(GameplayState state)
        {
            return Mathf.Clamp01((float)state.currentScore / targetScore);
        }

        public override string GetProgressText(GameplayState state)
        {
            return $"{state.currentScore:N0} / {targetScore:N0}";
        }

        public override int CalculateStars(GameplayState state)
        {
            if (state.currentScore >= star3Threshold) return 3;
            if (state.currentScore >= star2Threshold) return 2;
            if (state.currentScore >= star1Threshold) return 1;
            return 0;
        }

        public override string GetObjectiveText()
        {
            return $"Score: {targetScore:N0} pts";
        }

        public override float GetDifficultyContribution()
        {
            return Mathf.Clamp01(targetScore / 10000f);
        }

        private void OnValidate()
        {
            if (star1Threshold < targetScore) star1Threshold = targetScore;
            if (star2Threshold < star1Threshold) star2Threshold = star1Threshold;
            if (star3Threshold < star2Threshold) star3Threshold = star2Threshold;
        }
    }
}
