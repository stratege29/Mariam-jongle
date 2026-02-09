using UnityEngine;
using UnityEngine.UI;
using MariamJongle.Core;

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

        // Runtime
        private float currentValue = 100f;
        private bool hasStar;
        private bool isActive = true;
        private bool isDepleted;
        private float blinkTimer;
        private float graceTimer;

        // Public accessors
        public string MemberName => memberName;
        public float CurrentValue => currentValue;
        public bool HasStar => hasStar;
        public bool IsActive => isActive;

        private void OnEnable()
        {
            GameEvents.OnButtonPressed += HandleButtonPressed;
        }

        private void OnDisable()
        {
            GameEvents.OnButtonPressed -= HandleButtonPressed;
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

            // Member bars drain at their own rate from DifficultyManager
            if (memberName != "bonus")
            {
                if (DifficultyManager.Instance == null) return;

                float drain = DifficultyManager.Instance.GetMemberDrainRate(memberName) * Time.deltaTime;
                SetValue(currentValue - drain);

                if (currentValue <= 0f && !isDepleted)
                {
                    isDepleted = true;
                    GameEvents.FireBarDepleted(memberName);
                    GameManager.Instance.TriggerGameOver();
                }
            }
            // Bonus bar: drain only when star is active
            else if (hasStar)
            {
                float drainAmount = drainRate * GameManager.Instance.CurrentSpeedMultiplier * Time.deltaTime;
                SetValue(currentValue - drainAmount);
            }

            // Danger effects (applies to all bars)
            UpdateDangerEffects();
        }

        public void ResetState()
        {
            isActive = true;
            isDepleted = false;
            blinkTimer = 0f;
            graceTimer = 1f; // 1 second grace period before drain starts
            ResetSegmentAlpha();
            SetValue(memberName == "bonus" ? 0f : 100f);
            RemoveStar();
        }

        private void HandleButtonPressed(string member)
        {
            if (member != memberName) return;
            if (!isActive) return;

            // Refill member bar on hit
            if (memberName != "bonus")
            {
                Refill();
            }

            // Star collection
            if (hasStar)
            {
                CollectStar();
            }
        }

        public void Refill()
        {
            SetValue(100f);
        }

        public void SetValue(float value)
        {
            currentValue = Mathf.Clamp(value, 0f, 100f);

            // Show/hide segments: each segment = 10%
            if (segments != null)
            {
                int visibleCount = Mathf.CeilToInt(currentValue / 10f);
                for (int i = 0; i < segments.Length; i++)
                {
                    if (segments[i] != null)
                        segments[i].gameObject.SetActive(i < visibleCount);
                }
            }

            GameEvents.FireBarValueChanged(memberName, currentValue);
        }

        private void UpdateDangerEffects()
        {
            if (segments == null || segments.Length == 0) return;

            if (currentValue <= dangerThreshold && currentValue > 0f)
            {
                // Intensity: 0 at threshold, 1 at 0%
                float intensity = 1f - (currentValue / dangerThreshold);

                // Blink: faster as bar empties (speed 4 -> 12)
                blinkTimer += Time.deltaTime * Mathf.Lerp(4f, 12f, intensity);
                float alpha = Mathf.Lerp(0.3f, 1f, Mathf.Abs(Mathf.Sin(blinkTimer)));

                // Blink remaining visible segments
                int visibleCount = Mathf.CeilToInt(currentValue / 10f);
                for (int i = 0; i < visibleCount && i < segments.Length; i++)
                {
                    if (segments[i] != null)
                    {
                        Color c = segments[i].color;
                        c.a = alpha;
                        segments[i].color = c;
                    }
                }
            }
            else
            {
                blinkTimer = 0f;
                ResetSegmentAlpha();
            }
        }

        private void ResetSegmentAlpha()
        {
            if (segments == null) return;
            for (int i = 0; i < segments.Length; i++)
            {
                if (segments[i] != null)
                {
                    Color c = segments[i].color;
                    c.a = 1f;
                    segments[i].color = c;
                }
            }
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

        public void SetBarActive(bool active)
        {
            isActive = active;
        }
    }
}
