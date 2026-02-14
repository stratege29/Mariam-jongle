using UnityEngine;

namespace MariamJongle.Data
{
    /// <summary>
    /// ScriptableObject for cosmetic equipment (balls, shoes, outfits).
    /// Create via Assets > Create > MariamJongle > Equipment.
    /// </summary>
    [CreateAssetMenu(fileName = "Equipment", menuName = "MariamJongle/Equipment")]
    public class EquipmentData : ScriptableObject
    {
        [Header("Identification")]
        public string equipmentId;
        public string displayName;
        [TextArea] public string description;
        public EquipmentType type;
        public EquipmentRarity rarity;

        [Header("Visuals")]
        public Sprite icon;
        public Sprite previewImage;
        public Material material;        // For ball skins
        public GameObject prefabOverride; // For model swaps

        [Header("Acquisition")]
        public int caurisCost;           // 0 = not purchasable with cauris
        public bool isDefault;           // Available from start
        public string unlockCondition;   // e.g. "world_1_complete", "combo_30"

        [Header("Optional Gameplay Bonus")]
        [Tooltip("Percentage bonus to bar drain speed reduction (cosmetic games often skip this)")]
        [Range(0f, 0.1f)] public float drainReductionBonus = 0f;
    }

    public enum EquipmentType
    {
        Ball,
        Shoes,
        Outfit,
        Djembe
    }

    public enum EquipmentRarity
    {
        Common,
        Uncommon,
        Rare,
        Epic,
        Legendary
    }
}
