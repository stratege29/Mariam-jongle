using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using MariamJongle.Core;

namespace MariamJongle.UI
{
    /// <summary>
    /// Full-screen overlay that pulses at each beat. Intensity scales with groove tier.
    /// At Flow State the screen bathes in golden light.
    /// Handles perfect hit flashes, combo milestone flashes, danger vignette, and Griot glow.
    /// All animations use DOTween (no manual timers).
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

        [Header("Danger Vignette")]
        [SerializeField] private Color dangerColor = new Color(0.8f, 0f, 0f, 0.15f);
        [SerializeField] private float dangerThreshold = 0.2f;

        [Header("Griot Glow")]
        [SerializeField] private Color griotColor = new Color(0.48f, 0.17f, 0.78f, 0.15f);
        [SerializeField] private float griotFadeInDuration = 0.8f;

        private int currentTier;
        private bool isFlowActive;
        private bool isGriotActive;

        private void OnEnable()
        {
            GameEvents.OnBeat += HandleBeat;
            GameEvents.OnGrooveTierChanged += HandleTierChange;
            GameEvents.OnFlowStateActivated += ActivateFlowGlow;
            GameEvents.OnFlowStateEnded += DeactivateFlowGlow;
            GameEvents.OnDjembeTap += HandleDjembeTap;
            GameEvents.OnComboMilestone += HandleComboMilestone;
            GameEvents.OnBarValueChanged += HandleBarValueChanged;
            GameEvents.OnScreenFlash += HandleScreenFlash;
            GameEvents.OnComboLost += HandleComboLost;
        }

        private void OnDisable()
        {
            GameEvents.OnBeat -= HandleBeat;
            GameEvents.OnGrooveTierChanged -= HandleTierChange;
            GameEvents.OnFlowStateActivated -= ActivateFlowGlow;
            GameEvents.OnFlowStateEnded -= DeactivateFlowGlow;
            GameEvents.OnDjembeTap -= HandleDjembeTap;
            GameEvents.OnComboMilestone -= HandleComboMilestone;
            GameEvents.OnBarValueChanged -= HandleBarValueChanged;
            GameEvents.OnScreenFlash -= HandleScreenFlash;
            GameEvents.OnComboLost -= HandleComboLost;

            KillAllTweens();
        }

        private void Start()
        {
            SetImageAlpha(vignette, 0f);
            SetImageAlpha(flowGlow, 0f);
            SetImageAlpha(beatFlash, 0f);

            if (flowGlow != null) flowGlow.color = flowColor;
        }

        private void KillAllTweens()
        {
            if (vignette != null) vignette.DOKill();
            if (flowGlow != null) flowGlow.DOKill();
            if (beatFlash != null) beatFlash.DOKill();
        }

        // --- Beat pulse (DOTween, no timers) ---

        private void HandleBeat()
        {
            if (currentTier == 0) return;

            // Vignette pulse — intensity scales with tier
            float alpha = Mathf.Lerp(baseVignetteAlpha, maxVignetteAlpha, currentTier / 4f);
            float fadeDur = currentTier >= 3 ? pulseFadeDuration * 0.75f : pulseFadeDuration;

            if (vignette != null)
            {
                Color vignetteColor = currentTier switch
                {
                    1 => new Color(0f, 0f, 0f, alpha),
                    2 => new Color(1f, 0.84f, 0f, alpha),
                    3 => new Color(0.6f, 0.3f, 1f, alpha),
                    4 => new Color(1f, 0.84f, 0f, alpha),
                    _ => new Color(0f, 0f, 0f, alpha)
                };
                vignette.DOKill();
                vignette.color = vignetteColor;
                vignette.DOFade(baseVignetteAlpha, fadeDur).SetEase(Ease.OutQuad);
            }

            // Beat flash at tier 3+
            if (currentTier >= 3 && beatFlash != null)
            {
                float flashAlpha = currentTier >= 4 ? 0.08f : 0.04f;
                beatFlash.DOKill();
                beatFlash.color = new Color(1f, 1f, 1f, flashAlpha);
                beatFlash.DOFade(0f, 0.1f).SetEase(Ease.OutQuad);
            }

            // Flow glow pulse at tier 4
            if (currentTier >= 4 && flowGlow != null)
            {
                flowGlow.DOKill();
                flowGlow.DOFade(0.2f, 0.05f)
                    .OnComplete(() => flowGlow.DOFade(0.12f, 0.15f));
            }
        }

