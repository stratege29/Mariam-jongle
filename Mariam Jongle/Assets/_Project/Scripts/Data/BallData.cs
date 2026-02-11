using UnityEngine;

namespace MariamJongle.Data
{
    /// <summary>
    /// Defines ball equipment with physics and gameplay modifiers.
    /// </summary>
    [CreateAssetMenu(fileName = "Ball", menuName = "MariamJongle/Equipment/Ball")]
    public class BallData : ScriptableObject
    {
        [Header("Identification")]
        public string ballId;
        public string displayName;
        [TextArea(1, 2)]
        public string description;
        public Sprite icon;
        public Rarity rarity = Rarity.Common;

        [Header("Price")]
        public int caurisCost;
        public bool isUnlockedByDefault;

        [Header("Physics")]
        [Tooltip("0.5 = floaty, 1.5 = falls fast")]
        [Range(0.3f, 2.5f)]
        public float gravityMultiplier = 1f;
        [Range(0.5f, 2f)]
        public float bounceMultiplier = 1f;
        [Range(0.5f, 1.5f)]
        public float sizeMultiplier = 1f;

        [Header("Gameplay")]
        [Range(-0.3f, 0.3f)]
        public float barsSpeedMod;
        [Range(1f, 2f)]
        public float scoreMultiplier = 1f;

        [Header("Gameplay Extended")]
        [Range(0f, 1f)]
        public float starFrequencyBonus;
        [Range(0f, 0.5f)]
        public float perfectZoneMod;

        [Header("Special Effect")]
        public BallSpecialEffect specialEffect;
        public float specialEffectValue;
        public float specialEffectInterval;

        [Header("Visual")]
        public GameObject prefab;
        public Material ballMaterial;
        public Color glowColor = Color.white;

        [Header("Visual Effects")]
        public TrailRenderer trailPrefab;
        public ParticleSystem hitEffectPrefab;
    }

    public enum BallSpecialEffect
    {
        None,
        AutoClutchRebound,
        AccelerateOverTime,
        RandomFreeze,
        ConsecutivePerfectCombo,
        BonusPiedPoints,
        ChangeProperties,
        AllBonusUp
    }
}
