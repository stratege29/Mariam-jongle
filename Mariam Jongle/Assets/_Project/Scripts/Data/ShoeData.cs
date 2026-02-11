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
        public ShoeType shoeType;
        public GameObject visualPrefab;

        [Header("Price")]
        public int caurisCost;
        public bool isUnlockedByDefault;

        [Header("Speed Modifiers")]
        [Tooltip("-0.2 = 20% slower on PIED bar")]
        [Range(-0.5f, 0.5f)]
        public float piedSpeedMod;
        [Range(-0.5f, 0.5f)]
        public float teteSpeedMod;
        [Range(-0.5f, 0.5f)]
        public float epauleSpeedMod;
        [Tooltip("Applied to all bars")]
        [Range(-0.3f, 0.3f)]
        public float allBarsSpeedMod;

        [Header("Bonuses")]
        [Range(0f, 0.5f)]
        public float perfectZoneMod;
        [Range(1f, 2f)]
        public float scoreMultiplier = 1f;
        [Range(0f, 0.5f)]
        public float caurisBonus;

        [Header("Special Bonus")]
        public ShoeSpecialBonus specialBonus;
        public float specialBonusValue;

        public float GetSpeedModForMember(MemberType member)
        {
            float mod = allBarsSpeedMod;
            switch (member)
            {
                case MemberType.Pied: mod += piedSpeedMod; break;
                case MemberType.Tete: mod += teteSpeedMod; break;
                case MemberType.Epaule: mod += epauleSpeedMod; break;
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

    public enum ShoeType
    {
        Barefoot,
        Tong,
        Leke,
        Tennis,
        Magre
    }

    public enum ShoeSpecialBonus
    {
        None,
        ComboExtend,
        ClutchMultiplier,
        PerfectBonus,
        GoldStarChance,
        CaurisPerGame,
        ComboSurviveClutch,
        PerfectSpawnsStar
    }
}
