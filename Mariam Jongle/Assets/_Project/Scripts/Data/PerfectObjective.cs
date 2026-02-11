using UnityEngine;

namespace MariamJongle.Data
{
    [CreateAssetMenu(fileName = "PerfectObjective", menuName = "MariamJongle/Objectives/Perfect")]
    public class PerfectObjective : LevelObjective
    {
        [Header("Perfect Objective")]
        [Tooltip("Number of perfect taps required to complete")]
        public int targetPerfects = 30;

        [Tooltip("If true, clutch taps also count toward the perfect count")]
        public bool includeClutch = true;

        public override bool IsCompleted(GameplayState state)
        {
            return GetPerfectCount(state) >= targetPerfects;
        }

        public override float GetProgress(GameplayState state)
        {
            return Mathf.Clamp01((float)GetPerfectCount(state) / targetPerfects);
        }

        public override string GetProgressText(GameplayState state)
        {
            return $"{GetPerfectCount(state)} / {targetPerfects}";
        }

        public override int CalculateStars(GameplayState state)
        {
            int count = GetPerfectCount(state);
            if (count >= star3Threshold) return 3;
            if (count >= star2Threshold) return 2;
            if (count >= star1Threshold) return 1;
            return 0;
        }

        public override string GetObjectiveText()
        {
            return $"{targetPerfects} taps parfaits";
        }

        public override float GetDifficultyContribution()
        {
            return Mathf.Clamp01(targetPerfects / 100f);
        }

        private int GetPerfectCount(GameplayState state)
        {
            return includeClutch ? state.perfectTaps + state.clutchTaps : state.perfectTaps;
        }

        private void OnValidate()
        {
            if (star1Threshold < targetPerfects) star1Threshold = targetPerfects;
            if (star2Threshold < star1Threshold) star2Threshold = star1Threshold;
            if (star3Threshold < star2Threshold) star3Threshold = star2Threshold;
        }
    }
}
