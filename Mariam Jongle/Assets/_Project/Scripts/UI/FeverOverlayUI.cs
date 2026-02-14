using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using MariamJongle.Core;

namespace MariamJongle.UI
{
    /// <summary>
    /// Fever mode visual overlay (combo 20+).
    /// Gold background pulse, border glow wave, floating ambient stars.
    /// Deactivates on combo break.
    /// </summary>
    public class FeverOverlayUI : MonoBehaviour
    {
        [Header("Overlay Elements")]
        [SerializeField] private Image backgroundOverlay;
        [SerializeField] private Image borderGlowTop;
        [SerializeField] private Image borderGlowBottom;
        [SerializeField] private Image borderGlowLeft;
        [SerializeField] private Image borderGlowRight;
        [SerializeField] private CanvasGroup canvasGroup;

        [Header("Ambient Particles")]
        [SerializeField] private RectTransform[] floatingStars;
        [SerializeField] private float starFloatSpeed = 30f;
        [SerializeField] private float starDriftRange = 100f;

        [Header("Colors")]
        [SerializeField] private Color overlayColor = new Color(1f, 0.78f, 0f, 0.08f);
        [SerializeField] private Color borderColor = new Color(1f, 0.84f, 0f, 0.4f);
        [SerializeField] private Color starColor = new Color(1f, 0.95f, 0.6f, 0.3f);

        [Header("Animation")]
        [SerializeField] private float activateDuration = 0.5f;
        [SerializeField] private float deactivateDuration = 0.3f;
        [SerializeField] private float borderPulseSpeed = 1.5f;

        private bool isActive;
        private Sequence borderPulseSeq;
        private Sequence[] starSequences;

        private void OnEnable()
        {
            GameEvents.OnComboMilestone += HandleComboMilestone;
            GameEvents.OnComboLost += HandleComboLost;
            GameEvents.OnBeat += HandleBeat;

            if (canvasGroup != null) canvasGroup.alpha = 0f;
            SetElementsActive(false);
        }

        private void OnDisable()
        {
            GameEvents.OnComboMilestone -= HandleComboMilestone;
            GameEvents.OnComboLost -= HandleComboLost;
            GameEvents.OnBeat -= HandleBeat;
            KillAllTweens();
        }

        private void HandleComboMilestone(int threshold)
        {
            if (threshold >= 20 && !isActive)
                Activate();
        }

        private void HandleComboLost()
        {
            if (isActive)
                Deactivate();
        }

        private void Activate()
        {
            isActive = true;
            SetElementsActive(true);

            if (canvasGroup != null)
            {
                canvasGroup.DOKill();
                canvasGroup.DOFade(1f, activateDuration).SetEase(Ease.OutQuad);
            }

            if (backgroundOverlay != null)
                backgroundOverlay.color = overlayColor;

            StartBorderPulse();
            StartFloatingStars();
        }

        private void Deactivate()
        {
            isActive = false;

            if (canvasGroup != null)
            {
                canvasGroup.DOKill();
                canvasGroup.DOFade(0f, deactivateDuration).SetEase(Ease.OutQuad)
                    .OnComplete(() =>
                    {
                        SetElementsActive(false);
                        KillAllTweens();
                    });
            }
        }

        private void HandleBeat()
        {
            if (!isActive || backgroundOverlay == null) return;

            backgroundOverlay.DOKill();
            backgroundOverlay.DOFade(overlayColor.a * 2f, 0.05f)
                .OnComplete(() => backgroundOverlay.DOFade(overlayColor.a, 0.15f));
        }

        private void StartBorderPulse()
        {
            borderPulseSeq?.Kill();

            Image[] borders = { borderGlowTop, borderGlowBottom, borderGlowLeft, borderGlowRight };
            foreach (var border in borders)
            {
                if (border != null) border.color = borderColor;
            }

            float halfPeriod = 0.5f / borderPulseSpeed;

            if (borderGlowTop != null)
            {
                borderPulseSeq = DOTween.Sequence();
                borderPulseSeq.Append(borderGlowTop.DOFade(borderColor.a * 0.5f, halfPeriod));
                borderPulseSeq.Append(borderGlowTop.DOFade(borderColor.a, halfPeriod));
                borderPulseSeq.SetLoops(-1);
            }

            // Staggered wave effect on other borders
            if (borderGlowBottom != null)
                borderGlowBottom.DOFade(borderColor.a * 0.5f, halfPeriod)
                    .SetLoops(-1, LoopType.Yoyo).SetDelay(halfPeriod * 0.25f);
            if (borderGlowLeft != null)
                borderGlowLeft.DOFade(borderColor.a * 0.5f, halfPeriod)
                    .SetLoops(-1, LoopType.Yoyo).SetDelay(halfPeriod * 0.5f);
            if (borderGlowRight != null)
                borderGlowRight.DOFade(borderColor.a * 0.5f, halfPeriod)
                    .SetLoops(-1, LoopType.Yoyo).SetDelay(halfPeriod * 0.75f);
        }

        private void StartFloatingStars()
        {
            if (floatingStars == null) return;

            starSequences = new Sequence[floatingStars.Length];

            for (int i = 0; i < floatingStars.Length; i++)
            {
                RectTransform star = floatingStars[i];
                if (star == null) continue;

                star.gameObject.SetActive(true);
                Image img = star.GetComponent<Image>();
                if (img != null) img.color = starColor;

                // Random start position
                star.anchoredPosition = new Vector2(
                    Random.Range(-400f, 400f),
                    Random.Range(-800f, 800f));
                star.localScale = Vector3.one * Random.Range(0.5f, 1.2f);

                float duration = Random.Range(3f, 6f);
                Vector2 startPos = star.anchoredPosition;

                Sequence seq = DOTween.Sequence();
                seq.Append(star.DOAnchorPosY(startPos.y + starFloatSpeed * duration, duration)
                    .SetEase(Ease.Linear));
                seq.Join(star.DOAnchorPosX(
                    startPos.x + Random.Range(-starDriftRange, starDriftRange),
                    duration).SetEase(Ease.InOutSine));
                if (img != null)
                    seq.Join(img.DOFade(0f, duration * 0.3f).SetDelay(duration * 0.7f));
                seq.SetLoops(-1, LoopType.Restart);
                seq.OnStepComplete(() =>
                {
                    star.anchoredPosition = new Vector2(Random.Range(-400f, 400f), -900f);
                    if (img != null) img.color = starColor;
                });

                starSequences[i] = seq;
            }
        }

        private void SetElementsActive(bool active)
        {
            if (backgroundOverlay != null) backgroundOverlay.gameObject.SetActive(active);
            if (borderGlowTop != null) borderGlowTop.gameObject.SetActive(active);
            if (borderGlowBottom != null) borderGlowBottom.gameObject.SetActive(active);
            if (borderGlowLeft != null) borderGlowLeft.gameObject.SetActive(active);
            if (borderGlowRight != null) borderGlowRight.gameObject.SetActive(active);
        }

        private void KillAllTweens()
        {
            borderPulseSeq?.Kill();

            if (borderGlowBottom != null) borderGlowBottom.DOKill();
            if (borderGlowLeft != null) borderGlowLeft.DOKill();
            if (borderGlowRight != null) borderGlowRight.DOKill();

            if (starSequences != null)
            {
                foreach (var seq in starSequences) seq?.Kill();
            }

            if (floatingStars != null)
            {
                foreach (var star in floatingStars)
                {
                    if (star != null)
                    {
                        star.DOKill();
                        star.gameObject.SetActive(false);
                    }
                }
            }
        }
    }
}
