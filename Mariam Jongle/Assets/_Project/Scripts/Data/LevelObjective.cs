using UnityEngine;

namespace MariamJongle.Data
{
    /// <summary>
    /// Abstract base for all level objective types.
    /// Subclass this to create Score, Survival, Combo, etc. objectives.
    /// </summary>
    public abstract class LevelObjective : ScriptableObject
    {
        [Header("Identification")]
        public string objectiveId;
        public string displayName;
        [TextArea(1, 2)]
        public string description;
        public Sprite icon;

        [Header("Star Thresholds")]
        public int star1Threshold;
        public int star2Threshold;
        public int star3Threshold;

        public abstract bool IsCompleted(GameplayState state);
        public abstract float GetProgress(GameplayState state);
        public abstract string GetProgressText(GameplayState state);
        public abstract int CalculateStars(GameplayState state);
        public abstract string GetObjectiveText();

        public virtual float GetDifficultyContribution()
        {
            return 0.5f;
        }
    }
}
