using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;
using TMPro;
using MariamJongle.Core;
using MariamJongle.Input;

namespace MariamJongle.UI
{
    /// <summary>
    /// 4th button: Djembe. Displays beat ring pulse, accuracy feedback,
    /// groove ring fill, and press animation. Calls InputManager.OnDjembeButtonPressed().
    /// </summary>
    public class DjembeButtonUI : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        [Header("UI References")]
        [SerializeField] private Image background;
        [SerializeField] private Image beatRing;
        [SerializeField] private Image grooveRingFill;
        [SerializeField] private TextMeshProUGUI accuracyLabel;
        [SerializeField] private RectTransform buttonRect;

        [Header("Beat Ring Animation")]
        [SerializeField] private float beatPulseScale = 1.3f;
        [SerializeField] private float beatPulseDuration = 0.15f;

        [Header("Accuracy Colors")]
        [SerializeField] private Color perfectColor = new Color(0.1f, 0.9f, 0.3f);
        [SerializeField] private Color goodColor = new Color(1f, 0.85f, 0f);
        [SerializeField] private Color missColor = new Color(0.9f, 0.2f, 0.15f);
        [SerializeField] private Color defaultRingColor = Color.white;

        [Header("Press Animation")]
        [SerializeField] private float pressScale = 0.92f;
        [SerializeField] private float pressDuration = 0.08f;
        [SerializeField] private float releaseDuration = 0.12f;

        // Groove ring tier colors: Silence, Cadence, Rythme, Transe, Flow State
        private static readonly Color[] TierColors =
        {
            new Color(0.4f, 0.4f, 0.4f),
            new Color(0.1f, 0.8f, 0.4f),
            new Color(1f, 0.84f, 0f),
            new Color(0.58f, 0.17f, 0.75f),
            new Color(1f, 1f, 1f),
        };

        private Vector3 normalScale;
        private Coroutine beatPulseCoroutine;
        private Coroutine accuracyFadeCoroutine;
        private Coroutine pressCoroutine;
        private int currentTier;

        private void Awake()
        {
            if (buttonRect != null)
                normalScale = buttonRect.localScale;

            if (accuracyLabel != null)
            {
                accuracyLabel.text = "";
                accuracyLabel.alpha = 0f;
            }
        }

        private void OnEnable()
        {
            GameEvents.OnBeat += AnimateBeatPulse;
            GameEvents.OnDjembeTap += ShowAccuracyFeedback;
            GameEvents.OnGrooveChanged += UpdateGrooveRing;
            GameEvents.OnGrooveTierChanged += HandleTierChanged;
        }

        private void OnDisable()
        {
            GameEvents.OnBeat -= AnimateBeatPulse;
            GameEvents.OnDjembeTap -= ShowAccuracyFeedback;
            GameEvents.OnGrooveChanged -= UpdateGrooveRing;
            GameEvents.OnGrooveTierChanged -= HandleTierChanged;
        }

        // --- IPointerHandlers ---

        public void OnPointerDown(PointerEventData eventData)
        {
            AnimateScale(normalScale * pressScale, pressDuration);

            if (InputManager.Instance != null)
            {
                InputManager.Instance.OnDjembeButtonPressed();
            }
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            AnimateScale(normalScale, releaseDuration);
        }

        // --- Beat Ring Pulse ---

        private void AnimateBeatPulse()
        {
            if (beatRing == null || !gameObject.activeInHierarchy) return;
            if (beatPulseCoroutine != null) StopCoroutine(beatPulseCoroutine);
            beatPulseCoroutine = StartCoroutine(BeatPulseCoroutine());
        }

        private IEnumerator BeatPulseCoroutine()
        {
            Transform ringTransform = beatRing.transform;
            Vector3 baseScale = Vector3.one;
            Vector3 pulseScale = baseScale * beatPulseScale;
            float elapsed = 0f;

            // Brighten ring alpha at higher tiers
            float alpha = currentTier >= 2 ? 1f : 0.7f;
            Color c = beatRing.color;
            c.a = alpha;
            beatRing.color = c;

            while (elapsed < beatPulseDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / beatPulseDuration);
                // Ease-out: fast start, slow end
                float eased = 1f - (1f - t) * (1f - t);
                ringTransform.localScale = Vector3.Lerp(pulseScale, baseScale, eased);
                yield return null;
            }

