using UnityEngine;
using TMPro;
using MariamJongle.Core;
using MariamJongle.Data;

namespace MariamJongle.UI
{
    /// <summary>
    /// Displays current score with punch animation on change.
    /// Includes a fallback level display in the score header area.
    /// </summary>
    public class ScoreUI : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private TextMeshProUGUI scoreText;
        [SerializeField] private RectTransform scoreRect;

        [Header("Level")]
        [SerializeField] private TextMeshProUGUI levelText;

        [Header("Animation")]
        [SerializeField] private float punchScale = 1.2f;
        [SerializeField] private float punchDuration = 0.15f;

        private int displayedScore;
        private float animTimer;
        private bool isAnimating;
        private Vector3 normalScale;

        private void Awake()
        {
            if (scoreRect != null)
                normalScale = scoreRect.localScale;
        }

        private void OnEnable()
        {
            GameEvents.OnScoreChanged += HandleScoreChanged;
            GameEvents.OnLevelLoaded += HandleLevelLoaded;

            // Catch up: level may have loaded before header panel was activated
            if (LevelManager.Instance != null && LevelManager.Instance.CurrentLevel != null)
                HandleLevelLoaded(LevelManager.Instance.CurrentLevel);
        }

        private void OnDisable()
        {
            GameEvents.OnScoreChanged -= HandleScoreChanged;
            GameEvents.OnLevelLoaded -= HandleLevelLoaded;
        }

        private void Update()
        {
            if (!isAnimating) return;

            animTimer += Time.deltaTime;
            float t = animTimer / punchDuration;

            if (t >= 1f)
            {
                if (scoreRect != null) scoreRect.localScale = normalScale;
                isAnimating = false;
                return;
            }

            // Punch up then back to normal
            float scale = Mathf.Lerp(punchScale, 1f, t);
            if (scoreRect != null)
                scoreRect.localScale = normalScale * scale;
        }

        private void HandleScoreChanged(int score)
        {
            displayedScore = score;
            if (scoreText != null)
            {
                scoreText.text = $"SCORE: {score:N0}";
            }

            // Trigger punch animation
            animTimer = 0f;
            isAnimating = true;
        }

        private void HandleLevelLoaded(LevelData level)
        {
            if (levelText != null)
                levelText.text = $"NIVEAU {level.levelId}";
        }
    }
}
