using UnityEngine;

namespace MariamJongle.Data
{
    /// <summary>
    /// Defines how stars appear during a level (timing, member selection).
    /// </summary>
    [CreateAssetMenu(fileName = "StarPattern", menuName = "MariamJongle/Patterns/Star Pattern")]
    public class StarPatternData : ScriptableObject
    {
        [Header("Identification")]
        public string patternId;
        public string displayName;

        [Header("Pattern Type")]
        public PatternType patternType = PatternType.Random;

        [Header("Timing")]
        [Range(1f, 6f)]
        public float baseInterval = 3f;
        [Range(0f, 2f)]
        public float intervalVariation = 0.5f;

        [Header("Sequence (for Sequence pattern)")]
        public MemberType[] sequence = new MemberType[]
        {
            MemberType.Pied, MemberType.Tete, MemberType.Epaule
        };

        [Header("Star Duration")]
        [Range(2f, 6f)]
        public float starDuration = 4f;

        public MemberType GetNextMember(int currentIndex)
        {
            switch (patternType)
            {
                case PatternType.Random:
                    MemberType[] members = { MemberType.Pied, MemberType.Tete, MemberType.Epaule };
                    return members[Random.Range(0, members.Length)];
                case PatternType.Sequence:
                    if (sequence == null || sequence.Length == 0)
                    {
                        MemberType[] defaults = { MemberType.Pied, MemberType.Tete, MemberType.Epaule };
                        return defaults[Random.Range(0, defaults.Length)];
                    }
                    return sequence[currentIndex % sequence.Length];
                default:
                    return MemberType.Pied;
            }
        }

        public float GetNextDelay()
        {
            float variation = Random.Range(-intervalVariation, intervalVariation);
            return Mathf.Max(0.5f, baseInterval + variation);
        }
    }

    public enum PatternType
    {
        Random,
        Sequence,
        Double,
        Triple,
        Burst,
        Silence,
        PingPong,
        Stairs
    }

    public enum MemberType
    {
        Pied,
        Tete,
        Epaule,
        Bonus
    }
}
