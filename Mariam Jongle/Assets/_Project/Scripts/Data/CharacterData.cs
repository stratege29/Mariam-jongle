using UnityEngine;

namespace MariamJongle.Data
{
    /// <summary>
    /// Defines a playable character's stats, bonuses, and unlock conditions.
    /// </summary>
    [CreateAssetMenu(fileName = "Character", menuName = "MariamJongle/Characters/Character")]
    public class CharacterData : ScriptableObject
    {
        [Header("Identification")]
        public string characterId;
        public string displayName;
        public string title;
        [TextArea(2, 4)]
        public string description;
        public Sprite portrait;
        public GameObject prefab;

        [Header("Unlock")]
        public bool isUnlockedByDefault = true;
        public int unlockCost;
        public string unlockRequirement;

        [Header("Bar Speed Modifiers")]
        [Tooltip("1.0 = normal, 0.8 = 20% slower")]
        [Range(0.5f, 1.5f)]
        public float piedSpeedMod = 1.0f;
        [Range(0.5f, 1.5f)]
        public float teteSpeedMod = 1.0f;
        [Range(0.5f, 1.5f)]
        public float epauleSpeedMod = 1.0f;

        [Header("Passive Bonuses")]
        [Range(1.0f, 1.5f)]
        public float comboMultiplier = 1.0f;
        [Range(0f, 0.3f)]
        public float starFrequencyBonus = 0f;
        [Range(0f, 0.3f)]
        public float scoreBonus = 0f;

        [Header("Special Abilities")]
        [Tooltip("Bonus points per PIED tap (Hassan = 5)")]
        public int piedBonusPoints;

        [Header("Difficulty")]
        [Range(0.8f, 1.2f)]
        public float difficultyModifier = 1.0f;

        [Header("Alternative Unlock")]
        public bool hasAlternativeUnlock;
        public int alternativeUnlockCaurisCost;

        [Header("Audio")]
        public AudioClip[] voiceClutch;
        public AudioClip[] voiceCombo5;
        public AudioClip[] voiceCombo10;
        public AudioClip[] voiceGameOver;

        public float GetAverageSpeedMod()
        {
            return (piedSpeedMod + teteSpeedMod + epauleSpeedMod) / 3f;
        }
    }
}
