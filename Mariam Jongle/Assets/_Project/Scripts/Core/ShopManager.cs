using UnityEngine;
using System.Collections.Generic;
using MariamJongle.Data;

namespace MariamJongle.Core
{
    public class ShopManager : Singleton<ShopManager>
    {
        [SerializeField] private EquipmentData[] allEquipment;

        private Dictionary<EquipmentType, List<EquipmentData>> categorizedItems;

        private void Start()
        {
            CategorizeItems();
        }

        private void CategorizeItems()
        {
            categorizedItems = new Dictionary<EquipmentType, List<EquipmentData>>
            {
                { EquipmentType.Ball, new List<EquipmentData>() },
                { EquipmentType.Shoes, new List<EquipmentData>() },
                { EquipmentType.Outfit, new List<EquipmentData>() }
            };

            if (allEquipment == null) return;

            foreach (var item in allEquipment)
            {
                if (item == null) continue;

                if (categorizedItems.ContainsKey(item.type))
                {
                    categorizedItems[item.type].Add(item);
                }
            }
        }

        public List<EquipmentData> GetAvailableItems(EquipmentType type)
        {
            if (categorizedItems == null) CategorizeItems();

            if (categorizedItems.TryGetValue(type, out var items))
            {
                return items;
            }

            return new List<EquipmentData>();
        }

        public bool PurchaseWithCauris(string equipmentId)
        {
            EquipmentData item = GetItemData(equipmentId);
            if (item == null) return false;

            if (PlayerProgress.IsEquipmentOwned(equipmentId)) return false;

            int cost = item.caurisCost;
            if (cost <= 0) return false;

            if (PlayerProgress.GetCauris() < cost) return false;

            PlayerProgress.SpendCauris(cost);
            PlayerProgress.UnlockEquipment(equipmentId);
            GameEvents.FireItemPurchased(equipmentId);

            return true;
        }

        public void EquipItem(string equipmentId, EquipmentType type)
        {
            if (!PlayerProgress.IsEquipmentOwned(equipmentId)) return;

            PlayerProgress.SetEquippedItem(type, equipmentId);
            GameEvents.FireEquipmentChanged(equipmentId, type);
        }

        public string GetEquippedItem(EquipmentType type)
        {
            return PlayerProgress.GetEquippedItem(type);
        }

        public bool IsItemOwned(string equipmentId)
        {
            return PlayerProgress.IsEquipmentOwned(equipmentId);
        }

        public EquipmentData GetItemData(string equipmentId)
        {
            if (allEquipment == null) return null;

            foreach (var item in allEquipment)
            {
                if (item != null && item.equipmentId == equipmentId)
                    return item;
            }

            return null;
        }
    }
}
