using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using MariamJongle.Core;
using MariamJongle.Data;

namespace MariamJongle.Gameplay
{
    /// <summary>
    /// Manages djembe bonus spawning, rhythm-matched activation, and effect application.
    /// Between bonuses, normal groove tapping continues. When a bonus is active,
    /// the player must tap on-beat N times to activate it. Better timing = stronger effect.
    /// </summary>
    public class DjembeBonusManager : Singleton<DjembeBonusManager>
    {
        [Header("Spawn Configuration")]
        [SerializeField] private float baseSpawnInterval = 15f;
        [SerializeField] private float spawnIntervalVariance = 5f;
        [SerializeField] private float minSpawnInterval = 8f;

        [Header("Flow State")]
        [SerializeField] private bool autoActivateInFlowState = true;

        // Runtime state
        private DjembeBonusType currentBonus;
        private bool isBonusActive;
        private int activationTapsRemaining;
        private int perfectTaps;
        private int goodTaps;
        private Coroutine spawnCoroutine;
        private Coroutine bonusTimeoutCoroutine;
        private DjembeBonusType[] availableBonuses;
        private bool hasActiveShield;
        private Coroutine activeEffectCoroutine;

        // Public accessors
        public DjembeBonusType CurrentBonus => currentBonus;
        public bool IsBonusActive => isBonusActive;
        public int ActivationTapsRemaining => activationTapsRemaining;
        public bool HasActiveShield => hasActiveShield;

        private void OnEnable()
        {
            GameEvents.OnGameStart += StartBonusSpawning;
            GameEvents.OnGameOver += StopBonusSpawning;
            GameEvents.OnFlowStateActivated += HandleFlowState;
        }

        private void OnDisable()
        {
            GameEvents.OnGameStart -= StartBonusSpawning;
            GameEvents.OnGameOver -= StopBonusSpawning;
            GameEvents.OnFlowStateActivated -= HandleFlowState;
        }

        public void ResetState()
        {
            StopBonusSpawning();
            ClearCurrentBonus();
            hasActiveShield = false;
            if (activeEffectCoroutine != null)
            {
                StopCoroutine(activeEffectCoroutine);
                activeEffectCoroutine = null;
            }
        }

        public void SetAvailableBonuses(DjembeBonusType[] bonuses)
        {
            availableBonuses = bonuses;
        }

        public void SetSpawnInterval(float interval)
        {
            if (interval > 0f)
                baseSpawnInterval = interval;
        }

        // --- Spawn Logic ---

        private void StartBonusSpawning()
        {
            if (availableBonuses == null || availableBonuses.Length == 0) return;

            StopBonusSpawning();
            spawnCoroutine = StartCoroutine(SpawnLoop());
        }

        private void StopBonusSpawning()
        {
            if (spawnCoroutine != null)
            {
                StopCoroutine(spawnCoroutine);
                spawnCoroutine = null;
            }
            if (bonusTimeoutCoroutine != null)
            {
                StopCoroutine(bonusTimeoutCoroutine);
                bonusTimeoutCoroutine = null;
            }
            ClearCurrentBonus();
        }

        private IEnumerator SpawnLoop()
        {
            // Initial delay before first bonus
            yield return new WaitForSeconds(baseSpawnInterval * 0.5f);

            while (true)
            {
                // Beat-aligned spawn
                yield return WaitForNextBeat();

                var bonus = SelectRandomBonus();
                if (bonus != null)
                {
                    SpawnBonus(bonus);
                }

                // Wait for bonus to resolve
                while (isBonusActive)
                    yield return null;

                // Calculate next spawn interval
                float interval = baseSpawnInterval + Random.Range(-spawnIntervalVariance, spawnIntervalVariance);
                interval = Mathf.Max(interval, minSpawnInterval);

                // Groove tier reduces interval (higher tier = more frequent bonuses)
                if (GrooveSystem.Instance != null)
                {
                    float tierReduction = 1f - (GrooveSystem.Instance.GrooveTier * 0.1f);
                    interval *= Mathf.Max(tierReduction, 0.6f);
                }

                yield return new WaitForSeconds(interval);
            }
        }

