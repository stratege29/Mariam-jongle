using UnityEngine;
using UnityEngine.UI;
using MariamJongle.Core;
using MariamJongle.Data;
using MariamJongle.Utils;

namespace MariamJongle.Gameplay
{
    /// <summary>
    /// Controls a single member bar (pied, tete, epaule, or bonus).
    /// Member bars drain independently at their own rate (epaule fastest, pied slowest).
    /// Hitting the corresponding button refills the bar to 100%.
    /// If any member bar reaches 0% → game over.
    /// Bonus bar drains on its own timer when a star is active.
    /// Equalizer style: 10 horizontal segments that disappear as the bar empties.
    /// </summary>
    public class BarController : MonoBehaviour
    {
        [Header("Configuration")]
        [SerializeField] private string memberName; // "pied", "tete", "epaule", "bonus"
        [SerializeField] private float drainRate = 12f; // % per second at 1x speed (bonus bar only)

        [Header("UI References")]
        [SerializeField] private Image[] segments; // 10 equalizer bars (index 0 = bottom)
        [SerializeField] private Image frameImage;
        [SerializeField] private GameObject starIndicator;

        [Header("Thresholds")]
        [SerializeField] private float dangerThreshold = 20f;

        [Header("Block Root")]
        [SerializeField] private GameObject blockRoot;

        // Runtime
        private float currentValue = 100f;
        private bool hasStar;
        private bool isActive = true;
        private bool isDepleted;
        private bool isDrainPaused;
        private float blinkTimer;
        private float graceTimer;
        private float displayedValue = 100f;
        private float accumulatedDrain = 0f;
        private Color segmentBaseColor;
        private static readonly Color DangerColor = new Color(1f, 0.15f, 0.1f);
        private static readonly Color WarningColor = new Color(1f, 0.65f, 0f);
        private const float SmoothSpeed = 12f;
        private const float EmptySegmentAlpha = 0.08f;

        // Public accessors
        public string MemberName => memberName;
        public float CurrentValue => currentValue;
        public bool HasStar => hasStar;
        public bool IsActive => isActive;

        private void Start()
        {
            // Apply procedural star sprite to the indicator (replaces the default gold rectangle)
            if (starIndicator != null)
            {
                var img = starIndicator.GetComponent<Image>();
                if (img != null)
                {
                    img.sprite = StarSprite.Get();
                    img.preserveAspect = true;
                }
            }
        }

        private void OnEnable()
        {
            GameEvents.OnButtonPressed += HandleButtonPressed;
            GameEvents.OnBeat += ApplyBeatDrain;
        }

        private void OnDisable()
        {
            GameEvents.OnButtonPressed -= HandleButtonPressed;
            GameEvents.OnBeat -= ApplyBeatDrain;
        }

        private void Update()
        {
            if (!isActive) return;
            if (GameManager.Instance == null) return;
            if (GameManager.Instance.CurrentState != GameState.Playing) return;

            // Grace period: no drain for the first second after reset
            if (graceTimer > 0f)
            {
                graceTimer -= Time.deltaTime;
                return;
            }

            // Skip drain when paused (Coupé bonus)
            if (isDrainPaused)
            {
                displayedValue = Mathf.Lerp(displayedValue, currentValue, Time.deltaTime * SmoothSpeed);
                UpdateSegmentVisuals();
                return;
            }

            // Member bars: accumulate drain each frame, apply on beat
            if (memberName != "bonus")
            {
                if (DifficultyManager.Instance == null) return;

                float baseDrain = DifficultyManager.Instance.GetMemberDrainRate(memberName) * Time.deltaTime;

                // Groove reduces drain rate
                float grooveMultiplier = 1f;
                if (GrooveSystem.Instance != null)
                    grooveMultiplier = GrooveSystem.Instance.GetDrainMultiplier();

                accumulatedDrain += baseDrain * grooveMultiplier;
            }
            // Bonus bar: drain only when star is active
            else if (hasStar)
            {
                float drainAmount = drainRate * GameManager.Instance.CurrentSpeedMultiplier * Time.deltaTime;
                SetValue(currentValue - drainAmount);
            }

            // Smooth visual transition
            displayedValue = Mathf.Lerp(displayedValue, currentValue, Time.deltaTime * SmoothSpeed);
            if (Mathf.Abs(displayedValue - currentValue) < 0.1f)
                displayedValue = currentValue;
            UpdateSegmentVisuals();
        }

        public void ResetState()
        {
            isActive = true;
            isDepleted = false;
            isDrainPaused = false;
            blinkTimer = 0f;
            accumulatedDrain = 0f;
            graceTimer = 1f; // 1 second grace period before drain starts
            SetValue(memberName == "bonus" ? 0f : 100f);
            displayedValue = currentValue;
            CacheSegmentColor();
            UpdateSegmentVisuals();
            RemoveStar();
        }

        private void HandleButtonPressed(string member)
        {
            if (member != memberName) return;
            if (!isActive) return;

            // Fire hit event with pre-refill value (for scoring), then refill
            if (memberName != "bonus")
            {
                GameEvents.FireMemberBarHit(memberName, currentValue);
                Refill();
            }

            // Star collection
            if (hasStar)
            {
                CollectStar();
            }
        }

