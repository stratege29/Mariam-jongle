using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;
using MariamJongle.Core;

namespace MariamJongle.UI
{
    /// <summary>
    /// Visual feedback for game buttons (Pied, Tete, Epaule, Bonus).
    /// Handles press animation, color, fatigue feedback, and star indicator overlay.
    /// </summary>
    [RequireComponent(typeof(Button))]
    public class GameButtonUI : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        [Header("Configuration")]
        [SerializeField] private string memberName; // "pied", "tete", "epaule", "bonus"

        [Header("Visuals")]
        [SerializeField] private Image buttonImage;
        [SerializeField] private Image iconImage;
        [SerializeField] private RectTransform buttonRect;
        [SerializeField] private Image shadowImage;

        [Header("Colors")]
        [SerializeField] private Color normalColor = Color.white;
        [SerializeField] private Color pressedColor = Color.gray;

        [Header("Fatigue Colors")]
        [SerializeField] private Color fatigueWarningColor = new Color(1f, 0.65f, 0f, 1f);
        [SerializeField] private Color fatigueBlockedColor = new Color(1f, 0.15f, 0.1f, 1f);

        [Header("Press Animation")]
        [SerializeField] private float pressScale = 0.88f;
        [SerializeField] private float pressDuration = 0.06f;
        [SerializeField] private float releaseDuration = 0.15f;
        [SerializeField] private float bounceOvershoot = 1.08f;
        [SerializeField] private float pressShadowAlpha = 0.3f;
        [SerializeField] private float normalShadowAlpha = 0.6f;

        [Header("Blocked Shake")]
        [SerializeField] private float shakeIntensity = 8f;
        [SerializeField] private float shakeDuration = 0.15f;

        [Header("Star Overlay")]
        [SerializeField] private GameObject starOverlay;

        private Vector3 normalScale;
        private bool isPressed;
        private Coroutine pressCoroutine;
        private Coroutine shakeCoroutine;
        private Coroutine fatigueFlashCoroutine;
        private float currentFatigueLevel;

        private void Awake()
        {
            if (buttonRect != null)
            {
                normalScale = buttonRect.localScale;
            }
        }

        private void OnEnable()
        {
            GameEvents.OnStarSpawned += HandleStarSpawned;
            GameEvents.OnStarCollected += HandleStarRemoved;
            GameEvents.OnStarMissed += HandleStarRemoved;
            GameEvents.OnButtonBlocked += HandleButtonBlocked;
            GameEvents.OnFatigueChanged += HandleFatigueChanged;
            GameEvents.OnMemberRecovered += HandleMemberRecovered;
        }

        private void OnDisable()
        {
            GameEvents.OnStarSpawned -= HandleStarSpawned;
            GameEvents.OnStarCollected -= HandleStarRemoved;
            GameEvents.OnStarMissed -= HandleStarRemoved;
            GameEvents.OnButtonBlocked -= HandleButtonBlocked;
            GameEvents.OnFatigueChanged -= HandleFatigueChanged;
            GameEvents.OnMemberRecovered -= HandleMemberRecovered;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            isPressed = true;
            AnimateTo(pressedColor, normalScale * pressScale, pressDuration);

            if (shadowImage != null)
            {
                Color c = shadowImage.color;
                c.a = pressShadowAlpha;
                shadowImage.color = c;
            }
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            isPressed = false;
            AnimateTo(normalColor, normalScale, releaseDuration, bounceOvershoot);

            if (shadowImage != null)
            {
                Color c = shadowImage.color;
                c.a = normalShadowAlpha;
                shadowImage.color = c;
            }
        }

        private void AnimateTo(Color targetColor, Vector3 targetScale, float duration, float overshoot = 1f)
        {
            if (pressCoroutine != null) StopCoroutine(pressCoroutine);
            pressCoroutine = StartCoroutine(AnimatePress(targetColor, targetScale, duration, overshoot));
        }

        private IEnumerator AnimatePress(Color targetColor, Vector3 targetScale, float duration, float overshoot)
        {
            Color startColor = buttonImage != null ? buttonImage.color : normalColor;
            Vector3 startScale = buttonRect != null ? buttonRect.localScale : normalScale;
            Vector3 overshootScale = overshoot > 1f ? targetScale * overshoot : targetScale;
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / duration);

