using UnityEngine;
using TMPro;
using UnityEngine.UI;
using MariamJongle.Core;
using MariamJongle.Data;

namespace MariamJongle.UI
{
    public class ShopUI : MonoBehaviour
    {
        [Header("Tabs")]
        [SerializeField] private Button ballTabButton;
        [SerializeField] private Button shoesTabButton;
        [SerializeField] private Button outfitTabButton;

        [Header("Item Grid")]
        [SerializeField] private Transform itemContainer;
        [SerializeField] private GameObject itemPrefab;

        [Header("Item Detail")]
        [SerializeField] private GameObject detailPanel;
        [SerializeField] private Image detailIcon;
        [SerializeField] private TextMeshProUGUI detailName;
        [SerializeField] private TextMeshProUGUI detailDescription;
        [SerializeField] private TextMeshProUGUI detailPrice;
        [SerializeField] private Button buyButton;
        [SerializeField] private Button equipButton;

        [Header("Header")]
        [SerializeField] private TextMeshProUGUI caurisBalanceText;

        [Header("Navigation")]
        [SerializeField] private Button backButton;

        private EquipmentType currentCategory = EquipmentType.Ball;
        private string selectedItemId;

        private void Start()
        {
            if (ballTabButton != null)
                ballTabButton.onClick.AddListener(() => ShowCategory(EquipmentType.Ball));
            if (shoesTabButton != null)
                shoesTabButton.onClick.AddListener(() => ShowCategory(EquipmentType.Shoes));
            if (outfitTabButton != null)
                outfitTabButton.onClick.AddListener(() => ShowCategory(EquipmentType.Outfit));

            if (buyButton != null)
                buyButton.onClick.AddListener(OnBuyClicked);
            if (equipButton != null)
                equipButton.onClick.AddListener(OnEquipClicked);
            if (backButton != null)
                backButton.onClick.AddListener(OnBackClicked);

            if (detailPanel != null)
                detailPanel.SetActive(false);

            UpdateCaurisBalance();
            ShowCategory(EquipmentType.Ball);
        }

        public void ShowCategory(EquipmentType type)
        {
            currentCategory = type;
            selectedItemId = null;

            if (detailPanel != null)
                detailPanel.SetActive(false);

            ClearItemGrid();

            if (ShopManager.Instance == null) return;

            var items = ShopManager.Instance.GetAvailableItems(type);
            foreach (var item in items)
            {
                CreateItemEntry(item);
            }

            UpdateCaurisBalance();
        }

        private void ClearItemGrid()
        {
            if (itemContainer == null) return;

            for (int i = itemContainer.childCount - 1; i >= 0; i--)
            {
                Destroy(itemContainer.GetChild(i).gameObject);
            }
        }

        private void CreateItemEntry(EquipmentData item)
        {
            if (itemPrefab == null || itemContainer == null) return;

            GameObject entry = Instantiate(itemPrefab, itemContainer);

            var icon = entry.GetComponentInChildren<Image>();
            if (icon != null && item.icon != null)
                icon.sprite = item.icon;

            var nameText = entry.GetComponentInChildren<TextMeshProUGUI>();
            if (nameText != null)
                nameText.text = item.displayName;

            var button = entry.GetComponent<Button>();
            if (button == null)
                button = entry.GetComponentInChildren<Button>();

            if (button != null)
            {
                string itemId = item.equipmentId;
                button.onClick.AddListener(() => OnItemSelected(itemId));
            }
        }

        public void OnItemSelected(string equipmentId)
        {
            selectedItemId = equipmentId;

            if (ShopManager.Instance == null) return;

            EquipmentData item = ShopManager.Instance.GetItemData(equipmentId);
            if (item == null) return;

            UpdateDetailPanel(item);
        }

        private void UpdateDetailPanel(EquipmentData item)
        {
            if (detailPanel != null)
                detailPanel.SetActive(true);

            if (detailIcon != null && item.icon != null)
                detailIcon.sprite = item.icon;

            if (detailName != null)
                detailName.text = item.displayName;

            if (detailDescription != null)
                detailDescription.text = item.description;

            bool isOwned = PlayerProgress.IsEquipmentOwned(item.equipmentId);
            string equippedId = PlayerProgress.GetEquippedItem(item.type);
            bool isEquipped = equippedId == item.equipmentId;

            if (detailPrice != null)
            {
                if (isOwned)
                    detailPrice.text = isEquipped ? "Equipe" : "Possede";
                else
                    detailPrice.text = $"{item.caurisCost} Cauris";
            }

            if (buyButton != null)
                buyButton.gameObject.SetActive(!isOwned && item.caurisCost > 0);

            if (equipButton != null)
                equipButton.gameObject.SetActive(isOwned && !isEquipped);
        }

        private void OnBuyClicked()
        {
            if (string.IsNullOrEmpty(selectedItemId)) return;
            if (ShopManager.Instance == null) return;

            bool success = ShopManager.Instance.PurchaseWithCauris(selectedItemId);
            if (success)
            {
                ShowCategory(currentCategory);
                OnItemSelected(selectedItemId);
            }
        }

        private void OnEquipClicked()
        {
            if (string.IsNullOrEmpty(selectedItemId)) return;
            if (ShopManager.Instance == null) return;

            ShopManager.Instance.EquipItem(selectedItemId, currentCategory);
            ShowCategory(currentCategory);
            OnItemSelected(selectedItemId);
        }

        private void OnBackClicked()
        {
            SceneLoader.LoadMainMenu();
        }

        private void UpdateCaurisBalance()
        {
            if (caurisBalanceText != null)
                caurisBalanceText.text = PlayerProgress.GetCauris().ToString();
        }

        private void OnDestroy()
        {
            if (ballTabButton != null)
                ballTabButton.onClick.RemoveAllListeners();
            if (shoesTabButton != null)
                shoesTabButton.onClick.RemoveAllListeners();
            if (outfitTabButton != null)
                outfitTabButton.onClick.RemoveAllListeners();
            if (buyButton != null)
                buyButton.onClick.RemoveListener(OnBuyClicked);
            if (equipButton != null)
                equipButton.onClick.RemoveListener(OnEquipClicked);
            if (backButton != null)
                backButton.onClick.RemoveListener(OnBackClicked);
        }
    }
}
