using UnityEngine;
using TMPro;
using DG.Tweening;
using MariamJongle.Core;
using MariamJongle.Data;

namespace MariamJongle.UI
{
    /// <summary>
    /// Displays combo counter with micro-punch every hit, major punch every 5,
    /// 6-tier color progression, enhanced milestone popups, and animated combo loss.
    /// </summary>
    public class ComboUI : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private TextMeshProUGUI comboText;
        [SerializeField] private RectTransform comboRect;
        [SerializeField] private GameObject comboContainer;

        [Header("Milestone Popup")]
        [SerializeField] private TextMeshProUGUI milestoneText;

        [Header("Micro Punch (every hit)")]
        [SerializeField] private float microPunchScale = 0.08f;
        [SerializeField] private float microPunchDuration = 0.1f;

        [Header("Major Punch (every 5 combos)")]
        [SerializeField] private float majorPunchScale = 0.25f;
        [SerializeField] private float majorPunchDuration = 0.2f;

        [Header("Colors")]
        [SerializeField] private Color colorDefault = Color.white;
        [SerializeField] private Color colorCyan = new Color(0f, 0.84f, 0.63f);
        [SerializeField] private Color colorGold = new Color(1f, 0.84f, 0f);
        [SerializeField] private Color colorOrange = new Color(1f, 0.55f, 0f);
        [SerializeField] private Color colorViolet = new Color(0.48f, 0.17f, 0.78f);
        [SerializeField] private Color colorMax = Color.white;

        [Header("Font Config")]
        [SerializeField] private UIFontConfig fontConfig;

        private Sequence milestoneSequence;

        private void Start()
        {
            if (fontConfig != null)
            {
                fontConfig.ApplyComboStyle(comboText);
                fontConfig.ApplyPopupStyle(milestoneText);
            }
        }

        private void OnEnable()
        {
            GameEvents.OnComboChanged += HandleComboChanged;
            GameEvents.OnComboMilestone += HandleMilestone;
            GameEvents.OnComboLost += HandleComboLost;
        }

        private void OnDisable()
        {
            GameEvents.OnComboChanged -= HandleComboChanged;
            GameEvents.OnComboMilestone -= HandleMilestone;
            GameEvents.OnComboLost -= HandleComboLost;

            KillAllTweens();
        }

        private void KillAllTweens()
        {
            milestoneSequence?.Kill();
            if (comboText != null)
            {
                comboText.DOKill();
                comboText.rectTransform.DOKill();
            }
            if (comboRect != null)
                comboRect.DOKill();
            if (milestoneText != null)
            {
                milestoneText.DOKill();
                milestoneText.rectTransform.DOKill();
            }
            if (comboContainer != null)
                comboContainer.transform.DOKill();
        }

        private void HandleComboChanged(int combo)
        {
            if (combo <= 0) return; // OnComboLost handles zero

            // Show container
            if (comboContainer != null)
                comboContainer.SetActive(true);

            // Update text & color
            if (comboText != null)
            {
                comboText.text = $"x{combo}";
                comboText.color = GetComboColor(combo);
            }

            // Punch animation
            if (comboRect != null)
            {
                comboRect.DOKill();
                comboRect.localScale = Vector3.one;

                bool isMajor = combo % 5 == 0;
                float scale = isMajor ? majorPunchScale : microPunchScale;
                float dur = isMajor ? majorPunchDuration : microPunchDuration;
                Ease ease = isMajor ? Ease.OutElastic : Ease.OutBack;

                comboRect.DOPunchScale(Vector3.one * scale, dur, 1, 0.5f)
                    .SetEase(ease).SetUpdate(true);
            }

            // Subtle wobble
            if (comboText != null)
            {
                comboText.rectTransform.DOKill();
                comboText.rectTransform.DOShakeAnchorPos(0.08f, 2f, 8, 90f, false, true)
                    .SetUpdate(true);
            }
        }

        private void HandleComboLost()
        {
            if (comboRect == null || comboContainer == null) return;

            // Animate scale to zero then hide
            comboRect.DOKill();
            comboRect.DOScale(0f, 0.3f).SetEase(Ease.InBack).SetUpdate(true)
                .OnComplete(() =>
                {
                    comboContainer.SetActive(false);
                    comboRect.localScale = Vector3.one; // reset for next combo
                });

            // Flash red screen edge
            GameEvents.FireScreenFlash(new Color(0.9f, 0.15f, 0.15f), 0.15f, 0.2f);
        }

        private void HandleMilestone(int threshold)
        {
            if (milestoneText == null) return;

            string message = threshold switch
            {
                5 => "PLUIE DE CAURIS!",
                10 => "BARRES PLEINES!",
                15 => "RALENTISSEMENT!",
                20 => "MODE FIEVRE!",
                30 => "MODE GRIOT!",
                _ => $"x{threshold}!"
            };

            // Kill previous milestone animation
            milestoneSequence?.Kill();
            milestoneText.DOKill();
            milestoneText.rectTransform.DOKill();

            // Setup
            milestoneText.text = message;
            milestoneText.gameObject.SetActive(true);
            milestoneText.alpha = 1f;
            milestoneText.rectTransform.localScale = Vector3.zero;
            milestoneText.rectTransform.anchoredPosition = Vector2.zero;

            // Sequence: pop in -> hold -> float up + fade out
            milestoneSequence = DOTween.Sequence();
            milestoneSequence.Append(
                milestoneText.rectTransform.DOScale(1.3f, 0.15f).SetEase(Ease.OutBack));
            milestoneSequence.Append(
                milestoneText.rectTransform.DOScale(1f, 0.15f));
            milestoneSequence.AppendInterval(1.0f);
            milestoneSequence.Append(
                milestoneText.DOFade(0f, 0.3f));
            milestoneSequence.Join(
                milestoneText.rectTransform.DOAnchorPosY(40f, 0.3f));
            milestoneSequence.OnComplete(() =>
            {
                milestoneText.gameObject.SetActive(false);
                milestoneText.alpha = 1f;
            });
            milestoneSequence.SetUpdate(true);

            // Shake combo container
            if (comboContainer != null)
            {
                comboContainer.transform.DOKill();
                comboContainer.transform.DOShakePosition(0.2f, 5f, 12, 90f)
                    .SetUpdate(true);
            }
        }

        private Color GetComboColor(int combo)
        {
            if (combo >= 30) return colorMax;
            if (combo >= 20) return colorViolet;
            if (combo >= 15) return colorOrange;
            if (combo >= 10) return colorGold;
            if (combo >= 5) return colorCyan;
            return colorDefault;
        }
    }
}
