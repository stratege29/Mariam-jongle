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

        [Header("Multi-Stars (for Double/Triple)")]
        [Range(1, 3)]
        public int simultaneousStars = 1;
        [Range(0f, 0.5f)]
        public float multiStarDelay = 0.1f;

        [Header("Burst Settings")]
        public bool isBurst;
        [Range(2, 10)]
        public int burstCount = 5;
        [Range(0.1f, 1f)]
        public float burstInterval = 0.3f;

        [Header("Silence Settings")]
        public bool hasSilence;
        [Range(2f, 10f)]
        public float silenceDuration = 5f;
        [Range(1, 8)]
        public int starsAfterSilence = 4;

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
