using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;
using TMPro;
using MariamJongle.Core;
using MariamJongle.Input;
using MariamJongle.Gameplay;

namespace MariamJongle.UI
{
    /// <summary>
    /// 4th button: Djembe. Hybrid groove + bonus button.
    /// Displays beat ring pulse, accuracy feedback, groove ring fill,
    /// bonus icon with countdown, and press animation.
    /// </summary>
    public class DjembeButtonUI : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        [Header("UI References")]
        [SerializeField] private Image background;
        [SerializeField] private Image beatRing;
        [SerializeField] private Image grooveRingFill;
        [SerializeField] private TextMeshProUGUI accuracyLabel;
        [SerializeField] private RectTransform buttonRect;

        [Header("Bonus Display")]
        [SerializeField] private GameObject bonusIconContainer;
        [SerializeField] private Image bonusIcon;
        [SerializeField] private TextMeshProUGUI bonusCountdownText;

        [Header("Beat Ring Animation")]
        [SerializeField] private float beatPulseScale = 1.3f;
        [SerializeField] private float beatPulseDuration = 0.15f;

        [Header("Accuracy Colors")]
        [SerializeField] private Color perfectColor = new Color(0.1f, 0.9f, 0.3f);
        [SerializeField] private Color goodColor = new Color(1f, 0.85f, 0f);
        [SerializeField] private Color missColor = new Color(0.9f, 0.2f, 0.15f);
        [SerializeField] private Color defaultRingColor = Color.white;

        [Header("Bonus Colors")]
        [SerializeField] private Color bonusActiveRingColor = new Color(1f, 0.8f, 0f);
        [SerializeField] private float bonusPulseScale = 1.4f;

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
        private Coroutine bonusAnimCoroutine;
        private int currentTier;
        private bool isBonusShowing;

        private void Awake()
        {
            if (buttonRect != null)
                normalScale = buttonRect.localScale;

            if (accuracyLabel != null)
            {
                accuracyLabel.text = "";
                accuracyLabel.alpha = 0f;
            }

            if (bonusIconContainer != null)
                bonusIconContainer.SetActive(false);
        }

        private void OnEnable()
        {
            GameEvents.OnBeat += AnimateBeatPulse;
            GameEvents.OnDjembeTap += ShowAccuracyFeedback;
            GameEvents.OnGrooveChanged += UpdateGrooveRing;
            GameEvents.OnGrooveTierChanged += HandleTierChanged;

            // Bonus events
            GameEvents.OnDjembeBonusSpawned += HandleBonusSpawned;
            GameEvents.OnDjembeBonusTapped += HandleBonusTapped;
            GameEvents.OnDjembeBonusActivated += HandleBonusActivated;
            GameEvents.OnDjembeBonusMissed += HandleBonusMissed;
        }

        private void OnDisable()
        {
            GameEvents.OnBeat -= AnimateBeatPulse;
            GameEvents.OnDjembeTap -= ShowAccuracyFeedback;
            GameEvents.OnGrooveChanged -= UpdateGrooveRing;
            GameEvents.OnGrooveTierChanged -= HandleTierChanged;

            GameEvents.OnDjembeBonusSpawned -= HandleBonusSpawned;
            GameEvents.OnDjembeBonusTapped -= HandleBonusTapped;
            GameEvents.OnDjembeBonusActivated -= HandleBonusActivated;
            GameEvents.OnDjembeBonusMissed -= HandleBonusMissed;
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

            float scale = isBonusShowing ? bonusPulseScale : beatPulseScale;
            beatPulseCoroutine = StartCoroutine(BeatPulseCoroutine(scale));
        }