                // Ease-out cubic
                float eased = 1f - (1f - t) * (1f - t) * (1f - t);

                if (buttonImage != null)
                    buttonImage.color = Color.Lerp(startColor, targetColor, eased);

                if (buttonRect != null)
                {
                    if (overshoot > 1f)
                    {
                        // Go past target then settle back
                        Vector3 scale = eased < 0.6f
                            ? Vector3.Lerp(startScale, overshootScale, eased / 0.6f)
                            : Vector3.Lerp(overshootScale, targetScale, (eased - 0.6f) / 0.4f);
                        buttonRect.localScale = scale;
                    }
                    else
                    {
                        buttonRect.localScale = Vector3.Lerp(startScale, targetScale, eased);
                    }
                }

                yield return null;
            }

            // Snap to final values
            if (buttonImage != null) buttonImage.color = targetColor;
            if (buttonRect != null) buttonRect.localScale = targetScale;
            pressCoroutine = null;
        }

        private void HandleStarSpawned(string member)
        {
            if (member != memberName) return;
            if (starOverlay != null) starOverlay.SetActive(true);
        }

        private void HandleStarRemoved(string member)
        {
            if (member != memberName) return;
            if (starOverlay != null) starOverlay.SetActive(false);
        }

        // --- Fatigue Feedback ---

        private void HandleButtonBlocked(string member, FatigueBlockReason reason)
        {
            if (member != memberName) return;

            // Shake the button to communicate "blocked"
            if (shakeCoroutine != null) StopCoroutine(shakeCoroutine);
            shakeCoroutine = StartCoroutine(ShakeCoroutine());

            // Brief red flash
            if (fatigueFlashCoroutine != null) StopCoroutine(fatigueFlashCoroutine);
            fatigueFlashCoroutine = StartCoroutine(FlashColor(fatigueBlockedColor, 0.15f));
        }

        private void HandleFatigueChanged(string member, float level)
        {
            if (member != memberName) return;
            currentFatigueLevel = level;

            // Tint button when approaching fatigue (warning at 60%+)
            if (buttonImage != null && !isPressed && level < 1f)
            {
                if (level >= 0.6f)
                {
                    float t = (level - 0.6f) / 0.4f; // 0 at 60%, 1 at 100%
                    buttonImage.color = Color.Lerp(normalColor, fatigueWarningColor, t * 0.4f);
                }
                else
                {
                    buttonImage.color = normalColor;
                }
            }
        }

        private void HandleMemberRecovered(string member)
        {
            if (member != memberName) return;
            currentFatigueLevel = 0f;

            // Green flash on recovery
            if (fatigueFlashCoroutine != null) StopCoroutine(fatigueFlashCoroutine);
            fatigueFlashCoroutine = StartCoroutine(FlashColor(Color.green, 0.25f));
        }

        private IEnumerator ShakeCoroutine()
        {
            if (buttonRect == null) yield break;

            Vector3 originalPos = buttonRect.anchoredPosition3D;
            float elapsed = 0f;

            while (elapsed < shakeDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = 1f - (elapsed / shakeDuration);
                float offsetX = Random.Range(-1f, 1f) * shakeIntensity * t;
                buttonRect.anchoredPosition3D = originalPos + new Vector3(offsetX, 0f, 0f);
                yield return null;
            }

            buttonRect.anchoredPosition3D = originalPos;
            shakeCoroutine = null;
        }

        private IEnumerator FlashColor(Color flashColor, float duration)
        {
            if (buttonImage == null) yield break;

            Color startColor = buttonImage.color;
            float elapsed = 0f;

            // Flash in
            while (elapsed < duration * 0.3f)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = elapsed / (duration * 0.3f);
                buttonImage.color = Color.Lerp(startColor, flashColor, t);
                yield return null;
            }

            // Flash out
            elapsed = 0f;
            while (elapsed < duration * 0.7f)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = elapsed / (duration * 0.7f);
                buttonImage.color = Color.Lerp(flashColor, normalColor, t);
                yield return null;
            }

            buttonImage.color = normalColor;
            fatigueFlashCoroutine = null;
        }
    }
}
