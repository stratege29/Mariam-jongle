using UnityEngine;
using TMPro;
using MariamJongle.Core;

namespace MariamJongle.UI
{
    /// <summary>
    /// Displays current score with punch animation on change.
    /// </summary>
    public class ScoreUI : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private TextMeshProUGUI scoreText;
        [SerializeField] private RectTransform scoreRect;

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
        }

        private void OnDisable()
        {
            GameEvents.OnScoreChanged -= HandleScoreChanged;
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
    }
}
