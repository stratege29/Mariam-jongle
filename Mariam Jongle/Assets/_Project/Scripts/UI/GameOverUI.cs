using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;
using MariamJongle.Core;
using MariamJongle.Data;
using MariamJongle.Gameplay;

namespace MariamJongle.UI
{
    /// <summary>
    /// Game Over panel with cinematic DOTween sequence:
    /// dark red overlay → "GAME OVER" slam → score roll → stats stagger → buttons slide.
    /// </summary>
    public class GameOverUI : MonoBehaviour
    {
        [Header("Title")]
        [SerializeField] private TextMeshProUGUI gameOverTitle;

        [Header("Score Display")]
        [SerializeField] private TextMeshProUGUI finalScoreText;
        [SerializeField] private TextMeshProUGUI bestScoreText;
        [SerializeField] private TextMeshProUGUI maxComboText;
        [SerializeField] private TextMeshProUGUI gameTimeText;

        [Header("New Best")]
        [SerializeField] private GameObject newBestIndicator;

        [Header("Buttons")]
        [SerializeField] private Button restartButton;
        [SerializeField] private Button menuButton;
        [SerializeField] private Button watchAdButton;
        [SerializeField] private RectTransform buttonsPanel;

        [Header("Animation")]
        [SerializeField] private CanvasGroup panelCanvasGroup;
        [SerializeField] private Image overlayBackground;
        [SerializeField] private Color overlayColor = new Color(0.3f, 0f, 0f, 0.8f);
        [SerializeField] private float showDelay = 1f;

        [Header("Font Config")]
        [SerializeField] private UIFontConfig fontConfig;

        private Sequence gameOverSequence;
        private float buttonsTargetY;
        private bool targetsCached;

        private void OnEnable()
        {
            GameEvents.OnGameOver += HandleGameOver;
        }

        private void OnDisable()
        {
            GameEvents.OnGameOver -= HandleGameOver;
        }

        private void Start()
        {
            SetupButtons();
            CacheTargetPositions();

            if (fontConfig != null)
            {
                fontConfig.ApplyScoreStyle(finalScoreText);
                fontConfig.ApplyLabelStyle(bestScoreText);
                fontConfig.ApplyLabelStyle(maxComboText);
                fontConfig.ApplyLabelStyle(gameTimeText);
            }
        }

        private void CacheTargetPositions()
        {
            if (targetsCached) return;
            if (buttonsPanel != null)
                buttonsTargetY = buttonsPanel.anchoredPosition.y;
            targetsCached = true;
        }

        private void HandleGameOver()
        {
            CacheTargetPositions();
            // Wait for fail animation, then play sequence
            DOVirtual.DelayedCall(showDelay, PlayGameOverSequence, false)
                .SetUpdate(true);
        }