            ringTransform.localScale = baseScale;
            beatPulseCoroutine = null;
        }

        // --- Accuracy Feedback ---

        private void ShowAccuracyFeedback(string accuracy)
        {
            if (beatRing != null)
            {
                switch (accuracy)
                {
                    case "perfect":
                        beatRing.color = perfectColor;
                        break;
                    case "good":
                        beatRing.color = goodColor;
                        break;
                    default:
                        beatRing.color = missColor;
                        break;
                }
            }

            if (accuracyLabel != null)
            {
                switch (accuracy)
                {
                    case "perfect":
                        accuracyLabel.text = "PERFECT!";
                        accuracyLabel.color = perfectColor;
                        accuracyLabel.alpha = 1f;
                        break;
                    case "good":
                        accuracyLabel.text = "GOOD";
                        accuracyLabel.color = goodColor;
                        accuracyLabel.alpha = 1f;
                        break;
                    default:
                        // No text for miss, just red ring flash
                        accuracyLabel.text = "";
                        accuracyLabel.alpha = 0f;
                        break;
                }
            }

            // Fade out ring color and accuracy label
            if (!gameObject.activeInHierarchy) return;
            if (accuracyFadeCoroutine != null) StopCoroutine(accuracyFadeCoroutine);
            accuracyFadeCoroutine = StartCoroutine(AccuracyFadeCoroutine());
        }

        private IEnumerator AccuracyFadeCoroutine()
        {
            // Fade ring color back to default over 0.2s
            float elapsed = 0f;
            Color ringStart = beatRing != null ? beatRing.color : defaultRingColor;
            float labelAlpha = accuracyLabel != null ? accuracyLabel.alpha : 0f;

            float ringFadeDuration = 0.2f;
            float labelFadeDuration = 0.4f;
            float maxDuration = Mathf.Max(ringFadeDuration, labelFadeDuration);

            while (elapsed < maxDuration)
            {
                elapsed += Time.deltaTime;

                if (beatRing != null && elapsed <= ringFadeDuration)
                {
                    float t = Mathf.Clamp01(elapsed / ringFadeDuration);
                    beatRing.color = Color.Lerp(ringStart, defaultRingColor, t);
                }

                if (accuracyLabel != null && elapsed <= labelFadeDuration)
                {
                    float t = Mathf.Clamp01(elapsed / labelFadeDuration);
                    accuracyLabel.alpha = Mathf.Lerp(labelAlpha, 0f, t);
                }

                yield return null;
            }

            if (beatRing != null) beatRing.color = defaultRingColor;
            if (accuracyLabel != null) accuracyLabel.alpha = 0f;
            accuracyFadeCoroutine = null;
        }

        // --- Groove Ring ---

        private void UpdateGrooveRing(float groove)
        {
            if (grooveRingFill != null)
            {
                grooveRingFill.fillAmount = groove / 100f;
                if (currentTier >= 0 && currentTier < TierColors.Length)
                    grooveRingFill.color = TierColors[currentTier];
            }
        }

        private void HandleTierChanged(int tier)
        {
            currentTier = Mathf.Clamp(tier, 0, TierColors.Length - 1);
        }

        // --- Press Animation ---

        private void AnimateScale(Vector3 targetScale, float duration)
        {
            if (buttonRect == null || !gameObject.activeInHierarchy) return;
            if (pressCoroutine != null) StopCoroutine(pressCoroutine);
            pressCoroutine = StartCoroutine(ScaleCoroutine(targetScale, duration));
        }

        private IEnumerator ScaleCoroutine(Vector3 targetScale, float duration)
        {
            Vector3 startScale = buttonRect.localScale;
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                float eased = 1f - (1f - t) * (1f - t) * (1f - t);
                buttonRect.localScale = Vector3.Lerp(startScale, targetScale, eased);
                yield return null;
            }

            buttonRect.localScale = targetScale;
            pressCoroutine = null;
        }
    }
}
