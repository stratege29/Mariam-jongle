using UnityEngine;

namespace MariamJongle.Data
{
    /// <summary>
    /// ScriptableObject for djembe equipment.
    /// Each djembe provides passive bonuses to the groove system.
    /// Create via Assets > Create > MariamJongle > Equipment > Djembe.
    /// </summary>
    [CreateAssetMenu(fileName = "Djembe", menuName = "MariamJongle/Equipment/Djembe")]
    public class DjembeData : ScriptableObject
    {
        [Header("Identification")]
        public string djembeId;
        public string djembeName;
        [TextArea] public string description;
        public Sprite icon;

        [Header("Rarity")]
        public EquipmentRarity rarity;

        [Header("Stats")]
        [Tooltip("Bonus to perfect window (seconds). 0 = default 100ms")]
        [Range(0f, 0.05f)]
        public float perfectWindowBonus;

        [Tooltip("Reduction of groove decay per beat (%). 0 = default")]
        [Range(0f, 50f)]
        public float decayReduction;

        [Tooltip("Bonus to score on perfect beat (%). 0 = default")]
        [Range(0f, 50f)]
        public float perfectScoreBonus;

        [Tooltip("Bonus duration for Flow State (seconds). 0 = default 5s")]
        [Range(0f, 5f)]
        public float flowStateDurationBonus;

        [Tooltip("Minimum groove level (never drops below this). 0 = can drop to 0")]
        [Range(0f, 25f)]
        public float minimumGroove;

        [Header("Price")]
        public int caurisPrice;
        public bool isPremium;

        [Header("Unlock")]
        public string unlockCondition;
        public int requiredStars;
        public int requiredWorld;
    }
}
