using UnityEngine;

namespace MariamJongle.Data
{
    /// <summary>
    /// ScriptableObject defining a rhythm pattern for the djembe.
    /// Each beat is either a tap beat (true) or a rest beat (false).
    /// Used by BeatTracker and GrooveSystem for pattern-aware scoring.
    /// </summary>
    [CreateAssetMenu(fileName = "RhythmPattern", menuName = "MariamJongle/Rhythm Pattern")]
    public class RhythmPatternData : ScriptableObject
    {
        [Header("Identification")]
        public string patternName;
        public string displayName;

        [Header("Pattern")]
        [Tooltip("true = tap required on this beat, false = rest")]
        public bool[] beats;

        [Header("Difficulty")]
        [Range(0f, 1f)]
        public float difficultyRating;

        [Header("Visual")]
        [Tooltip("Color hint for the beat indicator")]
        public Color patternColor = Color.white;

        /// <summary>
        /// Returns whether a tap is expected at the given beat index (modulo pattern length).
        /// If no pattern is set, every beat is a tap beat (classic behavior).
        /// </summary>
        public bool IsTapBeat(int beatIndex)
        {
            if (beats == null || beats.Length == 0) return true;
            return beats[beatIndex % beats.Length];
        }

        /// <summary>
        /// Pattern length in beats.
        /// </summary>
        public int Length => beats != null ? beats.Length : 1;
    }
}