        private void HandleTierChange(int tier)
        {
            currentTier = tier;

            if (tier == 0)
            {
                if (vignette != null)
                {
                    vignette.DOKill();
                    vignette.DOFade(0f, 0.2f);
                }
                if (beatFlash != null)
                {
                    beatFlash.DOKill();
                    beatFlash.DOFade(0f, 0.1f);
                }
            }
        }

        // --- Flow state ---

        private void ActivateFlowGlow()
        {
            isFlowActive = true;
            if (flowGlow == null) return;
            flowGlow.DOKill();
            flowGlow.color = flowColor;
            flowGlow.DOFade(flowColor.a, flowFadeInDuration).SetEase(Ease.OutQuad);
        }

        private void DeactivateFlowGlow()
        {
            isFlowActive = false;
            if (flowGlow == null) return;
            flowGlow.DOKill();
            flowGlow.DOFade(0f, 0.3f).SetEase(Ease.OutQuad);
        }

        // --- Perfect hit flash ---

        private void HandleDjembeTap(string accuracy)
        {
            if (accuracy != "perfect") return;
            if (beatFlash == null) return;

            beatFlash.DOKill();
            beatFlash.color = new Color(1f, 1f, 1f, 0.25f);
            beatFlash.DOFade(0f, 0.08f).SetEase(Ease.OutQuad);
        }

        // --- Combo milestone gold flash ---

        private void HandleComboMilestone(int threshold)
        {
            if (beatFlash == null) return;

            beatFlash.DOKill();
            beatFlash.color = new Color(1f, 0.84f, 0f, 0.15f);
            beatFlash.DOFade(0f, 0.12f).SetEase(Ease.OutQuad);

            // Activate Griot glow at milestone 30+
            if (threshold >= 30 && !isGriotActive)
            {
                ActivateGriotGlow();
            }
        }

        // --- Danger vignette when bar < threshold ---

        private void HandleBarValueChanged(string member, float value)
        {
            if (value > dangerThreshold || vignette == null) return;

            vignette.DOKill();
            vignette.color = dangerColor;
            vignette.DOFade(baseVignetteAlpha, 0.3f).SetEase(Ease.OutQuad);
        }

        // --- Griot mode edge glow ---

        private void ActivateGriotGlow()
        {
            isGriotActive = true;
            if (flowGlow == null) return;

            // Griot overrides flow glow color with purple
            flowGlow.DOKill();
            flowGlow.color = new Color(griotColor.r, griotColor.g, griotColor.b, 0f);
            flowGlow.DOFade(griotColor.a, griotFadeInDuration).SetEase(Ease.OutQuad);
        }

        private void HandleComboLost()
        {
            // Deactivate Griot glow on combo break
            if (isGriotActive)
            {
                isGriotActive = false;
                if (flowGlow != null)
                {
                    flowGlow.DOKill();
                    if (isFlowActive)
                    {
                        // Revert to flow gold
                        flowGlow.DOFade(0f, 0.3f).OnComplete(() =>
                        {
                            flowGlow.color = flowColor;
                            flowGlow.DOFade(flowColor.a, 0.3f);
                        });
                    }
                    else
                    {
                        flowGlow.DOFade(0f, 0.3f);
                    }
                }
            }

            // Red edge flash on combo break
            if (beatFlash != null)
            {
                beatFlash.DOKill();
                beatFlash.color = new Color(0.9f, 0.22f, 0.27f, 0.15f);
                beatFlash.DOFade(0f, 0.2f).SetEase(Ease.OutQuad);
            }
        }

        // --- Generic screen flash (from GameEvents.OnScreenFlash) ---

        private void HandleScreenFlash(Color color, float alpha, float duration)
        {
            if (beatFlash == null) return;

            beatFlash.DOKill();
            beatFlash.color = new Color(color.r, color.g, color.b, alpha);
            beatFlash.DOFade(0f, duration).SetEase(Ease.OutQuad);
        }

        // --- Utility ---

        private static void SetImageAlpha(Image img, float alpha)
        {
            if (img == null) return;
            Color c = img.color;
            c.a = alpha;
            img.color = c;
        }
    }
}
