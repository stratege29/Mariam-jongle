using UnityEngine;

namespace MariamJongle.Data
{
    public enum BonusEffectType
    {
        FreezeDrain,       // Coupé: stops member bar drain
        SlowTempo,         // Décalé: tempo slowdown
        DoubleScore,       // Atalaku: score multiplier
        RefillLowest,      // Magie: instant refill lowest bar
        StarBoost,         // Griot: faster star spawns
        Shield             // Bouclier: prevent next game-over
    }

    /// <summary>
    /// ScriptableObject defining a djembe bonus type.
    /// Bonuses appear on the djembe button and are activated by rhythm-matched taps.
    /// Create via Assets > Create > MariamJongle > Djembe Bonus Type.
    /// </summary>
    [CreateAssetMenu(fileName = "DjembeBonus", menuName = "MariamJongle/Djembe Bonus Type")]
    public class DjembeBonusType : ScriptableObject
    {
        [Header("Identification")]
        public string bonusId;
        public string displayName;
        [TextArea(2, 3)]
        public string description;
        public Sprite icon;

        [Header("Activation")]
        [Tooltip("Minimum groove tier required for this bonus to spawn (0-4)")]
        [Range(0, 4)]
        public int minGrooveTier;

        [Tooltip("Number of on-beat taps required to activate (2-4)")]
        [Range(2, 4)]
        public int activationBeats = 3;

        [Tooltip("Relative weight for random selection (higher = more common)")]
        [Range(1, 10)]
        public int spawnWeight = 5;

        [Header("Effect")]
        public BonusEffectType effectType;

        [Tooltip("Effect duration in seconds (for timed effects)")]
        [Range(0f, 15f)]
        public float duration = 5f;

        [Tooltip("Effect strength multiplier (usage varies by type)")]
        [Range(0.5f, 3f)]
        public float strength = 1f;

        [Header("Timing Quality")]
        [Tooltip("Effect multiplier for Good timing (Perfect = 1.0)")]
        [Range(0.5f, 1f)]
        public float goodTimingMultiplier = 0.7f;

        [Header("Visual")]
        public Color effectColor = Color.white;

        [Header("Penalties")]
        [Tooltip("Groove penalty if bonus is missed (0-15)")]
        [Range(0f, 15f)]
        public float missedPenalty = 5f;
    }
}
