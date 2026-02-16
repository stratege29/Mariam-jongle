using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using MariamJongle.Core;
using MariamJongle.Data;

namespace MariamJongle.UI
{
    /// <summary>
    /// Displays a brief level introduction overlay:
    /// level number, neighborhood name, and objective icon.
    /// Plays a 2-second animation then signals GameManager to start.
    /// </summary>
    public class LevelIntroUI : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private RectTransform containerRect;

        [Header("Text")]
        [SerializeField] private TMPro.TextMeshProUGUI levelNumberText;
        [SerializeField] private TMPro.TextMeshProUGUI locationNameText;
        [SerializeField] private TMPro.TextMeshProUGUI descriptionText;
        [SerializeField] private TMPro.TextMeshProUGUI objectiveLabel;

        [Header("Icons")]
        [SerializeField] private Image objectiveIcon;
        [SerializeField] private Sprite scoreIcon;
        [SerializeField] private Sprite survivalIcon;
        [SerializeField] private Sprite comboIcon;
        [SerializeField] private Sprite memberIcon;
        [SerializeField] private Sprite perfectIcon;
        [SerializeField] private Sprite bossIcon;

        [Header("Timing")]
        [SerializeField] private float fadeInTime = 0.3f;
        [SerializeField] private float holdTime = 1.5f;
        [SerializeField] private float fadeOutTime = 0.5f;

        private Vector2 originalPos;

        private void OnEnable()
        {
            GameEvents.OnLevelLoaded += HandleLevelLoaded;
        }

        private void OnDisable()
        {
            GameEvents.OnLevelLoaded -= HandleLevelLoaded;
        }

        private void HandleLevelLoaded(LevelData level)
        {
            if (level == null) return;

            if (levelNumberText != null) levelNumberText.text = level.levelId;
            if (locationNameText != null)
            {
                locationNameText.text = level.locationName.ToUpper();
                locationNameText.color = level.accentColor;
            }
            if (descriptionText != null) descriptionText.text = level.description;

            SetObjectiveDisplay(level);
            PlayIntroSequence();
        }

        private void SetObjectiveDisplay(LevelData level)
        {
            Sprite icon = level.levelType switch
            {
                LevelType.Score      => scoreIcon,
                LevelType.Survival   => survivalIcon,
                LevelType.Combo      => comboIcon,
                LevelType.Member     => memberIcon,
                LevelType.Constraint => perfectIcon,
                LevelType.Boss       => bossIcon,
                _                    => scoreIcon
            };

            if (objectiveIcon != null) objectiveIcon.sprite = icon;

            if (objectiveLabel != null)
            {
                if (level.objective != null)
                {
                    objectiveLabel.text = level.objective.GetObjectiveText();
                }
                else
                {
                    objectiveLabel.text = level.levelType switch
                    {
                        LevelType.Score    => $"Score: {level.targetScore}",
                        LevelType.Survival => $"Survie: {level.targetTime}s",
                        LevelType.Combo    => $"Etoiles: {level.targetStars}",
                        LevelType.Member   => $"Focus: {level.targetMember}",
                        LevelType.Boss     => "BOSS",
                        _                  => ""
                    };
                }
            }
        }

        private void PlayIntroSequence()
        {
            if (canvasGroup == null || containerRect == null) return;

            canvasGroup.alpha = 0f;
            canvasGroup.gameObject.SetActive(true);

            if (originalPos == Vector2.zero)
                originalPos = containerRect.anchoredPosition;

            containerRect.anchoredPosition = originalPos + Vector2.left * 400f;

            Sequence seq = DOTween.Sequence();

            seq.Append(canvasGroup.DOFade(1f, fadeInTime));
            seq.Join(containerRect.DOAnchorPos(originalPos, fadeInTime).SetEase(Ease.OutCubic));
            seq.AppendInterval(holdTime);
            seq.Append(canvasGroup.DOFade(0f, fadeOutTime));

            seq.OnComplete(() =>
            {
                canvasGroup.gameObject.SetActive(false);
                GameEvents.FireLevelIntroComplete();
            });
        }
    }
}
