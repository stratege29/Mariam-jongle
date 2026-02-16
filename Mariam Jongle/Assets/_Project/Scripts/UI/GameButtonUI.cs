using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using DG.Tweening;
using MariamJongle.Core;

namespace MariamJongle.UI
{
    /// <summary>
    /// Visual feedback for game buttons (Pied, Tete, Epaule, Bonus).
    /// Handles press/release with DOTween, fatigue tinting,
    /// blocked shake, flash overlay for hits, and star indicator.
    /// </summary>
    [RequireComponent(typeof(Button))]
    public class GameButtonUI : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        [Header("Configuration")]
        [SerializeField] private string memberName;

        [Header("Visuals")]
        [SerializeField] private Image buttonImage;
        [SerializeField] private Image iconImage;
        [SerializeField] private RectTransform buttonRect;
        [SerializeField] private Image shadowImage;

        [Header("Flash Overlay")]
        [SerializeField] private Image flashOverlay;

        [Header("Ring Expand")]
        [SerializeField] private Image ringExpand;

        [Header("Particles")]
        [SerializeField] private HitParticleSystem particles;

        [Header("Colors")]
        [SerializeField] private Color normalColor = Color.white;
        [SerializeField] private Color pressedColor = Color.gray;

        [Header("Fatigue Colors")]
        [SerializeField] private Color fatigueWarningColor = new Color(1f, 0.65f, 0f, 1f);
        [SerializeField] private Color fatigueBlockedColor = new Color(1f, 0.15f, 0.1f, 1f);

        [Header("Press Animation")]
        [SerializeField] private float pressScale = 0.88f;
        [SerializeField] private float pressDuration = 0.05f;
        [SerializeField] private float releaseDuration = 0.15f;
        [SerializeField] private float normalShadowAlpha = 0.6f;
        [SerializeField] private float pressShadowAlpha = 0.3f;

        [Header("Blocked Shake")]
        [SerializeField] private float shakeIntensity = 8f;
        [SerializeField] private float shakeDuration = 0.15f;

        [Header("Star Overlay")]
        [SerializeField] private GameObject starOverlay;

        private Vector3 normalScale;
        private bool isPressed;
        private float currentFatigueLevel;

        private void Awake()
        {
            if (buttonRect != null)
                normalScale = buttonRect.localScale;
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

            KillAllTweens();
        }

        private void KillAllTweens()
        {
            if (buttonRect != null) buttonRect.DOKill();
            if (buttonImage != null) buttonImage.DOKill();
            if (shadowImage != null) shadowImage.DOKill();
            if (flashOverlay != null) flashOverlay.DOKill();
            if (ringExpand != null)
            {
                ringExpand.DOKill();
                ringExpand.transform.DOKill();
            }
        }

        // --- Pointer events ---

        public void OnPointerDown(PointerEventData eventData)
        {
            isPressed = true;

            if (buttonRect != null)
            {
                buttonRect.DOKill();
                buttonRect.DOScale(normalScale * pressScale, pressDuration)
                    .SetEase(Ease.OutQuad).SetUpdate(true);
            }

            if (buttonImage != null)
            {
                buttonImage.DOKill();
                buttonImage.DOColor(pressedColor, pressDuration).SetUpdate(true);
            }

            if (shadowImage != null)
            {
                shadowImage.DOKill();
                shadowImage.DOFade(pressShadowAlpha, pressDuration).SetUpdate(true);
            }
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            isPressed = false;

            if (buttonRect != null)
            {
                buttonRect.DOKill();
                buttonRect.DOScale(normalScale, releaseDuration)
                    .SetEase(Ease.OutBack).SetUpdate(true);
            }

            if (buttonImage != null)
            {
                buttonImage.DOKill();
                buttonImage.DOColor(normalColor, 0.1f).SetUpdate(true);
            }

            if (shadowImage != null)
            {
                shadowImage.DOKill();
                shadowImage.DOFade(normalShadowAlpha, 0.1f).SetUpdate(true);
            }
        }

