using UnityEngine;
using System;
using System.Collections.Generic;
using MariamJongle.Data;

namespace MariamJongle.Core
{
    /// <summary>
    /// Manages In-App Purchases via Unity IAP.
    /// Uses #if UNITY_PURCHASING for conditional compilation; stubs when SDK is absent.
    /// </summary>
    public class IAPManager : PersistentSingleton<IAPManager>
    {
        // Product IDs
        public const string PRODUCT_NO_ADS = "com.ultimegriots.mariamjongle.noads";
        public const string PRODUCT_CAURIS_SMALL = "com.ultimegriots.mariamjongle.cauris500";
        public const string PRODUCT_CAURIS_MEDIUM = "com.ultimegriots.mariamjongle.cauris1500";
        public const string PRODUCT_CAURIS_LARGE = "com.ultimegriots.mariamjongle.cauris5000";
        public const string PRODUCT_LIVES_REFILL = "com.ultimegriots.mariamjongle.livesrefill";

        private Action<bool> currentPurchaseCallback;
        private bool isInitialized;
        private Dictionary<string, bool> ownedProducts = new Dictionary<string, bool>();

        private static readonly Dictionary<string, int> caurisAmounts = new Dictionary<string, int>
        {
            { PRODUCT_CAURIS_SMALL, 500 },
            { PRODUCT_CAURIS_MEDIUM, 1500 },
            { PRODUCT_CAURIS_LARGE, 5000 }
        };

        protected override void Awake()
        {
            base.Awake();
            if (Instance == this)
            {
                Initialize();
            }
        }

        public void Initialize()
        {
            if (isInitialized) return;

#if UNITY_PURCHASING
            var builder = UnityEngine.Purchasing.ConfigurationBuilder.Instance(
                UnityEngine.Purchasing.StandardPurchasingModule.Instance());

            builder.AddProduct(PRODUCT_NO_ADS, UnityEngine.Purchasing.ProductType.NonConsumable);
            builder.AddProduct(PRODUCT_CAURIS_SMALL, UnityEngine.Purchasing.ProductType.Consumable);
            builder.AddProduct(PRODUCT_CAURIS_MEDIUM, UnityEngine.Purchasing.ProductType.Consumable);
            builder.AddProduct(PRODUCT_CAURIS_LARGE, UnityEngine.Purchasing.ProductType.Consumable);
            builder.AddProduct(PRODUCT_LIVES_REFILL, UnityEngine.Purchasing.ProductType.Consumable);

            // Would implement IStoreListener and call UnityPurchasing.Initialize(this, builder);
            isInitialized = true;
            Debug.Log("[IAPManager] Unity IAP initialized.");
#else
            isInitialized = true;
            Debug.Log("[IAPManager] Unity IAP SDK not available - running in stub mode.");

            // In stub mode, mark NoAds as owned if previously purchased
            if (PlayerProgress.HasNoAds())
            {
                ownedProducts[PRODUCT_NO_ADS] = true;
            }
#endif
        }

        public void PurchaseProduct(string productId, Action<bool> onComplete)
        {
            currentPurchaseCallback = onComplete;

#if UNITY_PURCHASING
            // Would call storeController.InitiatePurchase(productId);
            Debug.Log($"[IAPManager] Initiating purchase: {productId}");
#else
            Debug.Log($"[IAPManager] Stub: simulating purchase of '{productId}'.");
            ProcessPurchase(productId);
#endif
        }

        public void ProcessPurchase(string productId)
        {
            bool success = true;

            if (productId == PRODUCT_NO_ADS)
            {
                PlayerProgress.PurchaseNoAds();
                ownedProducts[PRODUCT_NO_ADS] = true;
                Debug.Log("[IAPManager] Purchased: No Ads.");
            }
            else if (caurisAmounts.TryGetValue(productId, out int amount))
            {
                PlayerProgress.AddCauris(amount);
                GameEvents.FireCaurisEarned(amount);
                Debug.Log($"[IAPManager] Purchased: {amount} cauris.");
            }
            else if (productId == PRODUCT_LIVES_REFILL)
            {
                PlayerProgress.RefillLives();
                Debug.Log("[IAPManager] Purchased: Lives refill.");
            }
            else
            {
                Debug.LogWarning($"[IAPManager] Unknown product: {productId}");
                success = false;
            }

            if (success)
            {
                GameEvents.FireItemPurchased(productId);
            }

            currentPurchaseCallback?.Invoke(success);
            currentPurchaseCallback = null;
        }

        public void RestorePurchases(Action<bool> onComplete)
        {
#if UNITY_PURCHASING && (UNITY_IOS || UNITY_TVOS || UNITY_MACOS)
            // Would call extensionProvider.GetExtension<IAppleExtensions>().RestoreTransactions(...)
            Debug.Log("[IAPManager] Restoring purchases...");
            onComplete?.Invoke(true);
#else
            Debug.Log("[IAPManager] Stub: RestorePurchases. Checking local state.");

            // Restore NoAds from local data
            if (PlayerProgress.HasNoAds())
            {
                ownedProducts[PRODUCT_NO_ADS] = true;
            }

            onComplete?.Invoke(true);
#endif
        }

        public bool IsProductOwned(string productId)
        {
            if (productId == PRODUCT_NO_ADS)
            {
                return PlayerProgress.HasNoAds();
            }

            return ownedProducts.TryGetValue(productId, out bool owned) && owned;
        }

        public string GetLocalizedPrice(string productId)
        {
#if UNITY_PURCHASING
            // Would return storeController.products.WithID(productId).metadata.localizedPriceString;
            return "--";
#else
            // Stub prices for development
            switch (productId)
            {
                case PRODUCT_NO_ADS: return "3,49 \u20ac";
                case PRODUCT_CAURIS_SMALL: return "1,09 \u20ac";
                case PRODUCT_CAURIS_MEDIUM: return "2,29 \u20ac";
                case PRODUCT_CAURIS_LARGE: return "5,49 \u20ac";
                case PRODUCT_LIVES_REFILL: return "0,99 \u20ac";
                default: return "--";
            }
#endif
        }
    }
}
