using UnityEngine;
using TMPro;
using DG.Tweening;
using MariamJongle.Core;
using MariamJongle.Data;

namespace MariamJongle.UI
{
    /// <summary>
    /// Displays current score with rolling counter, punch animation,
    /// gold flash on big gains, and shake on huge gains.
    /// </summary>
    public class ScoreUI : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private TextMeshProUGUI scoreText;
        [SerializeField] private RectTransform scoreRect;

        [Header("Level")]
        [SerializeField] private TextMeshProUGUI levelText;

        [Header("Rolling Counter")]
        [SerializeField] private float rollDuration = 0.4f;
        [SerializeField] private Ease rollEase = Ease.OutQuad;

        [Header("Punch Animation")]
        [SerializeField] private float punchScale = 0.15f;
        [SerializeField] private float punchDuration = 0.2f;

        [Header("Thresholds")]
        [SerializeField] private int goldFlashThreshold = 100;
        [SerializeField] private int shakeThreshold = 500;

        [Header("Font Config")]
        [SerializeField] private UIFontConfig fontConfig;

        private static readonly Color GoldColor = new Color(1f, 0.84f, 0f);

        private int displayedScore;
        private int previousScore;
        private Tweener rollTween;

        private void Start()
        {
            if (fontConfig != null)
            {
                fontConfig.ApplyScoreStyle(scoreText);
                fontConfig.ApplyLabelStyle(levelText);
            }
        }

        private void OnEnable()
        {
            GameEvents.OnScoreChanged += HandleScoreChanged;
            GameEvents.OnLevelLoaded += HandleLevelLoaded;

            if (LevelManager.Instance != null && LevelManager.Instance.CurrentLevel != null)
                HandleLevelLoaded(LevelManager.Instance.CurrentLevel);
        }

        private void OnDisable()
        {
            GameEvents.OnScoreChanged -= HandleScoreChanged;
            GameEvents.OnLevelLoaded -= HandleLevelLoaded;

            // Kill any active tweens on this UI
            rollTween?.Kill();
            if (scoreText != null)
            {
                scoreText.DOKill();
                scoreText.rectTransform.DOKill();
            }
            if (scoreRect != null)
                scoreRect.DOKill();
        }

        private void HandleScoreChanged(int newScore)
        {
            int gain = newScore - previousScore;
            previousScore = newScore;

            // 1. Rolling counter
            rollTween?.Kill();
            rollTween = DOTween.To(
                () => displayedScore,
                x =>
                {
                    displayedScore = x;
                    if (scoreText != null)
                        scoreText.text = displayedScore.ToString("N0");
                },
                newScore,
                rollDuration
            ).SetEase(rollEase).SetUpdate(true);

            // 2. Punch scale
            if (scoreRect != null)
            {
                scoreRect.DOKill();
                scoreRect.localScale = Vector3.one;
                scoreRect.DOPunchScale(Vector3.one * punchScale, punchDuration, 1, 0.5f)
                    .SetUpdate(true);
            }

            // 3. Gold flash on big gain
            if (gain >= goldFlashThreshold && scoreText != null)
            {
                scoreText.DOKill();
                scoreText.color = GoldColor;
                scoreText.DOColor(Color.white, 0.15f).SetUpdate(true);
            }

            // 4. Shake on huge gain
            if (gain >= shakeThreshold && scoreText != null)
            {
                scoreText.rectTransform.DOShakeAnchorPos(0.15f, 3f, 10, 90f, false, true)
                    .SetUpdate(true);
            }
        }

        private void HandleLevelLoaded(LevelData level)
        {
            if (levelText != null)
                levelText.text = $"NIVEAU {level.levelId}";

            // Reset rolling counter for new level
            displayedScore = 0;
            previousScore = 0;
            if (scoreText != null)
                scoreText.text = "0";
        }
    }
}
