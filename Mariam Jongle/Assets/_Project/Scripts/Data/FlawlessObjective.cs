using UnityEngine;

namespace MariamJongle.Data
{
    [CreateAssetMenu(fileName = "FlawlessObjective", menuName = "MariamJongle/Objectives/Flawless")]
    public class FlawlessObjective : LevelObjective
    {
        [Header("Flawless Objective")]
        [Tooltip("Minimum number of stars to collect with zero misses")]
        public int minimumStars = 8;

        public override bool IsCompleted(GameplayState state)
        {
            return state.missedStars == 0 && state.starsCollected >= minimumStars;
        }

        public override float GetProgress(GameplayState state)
        {
            if (state.missedStars > 0) return 0f;
            return Mathf.Clamp01((float)state.starsCollected / minimumStars);
        }

        public override string GetProgressText(GameplayState state)
        {
            if (state.missedStars > 0)
                return $"Raté: {state.missedStars} étoile(s)";
            return $"{state.starsCollected} / {minimumStars}";
        }

        public override int CalculateStars(GameplayState state)
        {
            if (state.missedStars > 0) return 0;
            if (state.starsCollected >= star3Threshold) return 3;
            if (state.starsCollected >= star2Threshold) return 2;
            if (state.starsCollected >= star1Threshold) return 1;
            return 0;
        }

        public override string GetObjectiveText()
        {
            return $"0 étoile ratée (min {minimumStars})";
        }

        public override float GetDifficultyContribution()
        {
            return Mathf.Clamp01(minimumStars / 20f);
        }

        private void OnValidate()
        {
            if (star1Threshold < minimumStars) star1Threshold = minimumStars;
            if (star2Threshold < star1Threshold) star2Threshold = star1Threshold;
            if (star3Threshold < star2Threshold) star3Threshold = star2Threshold;
        }
    }
}
