using UnityEngine;

namespace MariamJongle.Data
{
    [CreateAssetMenu(fileName = "ComboObjective", menuName = "MariamJongle/Objectives/Combo")]
    public class ComboObjective : LevelObjective
    {
        [Header("Combo Objective")]
        [Tooltip("Number of stars to collect")]
        public int targetStars = 10;

        public override bool IsCompleted(GameplayState state)
        {
            return state.starsCollected >= targetStars;
        }

        public override float GetProgress(GameplayState state)
        {
            return Mathf.Clamp01((float)state.starsCollected / targetStars);
        }

        public override string GetProgressText(GameplayState state)
        {
            return $"{state.starsCollected} / {targetStars}";
        }

        public override int CalculateStars(GameplayState state)
        {
            if (state.starsCollected >= star3Threshold) return 3;
            if (state.starsCollected >= star2Threshold) return 2;
            if (state.starsCollected >= star1Threshold) return 1;
            return 0;
        }

        public override string GetObjectiveText()
        {
            return $"Collecte: {targetStars} étoiles";
        }

        public override float GetDifficultyContribution()
        {
            return Mathf.Clamp01(targetStars / 30f);
        }

        private void OnValidate()
        {
            if (star1Threshold < targetStars) star1Threshold = targetStars;
            if (star2Threshold < star1Threshold) star2Threshold = star1Threshold;
            if (star3Threshold < star2Threshold) star3Threshold = star2Threshold;
        }
    }
}
