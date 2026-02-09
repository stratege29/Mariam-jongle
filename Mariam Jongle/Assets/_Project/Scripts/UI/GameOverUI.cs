using UnityEngine;
using TMPro;
using MariamJongle.Core;
using MariamJongle.Data;
using MariamJongle.Gameplay;

namespace MariamJongle.UI
{
    /// <summary>
    /// Game Over panel: shows final score, best score, combo, and action buttons.
    /// </summary>
    public class GameOverUI : MonoBehaviour
    {
        [Header("Score Display")]
        [SerializeField] private TextMeshProUGUI finalScoreText;
        [SerializeField] private TextMeshProUGUI bestScoreText;
        [SerializeField] private TextMeshProUGUI maxComboText;
        [SerializeField] private TextMeshProUGUI gameTimeText;

        [Header("New Best")]
        [SerializeField] private GameObject newBestIndicator;

        [Header("Buttons")]
        [SerializeField] private UnityEngine.UI.Button restartButton;
        [SerializeField] private UnityEngine.UI.Button menuButton;
        [SerializeField] private UnityEngine.UI.Button watchAdButton;

        [Header("Animation")]
        [SerializeField] private CanvasGroup panelCanvasGroup;
        [SerializeField] private float fadeInDuration = 0.5f;
        [SerializeField] private float showDelay = 1f;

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
        }

        private void HandleGameOver()
        {
            StartCoroutine(ShowWithDelay());
        }

        private System.Collections.IEnumerator ShowWithDelay()
        {
            // Wait for fail animation to play
            yield return new WaitForSeconds(showDelay);

            gameObject.SetActive(true);
            UpdateScoreDisplay();

            // Fade in
            if (panelCanvasGroup != null)
            {
                panelCanvasGroup.alpha = 0f;
                float elapsed = 0f;

                while (elapsed < fadeInDuration)
                {
                    elapsed += Time.deltaTime;
                    panelCanvasGroup.alpha = elapsed / fadeInDuration;
                    yield return null;
                }

                panelCanvasGroup.alpha = 1f;
            }
        }

        private void UpdateScoreDisplay()
        {
            int currentScore = ScoreSystem.Instance != null ? ScoreSystem.Instance.CurrentScore : 0;
            int bestScore = PlayerPrefs.GetInt("HighScore", 0);
            int maxCombo = ComboSystem.Instance != null ? ComboSystem.Instance.MaxCombo : 0;
            float gameTime = GameManager.Instance != null ? GameManager.Instance.GameTime : 0f;

            if (finalScoreText != null)
                finalScoreText.text = $"{currentScore:N0}";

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

            if (newBestIndicator != null)
                newBestIndicator.SetActive(currentScore >= bestScore && currentScore > 0);
        }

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
            gameObject.SetActive(false);
            if (GameManager.Instance != null)
                GameManager.Instance.RestartGame();
        }

        private void OnMenuClicked()
        {
            gameObject.SetActive(false);
            if (GameManager.Instance != null)
                GameManager.Instance.GoToMainMenu();
        }

        private void OnWatchAdClicked()
        {
            // TODO: Connect to AdManager.ShowRewarded() when ads are integrated
            PlayerProgress.AddLive();
            gameObject.SetActive(false);

            if (GameManager.Instance != null)
                GameManager.Instance.RestartGame();
        }

        private void OnDestroy()
        {
            if (restartButton != null)
                restartButton.onClick.RemoveListener(OnRestartClicked);
            if (menuButton != null)
                menuButton.onClick.RemoveListener(OnMenuClicked);
            if (watchAdButton != null)
                watchAdButton.onClick.RemoveListener(OnWatchAdClicked);
        }
    }
}
