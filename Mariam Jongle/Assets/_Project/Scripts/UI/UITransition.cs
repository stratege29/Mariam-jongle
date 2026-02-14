using UnityEngine;
using DG.Tweening;

namespace MariamJongle.UI
{
    /// <summary>
    /// Static utility for fluid panel transitions.
    /// Manages SetActive automatically (active before anim in, deactivate after anim out).
    /// All animations run in unscaled time (work during pause).
    /// </summary>
    public static class UITransition
    {
        // ==================== SHOW TRANSITIONS ====================

        public static Tweener FadeIn(CanvasGroup cg, float duration = 0.25f,
            Ease ease = Ease.OutQuad, float delay = 0f)
        {
            if (cg == null) return null;
            cg.gameObject.SetActive(true);
            cg.alpha = 0f;
            return cg.DOFade(1f, duration).SetEase(ease).SetDelay(delay)
                .SetUpdate(true);
        }

        public static Tweener FadeOut(CanvasGroup cg, float duration = 0.2f,
            Ease ease = Ease.InQuad, float delay = 0f)
        {
            if (cg == null) return null;
            return cg.DOFade(0f, duration).SetEase(ease).SetDelay(delay)
                .SetUpdate(true)
                .OnComplete(() => cg.gameObject.SetActive(false));
        }

        public static Tweener SlideFromBottom(RectTransform rt, float duration = 0.3f,
            Ease ease = Ease.OutBack, float delay = 0f)
        {
            if (rt == null) return null;
            rt.gameObject.SetActive(true);
            float targetY = rt.anchoredPosition.y;
            rt.anchoredPosition = new Vector2(rt.anchoredPosition.x, targetY - 400f);
            return rt.DOAnchorPosY(targetY, duration).SetEase(ease).SetDelay(delay)
                .SetUpdate(true);
        }

        public static Tweener SlideFromTop(RectTransform rt, float duration = 0.3f,
            Ease ease = Ease.OutBack, float delay = 0f)
        {
            if (rt == null) return null;
            rt.gameObject.SetActive(true);
            float targetY = rt.anchoredPosition.y;
            rt.anchoredPosition = new Vector2(rt.anchoredPosition.x, targetY + 400f);
            return rt.DOAnchorPosY(targetY, duration).SetEase(ease).SetDelay(delay)
                .SetUpdate(true);
        }

        public static Tweener SlideFromLeft(RectTransform rt, float duration = 0.3f,
            Ease ease = Ease.OutQuad, float delay = 0f)
        {
            if (rt == null) return null;
            rt.gameObject.SetActive(true);
            float targetX = rt.anchoredPosition.x;
            rt.anchoredPosition = new Vector2(targetX - 600f, rt.anchoredPosition.y);
            return rt.DOAnchorPosX(targetX, duration).SetEase(ease).SetDelay(delay)
                .SetUpdate(true);
        }

        public static Tweener SlideFromRight(RectTransform rt, float duration = 0.3f,
            Ease ease = Ease.OutQuad, float delay = 0f)
        {
            if (rt == null) return null;
            rt.gameObject.SetActive(true);
            float targetX = rt.anchoredPosition.x;
            rt.anchoredPosition = new Vector2(targetX + 600f, rt.anchoredPosition.y);
            return rt.DOAnchorPosX(targetX, duration).SetEase(ease).SetDelay(delay)
                .SetUpdate(true);
        }

        public static Tweener ScaleIn(RectTransform rt, float duration = 0.3f,
            Ease ease = Ease.OutBack, float delay = 0f)
        {
            if (rt == null) return null;
            rt.gameObject.SetActive(true);
            rt.localScale = Vector3.zero;
            return rt.DOScale(1f, duration).SetEase(ease).SetDelay(delay)
                .SetUpdate(true);
        }

        // ==================== HIDE TRANSITIONS ====================

        public static Tweener SlideOutBottom(RectTransform rt, float duration = 0.25f,
            Ease ease = Ease.InBack, float delay = 0f)
        {
            if (rt == null) return null;
            return rt.DOAnchorPosY(rt.anchoredPosition.y - 400f, duration)
                .SetEase(ease).SetDelay(delay).SetUpdate(true)
                .OnComplete(() => rt.gameObject.SetActive(false));
        }

        public static Tweener ScaleOut(RectTransform rt, float duration = 0.2f,
            Ease ease = Ease.InBack, float delay = 0f)
        {
            if (rt == null) return null;
            return rt.DOScale(0f, duration).SetEase(ease).SetDelay(delay)
                .SetUpdate(true)
                .OnComplete(() =>
                {
                    rt.gameObject.SetActive(false);
                    rt.localScale = Vector3.one; // reset for next show
                });
        }

        // ==================== COMBINED ====================

        /// <summary>
        /// Fade overlay + scale panel (common pattern for popups/modals).
        /// </summary>
        public static Sequence ShowModal(CanvasGroup overlayCg, RectTransform panelRt,
            float fadeDuration = 0.25f, float scaleDuration = 0.3f)
        {
            Sequence seq = DOTween.Sequence();
            if (overlayCg != null)
            {
                overlayCg.gameObject.SetActive(true);
                overlayCg.alpha = 0f;
                seq.Append(overlayCg.DOFade(1f, fadeDuration).SetEase(Ease.OutQuad));
            }
            if (panelRt != null)
            {
                panelRt.gameObject.SetActive(true);
                panelRt.localScale = Vector3.zero;
                seq.Join(panelRt.DOScale(1f, scaleDuration).SetEase(Ease.OutBack).SetDelay(0.05f));
            }
            seq.SetUpdate(true);
            return seq;
        }

        /// <summary>
        /// Hide modal (scale out panel + fade overlay).
        /// </summary>
        public static Sequence HideModal(CanvasGroup overlayCg, RectTransform panelRt,
            float fadeDuration = 0.2f, float scaleDuration = 0.2f)
        {
            Sequence seq = DOTween.Sequence();
            if (panelRt != null)
            {
                seq.Append(panelRt.DOScale(0f, scaleDuration).SetEase(Ease.InBack));
                seq.AppendCallback(() =>
                {
                    panelRt.gameObject.SetActive(false);
                    panelRt.localScale = Vector3.one;
                });
            }
            if (overlayCg != null)
            {
                seq.Join(overlayCg.DOFade(0f, fadeDuration).SetEase(Ease.InQuad));
                seq.AppendCallback(() => overlayCg.gameObject.SetActive(false));
            }
            seq.SetUpdate(true);
            return seq;
        }
    }
}
