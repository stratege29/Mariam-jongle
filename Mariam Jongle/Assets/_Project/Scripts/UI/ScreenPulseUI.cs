using UnityEngine;
using UnityEngine.UI;
using MariamJongle.Core;

namespace MariamJongle.UI
{
    /// <summary>
    /// Full-screen overlay that pulses at each beat. Intensity scales with groove tier.
    /// At Flow State the screen bathes in golden light.
    /// Attach to a UI canvas that stretches full screen with Raycast Target OFF.
    /// </summary>
    public class ScreenPulseUI : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Image vignette;
        [SerializeField] private Image flowGlow;
        [SerializeField] private Image beatFlash;

        [Header("Pulse Settings")]
        [SerializeField] private float baseVignetteAlpha = 0.03f;
        [SerializeField] private float maxVignetteAlpha = 0.15f;
        [SerializeField] private float pulseFadeDuration = 0.2f;

        [Header("Flow State")]
        [SerializeField] private Color flowColor = new Color(1f, 0.84f, 0f, 0.12f);
        [SerializeField] private float flowFadeInDuration = 0.5f;

        private int currentTier;
        private float vignetteFadeTimer;
        private float vignettePeakAlpha;
        private float beatFlashFadeTimer;
        private float beatFlashPeakAlpha;
        private float flowGlowTargetAlpha;
        private float flowGlowCurrentAlpha;

        private void OnEnable()
        {
            GameEvents.OnBeat += HandleBeat;
            GameEvents.OnGrooveTierChanged += HandleTierChange;
            GameEvents.OnFlowStateActivated += ActivateFlowGlow;
            GameEvents.OnFlowStateEnded += DeactivateFlowGlow;
        }

        private void OnDisable()
        {
            GameEvents.OnBeat -= HandleBeat;
            GameEvents.OnGrooveTierChanged -= HandleTierChange;
            GameEvents.OnFlowStateActivated -= ActivateFlowGlow;
            GameEvents.OnFlowStateEnded -= DeactivateFlowGlow;
        }

        private void Start()
        {
            // Ensure all overlays start invisible
            SetImageAlpha(vignette, 0f);
            SetImageAlpha(flowGlow, 0f);
            SetImageAlpha(beatFlash, 0f);

            if (flowGlow != null)
            {
                flowGlow.color = flowColor;
            }
        }

        private void Update()
        {
            // Fade vignette
            if (vignetteFadeTimer > 0f)
            {
                vignetteFadeTimer -= Time.deltaTime;
                float t = Mathf.Clamp01(vignetteFadeTimer / pulseFadeDuration);
                SetImageAlpha(vignette, vignettePeakAlpha * t);
            }

            // Fade beat flash
            if (beatFlashFadeTimer > 0f)
            {
                beatFlashFadeTimer -= Time.deltaTime;
                float t = Mathf.Clamp01(beatFlashFadeTimer / 0.1f);
                SetImageAlpha(beatFlash, beatFlashPeakAlpha * t);
            }

            // Smooth flow glow transition
            if (flowGlow != null)
            {
                float speed = 1f / Mathf.Max(flowFadeInDuration, 0.01f);
                flowGlowCurrentAlpha = Mathf.MoveTowards(flowGlowCurrentAlpha, flowGlowTargetAlpha, speed * Time.deltaTime);
                SetImageAlpha(flowGlow, flowGlowCurrentAlpha);
            }
        }

        private void HandleBeat()
        {
            if (currentTier == 0) return;

            // Vignette pulse — intensity scales with tier
            float alpha = Mathf.Lerp(baseVignetteAlpha, maxVignetteAlpha, currentTier / 4f);
            float fadeDuration = currentTier >= 3 ? pulseFadeDuration * 0.75f : pulseFadeDuration;

            vignettePeakAlpha = alpha;
            vignetteFadeTimer = fadeDuration;
            SetImageAlpha(vignette, alpha);

            // Tint vignette by tier
            if (vignette != null)
            {
                Color vignetteColor = currentTier switch
                {
                    1 => new Color(0f, 0f, 0f, alpha),                // black edges
                    2 => new Color(1f, 0.84f, 0f, alpha),             // golden tint
                    3 => new Color(0.6f, 0.3f, 1f, alpha),            // purple-gold
                    4 => new Color(1f, 0.84f, 0f, alpha),             // golden
                    _ => new Color(0f, 0f, 0f, alpha)
                };
                vignette.color = vignetteColor;
            }

            // Beat flash at tier 3+
            if (currentTier >= 3)
            {
                float flashAlpha = 0.04f * (currentTier - 2); // tier 3 = 0.04, tier 4 = 0.08
                beatFlashPeakAlpha = flashAlpha;
                beatFlashFadeTimer = 0.1f;
                SetImageAlpha(beatFlash, flashAlpha);
            }

            // Flow glow pulse at tier 4
            if (currentTier >= 4 && flowGlow != null)
            {
                // Pulse from base 0.12 up to 0.20 and back
                SetImageAlpha(flowGlow, 0.20f);
                flowGlowCurrentAlpha = 0.20f;
            }
        }

        private void HandleTierChange(int tier)
        {
            currentTier = tier;

            // Reset visuals if dropped to silence
            if (tier == 0)
            {
                SetImageAlpha(vignette, 0f);
                SetImageAlpha(beatFlash, 0f);
                vignetteFadeTimer = 0f;
                beatFlashFadeTimer = 0f;
            }
        }

        private void ActivateFlowGlow()
        {
            flowGlowTargetAlpha = flowColor.a;
        }

        private void DeactivateFlowGlow()
        {
            flowGlowTargetAlpha = 0f;
        }

        private static void SetImageAlpha(Image img, float alpha)
        {
            if (img == null) return;
            Color c = img.color;
            c.a = alpha;
            img.color = c;
        }
    }
}