        private DjembeBonusType SelectRandomBonus()
        {
            if (availableBonuses == null || availableBonuses.Length == 0) return null;

            int currentTier = GrooveSystem.Instance != null ? GrooveSystem.Instance.GrooveTier : 0;

            // Filter by tier requirement
            var eligible = new List<DjembeBonusType>();
            foreach (var b in availableBonuses)
            {
                if (b != null && b.minGrooveTier <= currentTier)
                    eligible.Add(b);
            }
            if (eligible.Count == 0) return null;

            // Weighted random
            int totalWeight = 0;
            foreach (var b in eligible)
                totalWeight += b.spawnWeight;

            int roll = Random.Range(0, totalWeight);
            int cumulative = 0;
            foreach (var b in eligible)
            {
                cumulative += b.spawnWeight;
                if (roll < cumulative)
                    return b;
            }

            return eligible[0];
        }

        private void SpawnBonus(DjembeBonusType bonus)
        {
            currentBonus = bonus;
            isBonusActive = true;
            activationTapsRemaining = bonus.activationBeats;
            perfectTaps = 0;
            goodTaps = 0;

            GameEvents.FireDjembeBonusSpawned(bonus.bonusId, bonus.displayName, bonus.icon, activationTapsRemaining);

            // Start timeout coroutine
            if (bonusTimeoutCoroutine != null) StopCoroutine(bonusTimeoutCoroutine);
            bonusTimeoutCoroutine = StartCoroutine(BonusTimeoutCoroutine(bonus.activationBeats));
        }

        // --- Activation Logic ---

        /// <summary>
        /// Called by GrooveSystem when djembe is tapped while a bonus is active.
        /// Returns true if the bonus consumed the tap.
        /// </summary>
        public bool TryActivateBonusBeat(string accuracy)
        {
            if (!isBonusActive || currentBonus == null) return false;

            if (accuracy == "perfect")
            {
                perfectTaps++;
            }
            else if (accuracy == "good")
            {
                goodTaps++;
            }
            else
            {
                // Miss = bonus failed
                MissBonus();
                return true;
            }

            activationTapsRemaining--;
            GameEvents.FireDjembeBonusTapped(activationTapsRemaining, accuracy);

            if (activationTapsRemaining <= 0)
            {
                ActivateBonus();
            }

            return true;
        }

        private void ActivateBonus()
        {
            if (bonusTimeoutCoroutine != null)
            {
                StopCoroutine(bonusTimeoutCoroutine);
                bonusTimeoutCoroutine = null;
            }

            float quality = CalculateQualityMultiplier();

            GameEvents.FireDjembeBonusActivated(currentBonus.bonusId, quality);

            ApplyBonusEffect(currentBonus, quality);

            ClearCurrentBonus();
        }

        private float CalculateQualityMultiplier()
        {
            int totalTaps = perfectTaps + goodTaps;
            if (totalTaps == 0) return currentBonus.goodTimingMultiplier;

            float perfectRatio = (float)perfectTaps / totalTaps;
            float goodRatio = (float)goodTaps / totalTaps;
            return (perfectRatio * 1f) + (goodRatio * currentBonus.goodTimingMultiplier);
        }

        private void MissBonus()
        {
            if (bonusTimeoutCoroutine != null)
            {
                StopCoroutine(bonusTimeoutCoroutine);
                bonusTimeoutCoroutine = null;
            }

            string bonusId = currentBonus != null ? currentBonus.bonusId : "";
            float penalty = currentBonus != null ? currentBonus.missedPenalty : 5f;

            GameEvents.FireDjembeBonusMissed(bonusId);

            if (GrooveSystem.Instance != null)
            {
                GrooveSystem.Instance.AddDirectGroove(-penalty);
            }

            ClearCurrentBonus();
        }

        private IEnumerator BonusTimeoutCoroutine(int beats)
        {
            for (int i = 0; i < beats + 1; i++)
            {
                yield return WaitForNextBeat();
            }

            // Timeout: bonus missed
            if (isBonusActive)
            {
                MissBonus();
            }
        }

        // --- Effect Application ---

