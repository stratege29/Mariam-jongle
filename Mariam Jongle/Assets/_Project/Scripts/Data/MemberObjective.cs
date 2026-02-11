using UnityEngine;

namespace MariamJongle.Data
{
    [CreateAssetMenu(fileName = "MemberObjective", menuName = "MariamJongle/Objectives/Member")]
    public class MemberObjective : LevelObjective
    {
        [Header("Member Objective")]
        [Tooltip("Which body part member to track taps for")]
        public MemberType targetMember;

        [Tooltip("Number of taps required on the target member")]
        public int targetTaps = 50;

        public override bool IsCompleted(GameplayState state)
        {
            return state.GetMemberTaps(targetMember) >= targetTaps;
        }

        public override float GetProgress(GameplayState state)
        {
            return Mathf.Clamp01((float)state.GetMemberTaps(targetMember) / targetTaps);
        }

        public override string GetProgressText(GameplayState state)
        {
            return $"{state.GetMemberTaps(targetMember)} / {targetTaps}";
        }

        public override int CalculateStars(GameplayState state)
        {
            int taps = state.GetMemberTaps(targetMember);
            if (taps >= star3Threshold) return 3;
            if (taps >= star2Threshold) return 2;
            if (taps >= star1Threshold) return 1;
            return 0;
        }

        public override string GetObjectiveText()
        {
            return $"{targetMember}: {targetTaps} jongles";
        }

        public override float GetDifficultyContribution()
        {
            return Mathf.Clamp01(targetTaps / 200f);
        }

        private void OnValidate()
        {
            if (star1Threshold < targetTaps) star1Threshold = targetTaps;
            if (star2Threshold < star1Threshold) star2Threshold = star1Threshold;
            if (star3Threshold < star2Threshold) star3Threshold = star2Threshold;
        }
    }
}
