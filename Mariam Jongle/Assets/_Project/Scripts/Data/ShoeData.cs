using UnityEngine;

namespace MariamJongle.Data
{
    /// <summary>
    /// Defines shoe equipment with speed modifiers and bonuses.
    /// </summary>
    [CreateAssetMenu(fileName = "Shoe", menuName = "MariamJongle/Equipment/Shoe")]
    public class ShoeData : ScriptableObject
    {
        [Header("Identification")]
        public string shoeId;
        public string displayName;
        [TextArea(1, 2)]
        public string description;
        public Sprite icon;
        public Rarity rarity = Rarity.Common;

        [Header("Price")]
        public int caurisCost;
        public bool isUnlockedByDefault;

        [Header("Speed Modifiers")]
        [Tooltip("-0.2 = 20% slower on PIED bar")]
        [Range(-0.5f, 0.5f)]
        public float piedSpeedMod;
        [Tooltip("Applied to all bars")]
        [Range(-0.3f, 0.3f)]
        public float allBarsSpeedMod;

        [Header("Bonuses")]
        [Range(0f, 0.5f)]
        public float perfectZoneMod;
        [Range(1f, 2f)]
        public float scoreMultiplier = 1f;

        /// <summary>
        /// Calculates total speed modifier for a specific member.
        /// </summary>
        public float GetSpeedModForMember(MemberType member)
        {
            float mod = allBarsSpeedMod;
            if (member == MemberType.Pied)
            {
                mod += piedSpeedMod;
            }
            return 1f + mod;
        }
    }

    public enum Rarity
    {
        Common,
        Rare,
        Epic,
        Legendary,
        Mythic
    }
}