        private void ApplyBonusEffect(DjembeBonusType bonus, float quality)
        {
            float effectDuration = bonus.duration * quality;

            switch (bonus.effectType)
            {
                case BonusEffectType.FreezeDrain:
                    activeEffectCoroutine = StartCoroutine(FreezeDrainCoroutine(effectDuration));
                    break;

                case BonusEffectType.SlowTempo:
                    float slowAmount = Mathf.Lerp(0.7f, 0.5f, quality);
                    if (GameManager.Instance != null)
                        GameManager.Instance.ApplyTemporarySlowdown(slowAmount);
                    GameEvents.FireDjembeBonusEffectStarted(bonus.bonusId, effectDuration);
                    activeEffectCoroutine = StartCoroutine(EffectTimerCoroutine(bonus.bonusId, effectDuration));
                    break;

                case BonusEffectType.DoubleScore:
                    float scoreMult = Mathf.Lerp(1.5f, 2f, quality);
                    if (ScoreSystem.Instance != null)
                        ScoreSystem.Instance.SetTemporaryScoreMultiplier(scoreMult, effectDuration);
                    GameEvents.FireDjembeBonusEffectStarted(bonus.bonusId, effectDuration);
                    activeEffectCoroutine = StartCoroutine(EffectTimerCoroutine(bonus.bonusId, effectDuration));
                    break;

                case BonusEffectType.RefillLowest:
                    RefillLowestBar();
                    GameEvents.FireDjembeBonusEffectStarted(bonus.bonusId, 0f);
                    GameEvents.FireDjembeBonusEffectEnded(bonus.bonusId);
                    break;

                case BonusEffectType.StarBoost:
                    float starMult = Mathf.Lerp(1.5f, 2f, quality);
                    if (StarController.Instance != null)
                        StarController.Instance.SetTemporarySpawnMultiplier(starMult, effectDuration);
                    GameEvents.FireDjembeBonusEffectStarted(bonus.bonusId, effectDuration);
                    activeEffectCoroutine = StartCoroutine(EffectTimerCoroutine(bonus.bonusId, effectDuration));
                    break;

                case BonusEffectType.Shield:
                    hasActiveShield = true;
                    GameEvents.FireDjembeBonusEffectStarted(bonus.bonusId, 0f);
                    break;
            }
        }

        private IEnumerator FreezeDrainCoroutine(float duration)
        {
            GameEvents.FireDjembeBonusEffectStarted("coupe", duration);

            var bars = GameManager.Instance != null ? GameManager.Instance.Bars : null;
            if (bars != null)
            {
                foreach (var bar in bars)
                    bar.SetDrainPaused(true);
            }

            yield return new WaitForSeconds(duration);

            if (bars != null)
            {
                foreach (var bar in bars)
                    bar.SetDrainPaused(false);
            }

            GameEvents.FireDjembeBonusEffectEnded("coupe");
            activeEffectCoroutine = null;
        }

        private void RefillLowestBar()
        {
            var bars = GameManager.Instance != null ? GameManager.Instance.Bars : null;
            if (bars == null) return;

            BarController lowest = null;
            float lowestValue = float.MaxValue;

            foreach (var bar in bars)
            {
                if (bar.MemberName == "bonus" || !bar.IsActive) continue;
                if (bar.CurrentValue < lowestValue)
                {
                    lowestValue = bar.CurrentValue;
                    lowest = bar;
                }
            }

            if (lowest != null)
            {
                lowest.Refill();
            }
        }

        private IEnumerator EffectTimerCoroutine(string bonusId, float duration)
        {
            yield return new WaitForSeconds(duration);
            GameEvents.FireDjembeBonusEffectEnded(bonusId);
            activeEffectCoroutine = null;
        }

        // --- Flow State ---

        private void HandleFlowState()
        {
            if (!autoActivateInFlowState || !isBonusActive || currentBonus == null) return;

            if (bonusTimeoutCoroutine != null)
            {
                StopCoroutine(bonusTimeoutCoroutine);
                bonusTimeoutCoroutine = null;
            }

            // Auto-activate at perfect quality
            perfectTaps = currentBonus.activationBeats;
            goodTaps = 0;
            activationTapsRemaining = 0;
            ActivateBonus();
        }

        // --- Shield ---

        /// <summary>
        /// Called by GameManager before game over. Returns true if shield consumed.
        /// </summary>
        public bool TryConsumeShield()
        {
            if (hasActiveShield)
            {
                hasActiveShield = false;
                GameEvents.FireDjembeBonusEffectEnded("bouclier");
                return true;
            }
            return false;
        }

        // --- Helpers ---

        private void ClearCurrentBonus()
        {
            currentBonus = null;
            isBonusActive = false;
            activationTapsRemaining = 0;
            perfectTaps = 0;
            goodTaps = 0;
        }

        private IEnumerator WaitForNextBeat()
        {
            bool beatReceived = false;
            void OnBeat() { beatReceived = true; }
            GameEvents.OnBeat += OnBeat;

            while (!beatReceived)
                yield return null;

            GameEvents.OnBeat -= OnBeat;
        }
    }
}
