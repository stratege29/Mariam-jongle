using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;
using MariamJongle.Core;

namespace MariamJongle.UI
{
    /// <summary>
    /// Visual feedback for game buttons (Pied, Tete, Epaule, Bonus).
    /// Handles press animation, color, and star indicator overlay.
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

        [Header("Press Animation")]
        [SerializeField] private float pressScale = 0.88f;
        [SerializeField] private float pressDuration = 0.06f;
        [SerializeField] private float releaseDuration = 0.15f;
        [SerializeField] private float bounceOvershoot = 1.08f;
        [SerializeField] private float pressShadowAlpha = 0.3f;
        [SerializeField] private float normalShadowAlpha = 0.6f;

        [Header("Star Overlay")]
        [SerializeField] private GameObject starOverlay;

        private Vector3 normalScale;
        private bool isPressed;
        private Coroutine pressCoroutine;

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
        }

        private void OnDisable()
        {
            GameEvents.OnStarSpawned -= HandleStarSpawned;
            GameEvents.OnStarCollected -= HandleStarRemoved;
            GameEvents.OnStarMissed -= HandleStarRemoved;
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
    }
}
