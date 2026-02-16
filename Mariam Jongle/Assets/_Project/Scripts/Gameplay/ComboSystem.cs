using UnityEngine;
using System.Collections;
using MariamJongle.Core;

namespace MariamJongle.Gameplay
{
    /// <summary>
    /// Manages the combo system: star collection chains, milestones, and special modes.
    /// Combo rewards: x5 cauris, x10 refill bars, x15 slowdown, x20 fever, x30 griot mode.
    /// </summary>
    public class ComboSystem : Singleton<ComboSystem>
    {
        [Header("Combo Thresholds")]
        [SerializeField] private int caurisThreshold = 5;
        [SerializeField] private int refillThreshold = 10;
        [SerializeField] private int slowdownThreshold = 15;
        [SerializeField] private int feverThreshold = 20;
        [SerializeField] private int griotThreshold = 30;

        [Header("Combo Timeout")]
        [SerializeField] private float comboTimeout = 5f;

        [Header("Special Mode Durations")]
        [SerializeField] private float slowdownDuration = 5f;
        [SerializeField] private float slowdownMultiplier = 0.5f;
        [SerializeField] private float feverDuration = 10f;
        [SerializeField] private float griotDuration = 10f;

        [Header("Cauris Reward")]
        [SerializeField] private int caurisRewardAmount = 20;

        // Runtime
        private int currentCombo;
        private int maxCombo;
        private float lastStarTime;
        private int lastMilestoneReached;

        private Coroutine slowdownCoroutine;
        private Coroutine feverCoroutine;
        private Coroutine griotCoroutine;

        // Public accessors
        public int CurrentCombo => currentCombo;
        public int MaxCombo => maxCombo;

        private void OnEnable()
        {
            GameEvents.OnStarCollected += HandleStarCollected;
            GameEvents.OnStarMissed += HandleStarMissed;
        }

        private void OnDisable()
        {
            GameEvents.OnStarCollected -= HandleStarCollected;
            GameEvents.OnStarMissed -= HandleStarMissed;
        }

        private void Update()
        {
            if (currentCombo > 0)
            {
                float effectiveTimeout = GetEffectiveTimeout();
                if (GrooveSystem.Instance != null)
                    effectiveTimeout *= GrooveSystem.Instance.GetComboTimeoutMultiplier();

                if (Time.time - lastStarTime > effectiveTimeout)
                {
                    LoseCombo();
                }
            }
        }

        private float GetEffectiveTimeout()
        {
            if (LevelManager.Instance?.CurrentLevel != null
                && LevelManager.Instance.CurrentLevel.comboTimeoutOverride > 0f)
            {
                return LevelManager.Instance.CurrentLevel.comboTimeoutOverride;
            }
            return comboTimeout;
        }

        public void ResetState()
        {
            currentCombo = 0;
            maxCombo = 0;
            lastStarTime = Time.time;
            lastMilestoneReached = 0;

            StopAllSpecialModes();

            GameEvents.FireComboChanged(currentCombo);
        }

        private void HandleStarCollected(string member)
        {
            AddCombo();
        }

        private void HandleStarMissed(string member)
        {
            LoseCombo();
        }

        public void AddCombo()
        {
            currentCombo++;
            lastStarTime = Time.time;

            if (currentCombo > maxCombo)
            {
                maxCombo = currentCombo;
            }

            GameEvents.FireComboChanged(currentCombo);
            CheckMilestones();
        }

        public void LoseCombo()
        {
            if (currentCombo <= 0) return;

            currentCombo = 0;
            GameEvents.FireComboChanged(currentCombo);
            GameEvents.FireComboLost();
        }

        private void CheckMilestones()
        {
            if (currentCombo <= lastMilestoneReached) return;

            if (currentCombo >= caurisThreshold && lastMilestoneReached < caurisThreshold)
            {
                GameEvents.FireComboMilestone(caurisThreshold);
                GameEvents.FireCaurisEarned(caurisRewardAmount);
            }

            if (currentCombo >= refillThreshold && lastMilestoneReached < refillThreshold)
            {
                GameEvents.FireComboMilestone(refillThreshold);
                if (GameManager.Instance != null)
                {
                    GameManager.Instance.RefillAllBars();
                    GameManager.Instance.Mariam?.PlayCelebrateAnimation();
                }
            }

            if (currentCombo >= slowdownThreshold && lastMilestoneReached < slowdownThreshold)
            {
                GameEvents.FireComboMilestone(slowdownThreshold);
                StartSlowdown();
            }

            if (currentCombo >= feverThreshold && lastMilestoneReached < feverThreshold)
            {
                GameEvents.FireComboMilestone(feverThreshold);
                StartFeverMode();
            }

            if (currentCombo >= griotThreshold && lastMilestoneReached < griotThreshold)
            {
                GameEvents.FireComboMilestone(griotThreshold);
                StartGriotMode();
            }

            lastMilestoneReached = currentCombo;
        }

        // --- Slowdown Mode ---
        private void StartSlowdown()
        {
            if (slowdownCoroutine != null)
                StopCoroutine(slowdownCoroutine);

            slowdownCoroutine = StartCoroutine(SlowdownCoroutine());
        }

        private IEnumerator SlowdownCoroutine()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.ApplyTemporarySlowdown(slowdownMultiplier);
            }

            yield return new WaitForSeconds(slowdownDuration);

            // Restore speed (recalculated in GameManager.Update based on gameTime)
            slowdownCoroutine = null;
        }

        // --- Fever Mode (x2 Points) ---
        private void StartFeverMode()
        {
            if (feverCoroutine != null)
                StopCoroutine(feverCoroutine);

            feverCoroutine = StartCoroutine(FeverModeCoroutine());
        }

        private IEnumerator FeverModeCoroutine()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.SetFeverMode(true);
            }

            yield return new WaitForSeconds(feverDuration);

            if (GameManager.Instance != null)
            {
                GameManager.Instance.SetFeverMode(false);
            }

            feverCoroutine = null;
        }

        // --- Griot Mode (Invincibility) ---
        private void StartGriotMode()
        {
            if (griotCoroutine != null)
                StopCoroutine(griotCoroutine);

            griotCoroutine = StartCoroutine(GriotModeCoroutine());
        }

        private IEnumerator GriotModeCoroutine()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.SetGriotMode(true);
            }

            yield return new WaitForSeconds(griotDuration);

            if (GameManager.Instance != null)
            {
                GameManager.Instance.SetGriotMode(false);
            }

            griotCoroutine = null;
        }

        private void StopAllSpecialModes()
        {
            if (slowdownCoroutine != null)
            {
                StopCoroutine(slowdownCoroutine);
                slowdownCoroutine = null;
            }

            if (feverCoroutine != null)
            {
                StopCoroutine(feverCoroutine);
                feverCoroutine = null;
                if (GameManager.Instance != null)
                    GameManager.Instance.SetFeverMode(false);
            }

            if (griotCoroutine != null)
            {
                StopCoroutine(griotCoroutine);
                griotCoroutine = null;
                if (GameManager.Instance != null)
                    GameManager.Instance.SetGriotMode(false);
            }
        }
    }
}
