using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using TMPro;
using MariamJongle.Core;

namespace MariamJongle.UI
{
    /// <summary>
    /// HUD element showing groove level (bar + percentage), tier name,
    /// and visual feedback on tier transitions and beat pulses.
    /// </summary>
    public class GrooveUI : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private Image grooveBarFill;
        [SerializeField] private TextMeshProUGUI percentLabel;
        [SerializeField] private TextMeshProUGUI tierLabel;
        [SerializeField] private Image tierChangeFlash;

        [Header("Tier Names")]
        [SerializeField] private string[] tierNames = { "", "CADENCE", "RYTHME", "TRANSE", "FLOW STATE" };

        // Tier colors: Silence, Cadence, Rythme, Transe, Flow State
        private static readonly Color[] TierColors =
        {
            new Color(0.4f, 0.4f, 0.4f),
            new Color(0.1f, 0.8f, 0.4f),
            new Color(1f, 0.84f, 0f),
            new Color(0.58f, 0.17f, 0.75f),
            new Color(1f, 1f, 1f),
        };

        private int currentTier;
        private int previousTier;
        private Coroutine tierFlashCoroutine;
        private Coroutine barPulseCoroutine;

        private void Awake()
        {
            // Start hidden
            if (tierChangeFlash != null)
            {
                Color c = tierChangeFlash.color;
                c.a = 0f;
                tierChangeFlash.color = c;
            }
            if (tierLabel != null)
                tierLabel.text = "";
            if (percentLabel != null)
                percentLabel.text = "0%";
            if (grooveBarFill != null)
                grooveBarFill.fillAmount = 0f;
        }

        private void OnEnable()
        {
            GameEvents.OnGrooveChanged += UpdateBar;
            GameEvents.OnGrooveTierChanged += HandleTierChange;
            GameEvents.OnBeat += PulseBar;
        }

        private void OnDisable()
        {
            GameEvents.OnGrooveChanged -= UpdateBar;
            GameEvents.OnGrooveTierChanged -= HandleTierChange;
            GameEvents.OnBeat -= PulseBar;
        }

        private void UpdateBar(float groove)
        {
            if (grooveBarFill != null)
            {
                grooveBarFill.fillAmount = groove / 100f;
                if (currentTier >= 0 && currentTier < TierColors.Length)
                    grooveBarFill.color = TierColors[currentTier];
            }

            if (percentLabel != null)
                percentLabel.text = $"{Mathf.RoundToInt(groove)}%";
        }

        private void HandleTierChange(int newTier)
        {
            previousTier = currentTier;
            currentTier = Mathf.Clamp(newTier, 0, TierColors.Length - 1);

            // Update tier label
            if (tierLabel != null)
            {
                if (currentTier >= 0 && currentTier < tierNames.Length)
                    tierLabel.text = tierNames[currentTier];
                if (currentTier < TierColors.Length)
                    tierLabel.color = TierColors[currentTier];
            }

            // Flash on transition
            if (tierChangeFlash != null)
            {
                if (tierFlashCoroutine != null) StopCoroutine(tierFlashCoroutine);
                tierFlashCoroutine = StartCoroutine(TierFlashCoroutine(currentTier > previousTier));
            }

            // Scale punch on tier label for tier UP
            if (currentTier > previousTier && tierLabel != null)
            {
                StartCoroutine(TierLabelPunchCoroutine());
            }
        }

        private IEnumerator TierFlashCoroutine(bool tierUp)
        {
            Color flashColor;
            float flashAlpha;
            float duration;

            if (tierUp)
            {
                flashColor = currentTier < TierColors.Length ? TierColors[currentTier] : Color.white;
                flashAlpha = 0.5f;
                duration = 0.5f;
            }
            else
            {
                flashColor = new Color(0.9f, 0.2f, 0.15f);
                flashAlpha = 0.2f;
                duration = 0.3f;
            }

            // Flash in
            flashColor.a = flashAlpha;
            tierChangeFlash.color = flashColor;

            // Fade out
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                Color c = flashColor;
                c.a = Mathf.Lerp(flashAlpha, 0f, t);
                tierChangeFlash.color = c;
                yield return null;
            }

            Color final_ = flashColor;
            final_.a = 0f;
            tierChangeFlash.color = final_;
            tierFlashCoroutine = null;
        }

        private IEnumerator TierLabelPunchCoroutine()
        {
            Transform t = tierLabel.transform;
            Vector3 baseScale = Vector3.one;
            Vector3 punchScale = baseScale * 1.4f;
            float duration = 0.3f;
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float progress = Mathf.Clamp01(elapsed / duration);
                // Overshoot then settle
                float eased = progress < 0.4f
                    ? Mathf.Lerp(0f, 1f, progress / 0.4f)
                    : Mathf.Lerp(1f, 0f, (progress - 0.4f) / 0.6f);
                t.localScale = Vector3.Lerp(baseScale, punchScale, eased);
                yield return null;
            }

            t.localScale = baseScale;
        }

        private void PulseBar()
        {
            // Only pulse at tier 2+ (Rythme and above)
            if (currentTier < 2) return;
            if (grooveBarFill == null) return;

            if (barPulseCoroutine != null) StopCoroutine(barPulseCoroutine);
            barPulseCoroutine = StartCoroutine(BarPulseCoroutine());
        }

        private IEnumerator BarPulseCoroutine()
        {
            Transform t = grooveBarFill.transform;
            Vector3 baseScale = Vector3.one;
            // Stronger pulse at higher tiers
            float intensity = 1f + (currentTier - 1) * 0.01f; // 1.01, 1.02, 1.03
            Vector3 pulseScale = new Vector3(baseScale.x * intensity, baseScale.y * 1.04f, baseScale.z);
            float duration = 0.12f;
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float progress = Mathf.Clamp01(elapsed / duration);
                float eased = 1f - (1f - progress) * (1f - progress);
                t.localScale = Vector3.Lerp(pulseScale, baseScale, eased);
                yield return null;
            }

            t.localScale = baseScale;
            barPulseCoroutine = null;
        }
    }
}
