using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

namespace MariamJongle.UI
{
    public class StarProgressUI : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Image starIcon;
        [SerializeField] private Image glowEffect;

        [Header("Colors")]
        [SerializeField] private Color lockedColor = new Color(0.3f, 0.3f, 0.3f, 0.4f);
        [SerializeField] private Color unlockedColor = new Color(1f, 0.84f, 0f, 1f);
        [SerializeField] private Color glowColor = new Color(1f, 0.95f, 0.6f, 0.5f);

        [Header("Animation")]
        [SerializeField] private float unlockPunchScale = 1.4f;
        [SerializeField] private float unlockDuration = 0.35f;
        [SerializeField] private float approachPulseSpeed = 2f;

        private bool isUnlocked;
        private Tweener pulseTween;

        public void ResetState()
        {
            isUnlocked = false;
            pulseTween?.Kill();
            transform.DOKill();

            if (starIcon != null)
                starIcon.color = lockedColor;

            transform.localScale = Vector3.one * 0.8f;

            if (glowEffect != null)
            {
                glowEffect.DOKill();
                glowEffect.color = new Color(glowColor.r, glowColor.g, glowColor.b, 0f);
            }
        }

        public void StartApproaching()
        {
            if (isUnlocked) return;

            pulseTween?.Kill();
            transform.localScale = Vector3.one * 0.9f;
            pulseTween = transform.DOScale(1f, 0.3f / approachPulseSpeed)
                .SetLoops(-1, LoopType.Yoyo)
                .SetEase(Ease.InOutSine);

            if (starIcon != null)
                starIcon.DOColor(new Color(0.5f, 0.5f, 0.5f, 0.6f), 0.2f);
        }

        public void Unlock()
        {
            if (isUnlocked) return;
            isUnlocked = true;

            pulseTween?.Kill();
            transform.DOKill();

            Sequence seq = DOTween.Sequence();

            // Scale punch: 0.8 → unlockPunchScale → 1.0
            seq.Append(transform.DOScale(unlockPunchScale, unlockDuration * 0.4f)
                .SetEase(Ease.OutBack));
            seq.Append(transform.DOScale(1f, unlockDuration * 0.6f)
                .SetEase(Ease.OutBounce));

            // Color: locked → gold
            if (starIcon != null)
                seq.Join(starIcon.DOColor(unlockedColor, unlockDuration * 0.3f));

            // Glow flash
            if (glowEffect != null)
            {
                glowEffect.color = new Color(glowColor.r, glowColor.g, glowColor.b, 0f);
                seq.Join(glowEffect.DOFade(glowColor.a, unlockDuration * 0.3f));
                seq.Append(glowEffect.DOFade(0f, 0.5f));
            }

            // Rotation wiggle
            seq.Join(transform.DORotate(new Vector3(0, 0, 10f), unlockDuration * 0.2f)
                .SetLoops(4, LoopType.Yoyo)
                .SetEase(Ease.InOutSine));
        }
    }
}
