using UnityEngine;
using System;
using System.Collections;
using MariamJongle.Data;

namespace MariamJongle.Core
{
    /// <summary>
    /// Manages ad display (interstitial + rewarded) via Unity Ads.
    /// Uses #if UNITY_ADS for conditional compilation; stubs when SDK is absent.
    /// </summary>
    public class AdManager : PersistentSingleton<AdManager>
    {
        [Header("Unity Ads Config")]
        [SerializeField] private string androidGameId = "5123456";
        [SerializeField] private string iosGameId = "5123457";
        [SerializeField] private string rewardedPlacementId = "Rewarded_Android";
        [SerializeField] private string interstitialPlacementId = "Interstitial_Android";
        [SerializeField] private bool testMode = true;

        private int gamesSinceLastInterstitial;
        private Action<bool> currentRewardCallback;
        private Action currentInterstitialCallback;
        private bool isInitialized;

        [Header("Settings")]
        [SerializeField] private int interstitialEveryNGames = 3;

        protected override void Awake()
        {
            base.Awake();
            if (Instance == this)
            {
                Initialize();
            }
        }

        private void OnEnable()
        {
            GameEvents.OnGameOver += HandleGameOver;
        }

        private void OnDisable()
        {
            GameEvents.OnGameOver -= HandleGameOver;
        }

        private void HandleGameOver()
        {
            IncrementGameCount();
        }

        public void Initialize()
        {
            if (isInitialized) return;

#if UNITY_ADS
            string gameId = "";
#if UNITY_ANDROID
            gameId = androidGameId;
            rewardedPlacementId = "Rewarded_Android";
            interstitialPlacementId = "Interstitial_Android";
#elif UNITY_IOS
            gameId = iosGameId;
            rewardedPlacementId = "Rewarded_iOS";
            interstitialPlacementId = "Interstitial_iOS";
#endif
            UnityEngine.Advertisements.Advertisement.Initialize(gameId, testMode);
            isInitialized = true;
            Debug.Log($"[AdManager] Unity Ads initialized with game ID: {gameId}");
#else
            isInitialized = true;
            Debug.Log("[AdManager] Unity Ads SDK not available - running in stub mode.");
#endif
        }

        public void ShowInterstitial(Action onComplete = null)
        {
            currentInterstitialCallback = onComplete;

            if (PlayerProgress.HasNoAds())
            {
                Debug.Log("[AdManager] NoAds purchased - skipping interstitial.");
                currentInterstitialCallback?.Invoke();
                currentInterstitialCallback = null;
                return;
            }

            if (!ShouldShowInterstitial())
            {
                currentInterstitialCallback?.Invoke();
                currentInterstitialCallback = null;
                return;
            }

#if UNITY_ADS
            if (UnityEngine.Advertisements.Advertisement.IsReady(interstitialPlacementId))
            {
                UnityEngine.Advertisements.Advertisement.Show(interstitialPlacementId);
                gamesSinceLastInterstitial = 0;
            }
            else
            {
                Debug.Log("[AdManager] Interstitial not ready.");
                currentInterstitialCallback?.Invoke();
                currentInterstitialCallback = null;
            }
#else
            Debug.Log("[AdManager] Stub: ShowInterstitial called.");
            gamesSinceLastInterstitial = 0;
            currentInterstitialCallback?.Invoke();
            currentInterstitialCallback = null;
#endif
        }

        public void ShowRewarded(string rewardType, Action<bool> onComplete)
        {
            currentRewardCallback = onComplete;

#if UNITY_ADS
            if (UnityEngine.Advertisements.Advertisement.IsReady(rewardedPlacementId))
            {
                UnityEngine.Advertisements.Advertisement.Show(rewardedPlacementId);
            }
            else
            {
                Debug.Log("[AdManager] Rewarded ad not ready.");
                currentRewardCallback?.Invoke(false);
                currentRewardCallback = null;
            }
#else
            Debug.Log($"[AdManager] Stub: ShowRewarded called for '{rewardType}'. Simulating success.");
            StartCoroutine(SimulateRewardedAd(rewardType));
#endif
        }

        private IEnumerator SimulateRewardedAd(string rewardType)
        {
            yield return new WaitForSecondsRealtime(1f);
            OnRewardedAdCompleted(true, rewardType);
        }

        public void OnRewardedAdCompleted(bool success, string rewardType)
        {
            if (success)
            {
                switch (rewardType)
                {
                    case "extra_life":
                        PlayerProgress.AddLive();
                        GameEvents.FireAdRewardEarned(rewardType, 1);
                        Debug.Log("[AdManager] Reward granted: extra life.");
                        break;

                    case "cauris":
                        int rewardAmount = 50; // Default; GameData instance would provide adRewardCauris
                        PlayerProgress.AddCauris(rewardAmount);
                        GameEvents.FireCaurisEarned(rewardAmount);
                        GameEvents.FireAdRewardEarned(rewardType, rewardAmount);
                        Debug.Log($"[AdManager] Reward granted: {rewardAmount} cauris.");
                        break;

                    case "continue":
                        GameEvents.FireAdRewardEarned(rewardType, 1);
                        Debug.Log("[AdManager] Reward granted: continue game.");
                        break;
                }
            }

            currentRewardCallback?.Invoke(success);
            currentRewardCallback = null;
        }

        public bool ShouldShowInterstitial()
        {
            if (PlayerProgress.HasNoAds()) return false;
            return gamesSinceLastInterstitial >= interstitialEveryNGames;
        }

        public void IncrementGameCount()
        {
            gamesSinceLastInterstitial++;
        }
    }
}