        /// <summary>
        /// Applies accumulated drain in one pulse on the beat.
        /// Bars "jump" visually on the beat instead of draining smoothly.
        /// </summary>
        private void ApplyBeatDrain()
        {
            if (!isActive || memberName == "bonus") return;

            // Passive regen at high groove tiers
            if (GrooveSystem.Instance != null && GrooveSystem.Instance.GrooveTier >= 3)
            {
                float regen = GrooveSystem.Instance.IsFlowState ? 2f : 1f;
                SetValue(currentValue + regen);
            }

            if (accumulatedDrain <= 0f) return;

            SetValue(currentValue - accumulatedDrain);
            accumulatedDrain = 0f;

            if (currentValue <= 0f && !isDepleted)
            {
                isDepleted = true;
                GameEvents.FireBarDepleted(memberName);

                if (IsForgivingMode())
                {
                    HandleForgivingDepletion();
                }
                else
                {
                    GameManager.Instance.TriggerGameOver();
                }
            }
        }

        public void Refill()
        {
            SetValue(100f);
        }

        public void SetValue(float value)
        {
            currentValue = Mathf.Clamp(value, 0f, 100f);
            GameEvents.FireBarValueChanged(memberName, currentValue);
        }

        /// <summary>
        /// Smooth visual update: segments fade in/out based on displayedValue.
        /// Empty slots stay visible but dimmed. Danger zone shifts color orange→red with pulse.
        /// </summary>
        private void UpdateSegmentVisuals()
        {
            if (segments == null || segments.Length == 0) return;

            int fullSegments = Mathf.FloorToInt(displayedValue / 10f);
            float partialFill = (displayedValue % 10f) / 10f;

            // Determine active color: normal or danger gradient
            Color activeColor = segmentBaseColor;
            if (displayedValue <= dangerThreshold && displayedValue > 0f)
            {
                float dangerT = 1f - (displayedValue / dangerThreshold);

                // base → warning (orange) → danger (red)
                if (dangerT < 0.5f)
                    activeColor = Color.Lerp(segmentBaseColor, WarningColor, dangerT * 2f);
                else
                    activeColor = Color.Lerp(WarningColor, DangerColor, (dangerT - 0.5f) * 2f);

                // Pulse: faster as bar empties
                blinkTimer += Time.deltaTime * Mathf.Lerp(4f, 12f, dangerT);
                float pulse = Mathf.Abs(Mathf.Sin(blinkTimer));
                activeColor = Color.Lerp(activeColor, Color.white, pulse * 0.2f);
            }
            else
            {
                blinkTimer = 0f;
            }

            for (int i = 0; i < segments.Length; i++)
            {
                if (segments[i] == null) continue;

                // Keep all segments visible — empty ones show as dim slots
                segments[i].gameObject.SetActive(true);

                if (i < fullSegments)
                {
                    // Full segment
                    activeColor.a = 1f;
                    segments[i].color = activeColor;
                }
                else if (i == fullSegments && displayedValue > 0f)
                {
                    // Partial segment: alpha interpolated by fill fraction
                    activeColor.a = Mathf.Lerp(EmptySegmentAlpha, 1f, partialFill);
                    segments[i].color = activeColor;
                }
                else
                {
                    // Empty slot — dim
                    Color dimColor = segmentBaseColor;
                    dimColor.a = EmptySegmentAlpha;
                    segments[i].color = dimColor;
                }
            }
        }

        private void CacheSegmentColor()
        {
            if (segments != null && segments.Length > 0 && segments[0] != null)
                segmentBaseColor = new Color(segments[0].color.r, segments[0].color.g, segments[0].color.b, 1f);
        }

        private bool IsForgivingMode()
        {
            return LevelManager.Instance != null
                && LevelManager.Instance.CurrentLevel != null
                && LevelManager.Instance.CurrentLevel.forgivingMode;
        }

        private void HandleForgivingDepletion()
        {
            var level = LevelManager.Instance.CurrentLevel;

            GameEvents.FireScorePenalty(level.forgivingScorePenalty);
            GameEvents.FireForgivingDepletion(memberName);

            StartCoroutine(ForgivingRefillCoroutine(
                level.forgivingRefillPercent,
                level.forgivingCooldown
            ));
        }

        private System.Collections.IEnumerator ForgivingRefillCoroutine(float refillPercent, float cooldown)
        {
            yield return new WaitForSeconds(cooldown);

            isDepleted = false;
            SetValue(refillPercent);
        }

        // --- Star System ---

        public void ShowStar()
        {
            hasStar = true;
            if (starIndicator != null)
            {
                starIndicator.SetActive(true);
            }

            // For bonus bar, fill it when star appears
            if (memberName == "bonus")
            {
                SetValue(100f);
            }

            GameEvents.FireStarSpawned(memberName);
        }

        public void RemoveStar()
        {
            hasStar = false;
            if (starIndicator != null)
            {
                starIndicator.SetActive(false);
            }

            if (memberName == "bonus")
            {
                SetValue(0f);
            }
        }

        private void CollectStar()
        {
            RemoveStar();
            GameEvents.FireStarCollected(memberName);
        }

        public void SetDrainPaused(bool paused)
        {
            isDrainPaused = paused;
        }

        public void SetBarActive(bool active)
        {
            isActive = active;
        }

        public void SetBlockVisible(bool visible)
        {
            if (blockRoot != null)
                blockRoot.SetActive(visible);
            else
                gameObject.SetActive(visible);
        }

        public void ApplyLevelTint(Color tintColor)
        {
            segmentBaseColor = tintColor;
            UpdateSegmentVisuals();
        }
    }
}