        // --- Flash overlay (called externally or from events) ---

        public void FlashHit(Color color, float alpha = 0.4f, float duration = 0.12f)
        {
            if (flashOverlay == null) return;

            flashOverlay.DOKill();
            flashOverlay.color = new Color(color.r, color.g, color.b, alpha);
            flashOverlay.DOFade(0f, duration).SetEase(Ease.OutQuad).SetUpdate(true);
        }

        // --- Hit effect (flash + ring + particles) ---

        /// <summary>
        /// Full hit visual feedback: flash overlay, expanding ring, and particle burst.
        /// Call from gameplay events based on hit quality.
        /// </summary>
        /// <param name="quality">"perfect", "good", or "miss"</param>
        public void PlayHitEffect(string quality)
        {
            // 1. Flash overlay color by quality
            Color flashColor = quality switch
            {
                "perfect" => new Color(1f, 0.84f, 0f, 0.5f),
                "good" => new Color(1f, 1f, 1f, 0.4f),
                _ => new Color(1f, 1f, 1f, 0.3f)
            };
            FlashHit(flashColor, flashColor.a, quality == "perfect" ? 0.15f : 0.12f);

            // 2. Ring expand
            if (ringExpand != null)
            {
                ringExpand.DOKill();
                ringExpand.transform.DOKill();
                ringExpand.gameObject.SetActive(true);
                ringExpand.color = new Color(flashColor.r, flashColor.g, flashColor.b, 0.4f);
                ringExpand.transform.localScale = Vector3.one;

                Sequence ring = DOTween.Sequence();
                ring.Append(ringExpand.transform.DOScale(1.5f, 0.3f).SetEase(Ease.OutQuad));
                ring.Join(ringExpand.DOFade(0f, 0.3f));
                ring.OnComplete(() => ringExpand.gameObject.SetActive(false));
            }

            // 3. Particle burst from button position
            if (particles != null && buttonRect != null)
            {
                particles.Burst(buttonRect.anchoredPosition, quality);
            }
        }

        // --- Star overlay ---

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

        // --- Fatigue ---

        private void HandleButtonBlocked(string member, FatigueBlockReason reason)
        {
            if (member != memberName) return;

            // Shake
            if (buttonRect != null)
            {
                buttonRect.DOKill();
                buttonRect.DOShakeAnchorPos(shakeDuration, shakeIntensity, 20, 90f)
                    .SetEase(Ease.OutQuad).SetUpdate(true);
            }

            // Red flash
            FlashHit(fatigueBlockedColor, 0.6f, 0.1f);
        }

        private void HandleFatigueChanged(string member, float level)
        {
            if (member != memberName) return;
            currentFatigueLevel = level;

            if (buttonImage != null && !isPressed && level < 1f)
            {
                if (level >= 0.6f)
                {
                    float t = (level - 0.6f) / 0.4f;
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

            FlashHit(Color.green, 0.4f, 0.25f);
        }

        public void ApplyLevelColors(Color baseColor, Color accent)
        {
            normalColor = baseColor;
            if (buttonImage != null)
                buttonImage.color = baseColor;
        }

        public void PlayEntranceAnimation(float delay)
        {
            if (buttonRect == null) return;

            Vector3 targetScale = normalScale;
            buttonRect.localScale = Vector3.zero;
            Vector2 startOffset = Vector2.down * 300f;
            Vector2 targetPos = buttonRect.anchoredPosition;
            buttonRect.anchoredPosition = targetPos + startOffset;

            Sequence entrance = DOTween.Sequence();
            entrance.SetDelay(delay);
            entrance.Append(buttonRect.DOAnchorPos(targetPos, 0.3f).SetEase(Ease.OutCubic));
            entrance.Join(buttonRect.DOScale(targetScale, 0.3f).SetEase(Ease.OutBack, 1.5f));
            entrance.AppendCallback(() =>
            {
                FlashHit(Color.white, 0.6f, 0.2f);
            });
        }
    }
}
