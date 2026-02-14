using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using MariamJongle.Core;

namespace MariamJongle.UI
{
    /// <summary>
    /// Griot mode mystical overlay (combo 30+).
    /// Purple atmosphere with gold inner glow, floating African motifs (losanges/triangles),
    /// half-beat pulse. Stacks on top of FeverOverlayUI.
    /// </summary>
    public class GriotOverlayUI : MonoBehaviour
    {
        [Header("Overlay Elements")]
        [SerializeField] private Image mysticalOverlay;
        [SerializeField] private Image innerGlow;
        [SerializeField] private CanvasGroup canvasGroup;

        [Header("Pattern Particles")]
        [SerializeField] private RectTransform[] motifs;
        [SerializeField] private float motifFloatSpeed = 20f;
        [SerializeField] private float motifRotateSpeed = 30f;

        [Header("Colors")]
        [SerializeField] private Color overlayColor = new Color(0.48f, 0.17f, 0.78f, 0.06f);
        [SerializeField] private Color glowColor = new Color(1f, 0.84f, 0f, 0.12f);
        [SerializeField] private Color motifColorA = new Color(0.48f, 0.17f, 0.78f, 0.2f);
        [SerializeField] private Color motifColorB = new Color(1f, 0.84f, 0f, 0.2f);

        [Header("Animation")]
        [SerializeField] private float activateDuration = 0.8f;
        [SerializeField] private float deactivateDuration = 0.5f;

        private bool isActive;
        private Sequence[] motifSequences;

        private void OnEnable()
        {
            GameEvents.OnComboMilestone += HandleComboMilestone;
            GameEvents.OnComboLost += HandleComboLost;
            GameEvents.OnBeat += HandleBeat;

            if (canvasGroup != null) canvasGroup.alpha = 0f;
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
            if (threshold >= 30 && !isActive)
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

            // Slow, ceremonial fade in
            if (canvasGroup != null)
            {
                canvasGroup.DOKill();
                canvasGroup.DOFade(1f, activateDuration).SetEase(Ease.OutQuad);
            }

            if (mysticalOverlay != null)
            {
                mysticalOverlay.gameObject.SetActive(true);
                mysticalOverlay.color = overlayColor;
            }

            if (innerGlow != null)
            {
                innerGlow.gameObject.SetActive(true);
                innerGlow.color = glowColor;
                innerGlow.DOKill();
                innerGlow.DOFade(glowColor.a * 1.5f, 1f)
                    .SetLoops(-1, LoopType.Yoyo).SetEase(Ease.InOutSine);
            }

            StartMotifs();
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
                        if (mysticalOverlay != null) mysticalOverlay.gameObject.SetActive(false);
                        if (innerGlow != null)
                        {
                            innerGlow.DOKill();
                            innerGlow.gameObject.SetActive(false);
                        }
                        KillAllTweens();
                    });
            }
        }

        private void HandleBeat()
        {
            if (!isActive || mysticalOverlay == null) return;

            // Half-beat pulse (slower, more ceremonious than Fever)
            mysticalOverlay.DOKill();
            mysticalOverlay.DOFade(overlayColor.a * 1.5f, 0.1f)
                .OnComplete(() => mysticalOverlay.DOFade(overlayColor.a, 0.3f));
        }

        private void StartMotifs()
        {
            if (motifs == null) return;
            motifSequences = new Sequence[motifs.Length];

            for (int i = 0; i < motifs.Length; i++)
            {
                RectTransform motif = motifs[i];
                if (motif == null) continue;

                motif.gameObject.SetActive(true);
                Image img = motif.GetComponent<Image>();

                // Alternate violet/gold
                Color color = i % 2 == 0 ? motifColorA : motifColorB;
                if (img != null) img.color = color;

                // Random start position
                motif.anchoredPosition = new Vector2(
                    Random.Range(-450f, 450f),
                    Random.Range(-900f, 900f));
                motif.localScale = Vector3.one * Random.Range(0.4f, 1f);

                // Slow float + rotation
                float duration = Random.Range(5f, 10f);
                Vector2 startPos = motif.anchoredPosition;

                Sequence seq = DOTween.Sequence();
                seq.Append(motif.DOAnchorPosY(
                    startPos.y + motifFloatSpeed * duration,
                    duration).SetEase(Ease.Linear));
                seq.Join(motif.DORotate(
                    new Vector3(0, 0, motifRotateSpeed * duration),
                    duration, RotateMode.FastBeyond360));
                if (img != null)
                    seq.Join(img.DOFade(0f, duration * 0.2f).SetDelay(duration * 0.8f));
                seq.SetLoops(-1, LoopType.Restart);

                motifSequences[i] = seq;
            }
        }

        private void KillAllTweens()
        {
            if (motifSequences != null)
            {
                foreach (var seq in motifSequences) seq?.Kill();
            }
            if (motifs != null)
            {
                foreach (var motif in motifs)
                {
                    if (motif != null)
                    {
                        motif.DOKill();
                        motif.gameObject.SetActive(false);
                    }
                }
            }
        }
    }
}