        private IEnumerator BeatPulseCoroutine(float pulseAmount)
        {
            Transform ringTransform = beatRing.transform;
            Vector3 baseScale = Vector3.one;
            Vector3 pulseScale = baseScale * pulseAmount;
            float elapsed = 0f;

            float alpha = currentTier >= 2 ? 1f : 0.7f;
            if (isBonusShowing) alpha = 1f;
            Color c = beatRing.color;
            c.a = alpha;
            beatRing.color = c;

            while (elapsed < beatPulseDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / beatPulseDuration);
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
                        accuracyLabel.text = "";
                        accuracyLabel.alpha = 0f;
                        break;
                }
            }

            if (!gameObject.activeInHierarchy) return;
            if (accuracyFadeCoroutine != null) StopCoroutine(accuracyFadeCoroutine);
            accuracyFadeCoroutine = StartCoroutine(AccuracyFadeCoroutine());
        }

        private IEnumerator AccuracyFadeCoroutine()
        {
            float elapsed = 0f;
            Color ringStart = beatRing != null ? beatRing.color : defaultRingColor;
            float labelAlpha = accuracyLabel != null ? accuracyLabel.alpha : 0f;

            Color ringTarget = isBonusShowing ? bonusActiveRingColor : defaultRingColor;

            float ringFadeDuration = 0.2f;
            float labelFadeDuration = 0.4f;
            float maxDuration = Mathf.Max(ringFadeDuration, labelFadeDuration);

            while (elapsed < maxDuration)
            {
                elapsed += Time.deltaTime;

                if (beatRing != null && elapsed <= ringFadeDuration)
                {
                    float t = Mathf.Clamp01(elapsed / ringFadeDuration);
                    beatRing.color = Color.Lerp(ringStart, ringTarget, t);
                }

                if (accuracyLabel != null && elapsed <= labelFadeDuration)
                {
                    float t = Mathf.Clamp01(elapsed / labelFadeDuration);
                    accuracyLabel.alpha = Mathf.Lerp(labelAlpha, 0f, t);
                }

                yield return null;
            }

            if (beatRing != null) beatRing.color = ringTarget;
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

        // --- Bonus Display ---

        private void HandleBonusSpawned(string bonusId, string displayName, Sprite icon, int beatsRemaining)
        {
            isBonusShowing = true;

            if (bonusIconContainer != null)
                bonusIconContainer.SetActive(true);

            if (bonusIcon != null && icon != null)
                bonusIcon.sprite = icon;

            if (bonusCountdownText != null)
                bonusCountdownText.text = beatsRemaining.ToString();

            // Switch ring to bonus color
            if (beatRing != null)
                beatRing.color = bonusActiveRingColor;

            // Spawn pop-in animation
            if (bonusIconContainer != null && gameObject.activeInHierarchy)
            {
                if (bonusAnimCoroutine != null) StopCoroutine(bonusAnimCoroutine);
                bonusAnimCoroutine = StartCoroutine(BonusSpawnAnimation());
            }
        }

        private void HandleBonusTapped(int beatsRemaining, string accuracy)
        {
            if (bonusCountdownText != null)
                bonusCountdownText.text = beatsRemaining > 0 ? beatsRemaining.ToString() : "";

            // Flash ring on tap
            if (beatRing != null)
            {
                Color flash = accuracy == "perfect" ? perfectColor : goodColor;
                beatRing.color = flash;
            }
        }

        private void HandleBonusActivated(string bonusId, float quality)
        {
            isBonusShowing = false;

            if (beatRing != null)
                beatRing.color = defaultRingColor;

            if (bonusIconContainer != null && gameObject.activeInHierarchy)
            {
                if (bonusAnimCoroutine != null) StopCoroutine(bonusAnimCoroutine);
                bonusAnimCoroutine = StartCoroutine(BonusCelebrateAnimation());
            }
            else if (bonusIconContainer != null)
            {
                bonusIconContainer.SetActive(false);
            }
        }

        private void HandleBonusMissed(string bonusId)
        {
            isBonusShowing = false;

            if (beatRing != null)
                beatRing.color = defaultRingColor;

            if (bonusIconContainer != null && gameObject.activeInHierarchy)
            {
                if (bonusAnimCoroutine != null) StopCoroutine(bonusAnimCoroutine);
                bonusAnimCoroutine = StartCoroutine(BonusFailAnimation());
            }
            else if (bonusIconContainer != null)
            {
                bonusIconContainer.SetActive(false);
            }
        }

        // --- Bonus Animations ---

        private IEnumerator BonusSpawnAnimation()
        {
            Transform t = bonusIconContainer.transform;
            Vector3 targetScale = t.localScale;
            t.localScale = Vector3.zero;

            float elapsed = 0f;
            float duration = 0.2f;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float p = Mathf.Clamp01(elapsed / duration);
                // Overshoot ease
                float eased = 1f + 0.3f * Mathf.Sin(p * Mathf.PI);
                t.localScale = targetScale * (p < 1f ? eased * p : 1f);
                yield return null;
            }

            t.localScale = targetScale;
            bonusAnimCoroutine = null;
        }

        private IEnumerator BonusCelebrateAnimation()
        {
            Transform t = bonusIconContainer.transform;
            Vector3 startScale = t.localScale;
            CanvasGroup cg = bonusIconContainer.GetComponent<CanvasGroup>();
            if (cg == null) cg = bonusIconContainer.AddComponent<CanvasGroup>();

            float elapsed = 0f;
            float duration = 0.35f;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float p = Mathf.Clamp01(elapsed / duration);
                t.localScale = startScale * (1f + p * 0.5f);
                cg.alpha = 1f - p;
                yield return null;
            }

            bonusIconContainer.SetActive(false);
            t.localScale = startScale;
            cg.alpha = 1f;
            bonusAnimCoroutine = null;
        }

        private IEnumerator BonusFailAnimation()
        {
            Transform t = bonusIconContainer.transform;
            Vector3 originalPos = t.localPosition;
            CanvasGroup cg = bonusIconContainer.GetComponent<CanvasGroup>();
            if (cg == null) cg = bonusIconContainer.AddComponent<CanvasGroup>();

            float elapsed = 0f;
            float duration = 0.3f;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float p = Mathf.Clamp01(elapsed / duration);

                // Shake that decays
                float shake = (1f - p) * 8f;
                t.localPosition = originalPos + new Vector3(
                    Random.Range(-shake, shake),
                    Random.Range(-shake, shake),
                    0f
                );
                cg.alpha = 1f - p;
                yield return null;
            }

            bonusIconContainer.SetActive(false);
            t.localPosition = originalPos;
            cg.alpha = 1f;
            bonusAnimCoroutine = null;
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