        private void PlayGameOverSequence()
        {
            gameObject.SetActive(true);
            gameOverSequence?.Kill();

            int currentScore = ScoreSystem.Instance != null ? ScoreSystem.Instance.CurrentScore : 0;
            int bestScore = PlayerPrefs.GetInt("HighScore", 0);
            int maxCombo = ComboSystem.Instance != null ? ComboSystem.Instance.MaxCombo : 0;
            float gameTime = GameManager.Instance != null ? GameManager.Instance.GameTime : 0f;
            bool isNewRecord = currentScore >= bestScore && currentScore > 0;

            // Prepare stat texts
            if (bestScoreText != null)
                bestScoreText.text = $"MEILLEUR: {bestScore:N0}";
            if (maxComboText != null)
                maxComboText.text = $"MAX COMBO: x{maxCombo}";
            if (gameTimeText != null)
            {
                int minutes = Mathf.FloorToInt(gameTime / 60f);
                int seconds = Mathf.FloorToInt(gameTime % 60f);
                gameTimeText.text = $"TEMPS: {minutes:00}:{seconds:00}";
            }

            // Reset visual state
            if (panelCanvasGroup != null) panelCanvasGroup.alpha = 1f;
            if (newBestIndicator != null) newBestIndicator.SetActive(false);

            gameOverSequence = DOTween.Sequence();
            gameOverSequence.SetUpdate(true);

            // 0.0s: Dark red overlay fade in
            if (overlayBackground != null)
            {
                overlayBackground.color = new Color(overlayColor.r, overlayColor.g, overlayColor.b, 0f);
                gameOverSequence.Append(overlayBackground.DOFade(overlayColor.a, 0.3f));
            }

            // 0.3s: "GAME OVER" slam from top (scale 2→1, OutBounce)
            if (gameOverTitle != null)
            {
                gameOverTitle.transform.localScale = Vector3.one * 2f;
                gameOverTitle.alpha = 0f;
                gameOverSequence.Append(gameOverTitle.DOFade(1f, 0.1f));
                gameOverSequence.Join(gameOverTitle.transform.DOScale(1f, 0.3f)
                    .SetEase(Ease.OutBounce));
            }

            // 0.6s: Score roll
            if (finalScoreText != null)
            {
                int displayScore = 0;
                finalScoreText.text = "0";
                finalScoreText.alpha = 0f;
                gameOverSequence.Append(finalScoreText.DOFade(1f, 0.1f));
                gameOverSequence.Append(DOTween.To(
                    () => displayScore,
                    x =>
                    {
                        displayScore = x;
                        finalScoreText.text = displayScore.ToString("N0");
                    },
                    currentScore,
                    0.5f
                ).SetEase(Ease.OutQuad));
            }

            // 0.8s: Stats stagger fade
            TMP_Text[] stats = { bestScoreText, maxComboText, gameTimeText };
            for (int i = 0; i < stats.Length; i++)
            {
                if (stats[i] == null) continue;
                stats[i].alpha = 0f;
                gameOverSequence.Insert(0.8f + i * 0.15f, stats[i].DOFade(1f, 0.2f));
            }

            // 1.3s: New record
            if (isNewRecord && newBestIndicator != null)
            {
                newBestIndicator.SetActive(true);
                newBestIndicator.transform.localScale = Vector3.zero;
                gameOverSequence.Insert(1.3f, newBestIndicator.transform
                    .DOScale(1f, 0.25f).SetEase(Ease.OutBack));
            }

            // 1.5s: Buttons slide from bottom
            if (buttonsPanel != null)
            {
                buttonsPanel.anchoredPosition = new Vector2(
                    buttonsPanel.anchoredPosition.x, buttonsTargetY - 200f);
                buttonsPanel.gameObject.SetActive(true);
                gameOverSequence.Insert(1.5f, buttonsPanel
                    .DOAnchorPosY(buttonsTargetY, 0.3f).SetEase(Ease.OutBack));
            }
        }

        // --- Button Setup ---

        private void SetupButtons()
        {
            if (restartButton != null)
                restartButton.onClick.AddListener(OnRestartClicked);
            if (menuButton != null)
                menuButton.onClick.AddListener(OnMenuClicked);
            if (watchAdButton != null)
                watchAdButton.onClick.AddListener(OnWatchAdClicked);
        }

        private void OnRestartClicked()
        {
            gameOverSequence?.Kill();
            gameObject.SetActive(false);
            if (GameManager.Instance != null)
                GameManager.Instance.RestartGame();
        }

        private void OnMenuClicked()
        {
            gameOverSequence?.Kill();
            gameObject.SetActive(false);
            if (GameManager.Instance != null)
                GameManager.Instance.GoToMainMenu();
        }

        private void OnWatchAdClicked()
        {
            gameOverSequence?.Kill();
            PlayerProgress.AddLive();
            gameObject.SetActive(false);
            if (GameManager.Instance != null)
                GameManager.Instance.RestartGame();
        }

        private void OnDestroy()
        {
            gameOverSequence?.Kill();
            if (restartButton != null)
                restartButton.onClick.RemoveListener(OnRestartClicked);
            if (menuButton != null)
                menuButton.onClick.RemoveListener(OnMenuClicked);
            if (watchAdButton != null)
                watchAdButton.onClick.RemoveListener(OnWatchAdClicked);
        }
    }
}
