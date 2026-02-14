using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;
using MariamJongle.Core;
using MariamJongle.Data;

namespace MariamJongle.UI
{
    /// <summary>
    /// Level complete result screen with cinematic DOTween sequence:
    /// overlay fade → title slide → score roll → star reveals → confetti → buttons.
    /// Tap to skip (x3 speed) after 1.5s.
    /// </summary>
    public class ResultUI : MonoBehaviour
    {
        [Header("Stars")]
        [SerializeField] private Image star1;
        [SerializeField] private Image star2;
        [SerializeField] private Image star3;
        [SerializeField] private Color starEmptyColor = new Color(0.3f, 0.3f, 0.3f, 0.5f);
        [SerializeField] private Color starFullColor = new Color(1f, 0.84f, 0f);
        [SerializeField] private float minStarSize = 80f;

        [Header("Star Outline")]
        [SerializeField] private Color starOutlineColor = new Color(0.6f, 0.4f, 0f, 1f);
        [SerializeField] private float starOutlineWidth = 2f;

        [Header("Level Info")]
        [SerializeField] private TextMeshProUGUI levelNameText;

        [Header("Score")]
        [SerializeField] private TextMeshProUGUI scoreLabel;
        [SerializeField] private TextMeshProUGUI scoreText;
        [SerializeField] private TextMeshProUGUI caurisEarnedText;
        [SerializeField] private GameObject newRecordIndicator;

        [Header("Buttons")]
        [SerializeField] private Button nextLevelButton;
        [SerializeField] private Button replayButton;
        [SerializeField] private Button worldMapButton;
        [SerializeField] private RectTransform buttonsPanel;

        [Header("Button Labels (optional, auto-detected from children)")]
        [SerializeField] private TextMeshProUGUI nextLevelButtonText;
        [SerializeField] private TextMeshProUGUI replayButtonText;
        [SerializeField] private TextMeshProUGUI worldMapButtonText;

        [Header("Overlay & Panel")]
        [SerializeField] private Image overlayBackground;
        [SerializeField] private CanvasGroup panelCanvasGroup;
        [SerializeField] private Color overlayColor = new Color(0f, 0f, 0f, 0.7f);

        [Header("Celebration")]
        [SerializeField] private ConfettiSystem confetti;

        [Header("Animation Timing")]
        [SerializeField] private float overlayFadeDuration = 0.3f;
        [SerializeField] private float titleSlideDuration = 0.4f;
        [SerializeField] private float scoreRollDuration = 0.8f;
        [SerializeField] private float starDelay = 0.3f;
        [SerializeField] private float starAnimDuration = 0.25f;
        [SerializeField] private float buttonsSlideDuration = 0.3f;
        [SerializeField] private float skipDelay = 1.5f;
        [SerializeField] private float buttonMinWidth = 280f;

        [Header("Font Config")]
        [SerializeField] private UIFontConfig fontConfig;

        private Image[] stars;
        private Sequence resultSequence;
        private bool canSkip;

        // Cache title target position for slide animation
        private float titleTargetY;
        private float buttonsTargetY;
        private bool targetsCached;

        private void Awake()
        {
            stars = new[] { star1, star2, star3 };
        }

        private void OnEnable()
        {
            GameEvents.OnLevelCompleted += HandleLevelCompleted;
        }

        private void OnDisable()
        {
            GameEvents.OnLevelCompleted -= HandleLevelCompleted;
        }

        private void Start()
        {
            SetupButtons();
            CacheTargetPositions();
            ConfigureStarSizes();

            if (fontConfig != null)
            {
                fontConfig.ApplyScoreStyle(scoreText);
                fontConfig.ApplyLabelStyle(levelNameText);
                fontConfig.ApplyLabelStyle(caurisEarnedText);
            }
        }

        private void CacheTargetPositions()
        {
            if (targetsCached) return;
            if (levelNameText != null)
                titleTargetY = ((RectTransform)levelNameText.transform).anchoredPosition.y;
            if (buttonsPanel != null)
                buttonsTargetY = buttonsPanel.anchoredPosition.y;
            targetsCached = true;
        }

        private void HandleLevelCompleted(string levelId, int starsEarned)
        {
            gameObject.SetActive(true);
            CacheTargetPositions();

            ConfigureOverlay();
            ConfigureButtonLabels();
            UpdateLevelName(levelId);

            int finalScore = GetCurrentScore();
            int bestScore = PlayerPrefs.GetInt("HighScore", 0);
            bool isNewRecord = finalScore > bestScore && finalScore > 0;
            int cauris = CalculateCauris(starsEarned);

            PlayResultSequence(starsEarned, finalScore, isNewRecord, cauris);
        }

        // --- Cinematic Sequence ---

        private void PlayResultSequence(int starsEarned, int finalScore, bool isNewRecord, int cauris)
        {
            // Kill any previous sequence
            resultSequence?.Kill();
            canSkip = false;

            // Reset visual state
            ResetVisualState();

            resultSequence = DOTween.Sequence();
            resultSequence.SetUpdate(true); // works even at timeScale=0

            // 0.0s: Overlay fade in
            if (overlayBackground != null)
            {
                overlayBackground.color = new Color(overlayColor.r, overlayColor.g, overlayColor.b, 0f);
                resultSequence.Append(overlayBackground.DOFade(overlayColor.a, overlayFadeDuration));
            }

            // 0.3s: Title slide from top
            if (levelNameText != null)
            {
                RectTransform titleRT = (RectTransform)levelNameText.transform;
                titleRT.anchoredPosition = new Vector2(titleRT.anchoredPosition.x, titleTargetY + 300f);
                levelNameText.alpha = 1f;
                resultSequence.Append(titleRT.DOAnchorPosY(titleTargetY, titleSlideDuration)
                    .SetEase(Ease.OutBack));
            }

            // 0.5s: Score label fade in
            if (scoreLabel != null)
            {
                scoreLabel.alpha = 0f;
                resultSequence.Append(scoreLabel.DOFade(1f, 0.15f));
            }

            // 0.6s: Score number rolling counter
            if (scoreText != null)
            {
                int displayScore = 0;
                scoreText.text = "0";
                scoreText.alpha = 1f;
                resultSequence.Append(DOTween.To(
                    () => displayScore,
                    x =>
                    {
                        displayScore = x;
                        scoreText.text = displayScore.ToString("N0");
                    },
                    finalScore,
                    scoreRollDuration
                ).SetEase(Ease.OutQuad));

                // Pulse during roll
                resultSequence.Join(scoreText.transform.DOScale(1.05f, scoreRollDuration * 0.5f)
                    .SetLoops(2, LoopType.Yoyo).SetEase(Ease.InOutSine));
            }

            // 1.4s: Pause
            resultSequence.AppendInterval(0.2f);

            // 1.6-2.2s: Stars reveal
            for (int i = 0; i < 3; i++)
            {
                int starIndex = i;
                bool earned = starIndex < starsEarned;

                resultSequence.AppendInterval(starDelay);

                if (earned)
                {
                    // Earned star: punch gold
                    resultSequence.Append(stars[starIndex].transform
                        .DOScale(1.3f, starAnimDuration * 0.4f).SetEase(Ease.OutBack));
                    resultSequence.Join(stars[starIndex]
                        .DOColor(starFullColor, starAnimDuration * 0.3f));
                    resultSequence.Append(stars[starIndex].transform
                        .DOScale(1f, starAnimDuration * 0.6f).SetEase(Ease.OutBounce));
                }
                else
                {
                    // Unearned star: subtle grey appearance
                    resultSequence.Append(stars[starIndex].transform
                        .DOScale(0.8f, starAnimDuration * 0.6f).SetEase(Ease.OutQuad));
                }
            }

            // 3 stars special celebration
            if (starsEarned >= 3)
            {
                resultSequence.AppendCallback(() =>
                {
                    confetti?.BigBurst();
                    GameEvents.FireScreenFlash(new Color(1f, 0.84f, 0f), 0.25f, 0.2f);
                });
            }

            // New record
            if (isNewRecord && newRecordIndicator != null)
            {
                newRecordIndicator.SetActive(true);
                newRecordIndicator.transform.localScale = Vector3.zero;
                resultSequence.Append(newRecordIndicator.transform.DOScale(1f, 0.3f)
                    .SetEase(Ease.OutElastic));
            }

            // Reward cauris
            if (caurisEarnedText != null)
            {
                caurisEarnedText.text = $"+{cauris} Cauris";
                caurisEarnedText.alpha = 0f;
                caurisEarnedText.color = new Color(1f, 0.84f, 0f);
                resultSequence.Append(caurisEarnedText.DOFade(1f, 0.2f));
            }

            // Buttons slide from bottom
            if (buttonsPanel != null)
            {
                buttonsPanel.anchoredPosition = new Vector2(
                    buttonsPanel.anchoredPosition.x, buttonsTargetY - 200f);
                buttonsPanel.gameObject.SetActive(true);
                resultSequence.Append(buttonsPanel.DOAnchorPosY(buttonsTargetY, buttonsSlideDuration)
                    .SetEase(Ease.OutBack));
            }

            // Enable skip after delay
            resultSequence.InsertCallback(skipDelay, () => canSkip = true);
        }

        /// <summary>
        /// Tap to accelerate the sequence (x3 speed).
        /// </summary>
        public void OnTapToSkip()
        {
            if (!canSkip || resultSequence == null) return;
            resultSequence.timeScale = 3f;
        }

        private void ResetVisualState()
        {
            // Stars: hidden grey
            for (int i = 0; i < stars.Length; i++)
            {
                if (stars[i] != null)
                {
                    stars[i].color = starEmptyColor;
                    stars[i].transform.localScale = Vector3.zero;
                }
            }

            // Score
            if (scoreText != null)
            {
                scoreText.text = "0";
                scoreText.transform.localScale = Vector3.one;
            }
            if (scoreLabel != null)
                scoreLabel.alpha = 0f;

            // New record hidden
            if (newRecordIndicator != null)
                newRecordIndicator.SetActive(false);

            // Cauris hidden
            if (caurisEarnedText != null)
                caurisEarnedText.alpha = 0f;

            // Panel visible
            if (panelCanvasGroup != null)
                panelCanvasGroup.alpha = 1f;
        }

        // --- Overlay ---

        private void ConfigureOverlay()
        {
            if (overlayBackground != null)
            {
                overlayBackground.color = new Color(overlayColor.r, overlayColor.g, overlayColor.b, 0f);
                overlayBackground.raycastTarget = true;
            }
        }

        // --- Level Name ---

        private void UpdateLevelName(string levelId)
        {
            if (levelNameText == null) return;

            string displayName = null;
            if (LevelManager.Instance != null && LevelManager.Instance.CurrentLevel != null)
            {
                LevelData level = LevelManager.Instance.CurrentLevel;
                displayName = !string.IsNullOrEmpty(level.levelName)
                    ? $"NIVEAU {level.levelId} - {level.levelName.ToUpper()}"
                    : $"NIVEAU {level.levelId}";
            }

            if (string.IsNullOrEmpty(displayName))
                displayName = $"NIVEAU {levelId}";

            levelNameText.text = displayName;
        }

        // --- Star Configuration ---

        private void ConfigureStarSizes()
        {
            for (int i = 0; i < stars.Length; i++)
            {
                if (stars[i] == null) continue;

                RectTransform rect = stars[i].rectTransform;
                if (rect.sizeDelta.x < minStarSize || rect.sizeDelta.y < minStarSize)
                {
                    rect.sizeDelta = new Vector2(
                        Mathf.Max(rect.sizeDelta.x, minStarSize),
                        Mathf.Max(rect.sizeDelta.y, minStarSize)
                    );
                }

                // Shadow (before Outline, since Outline extends Shadow)
                bool hasPureShadow = false;
                foreach (var s in stars[i].GetComponents<Shadow>())
                {
                    if (s != null && !(s is Outline))
                    {
                        hasPureShadow = true;
                        break;
                    }
                }
                if (!hasPureShadow)
                {
                    Shadow shadow = stars[i].gameObject.AddComponent<Shadow>();
                    shadow.effectColor = new Color(0f, 0f, 0f, 0.4f);
                    shadow.effectDistance = new Vector2(3f, -3f);
                }

                Outline outline = stars[i].GetComponent<Outline>();
                if (outline == null)
                    outline = stars[i].gameObject.AddComponent<Outline>();
                outline.effectColor = starOutlineColor;
                outline.effectDistance = new Vector2(starOutlineWidth, -starOutlineWidth);
                outline.enabled = true;
            }
        }

        // --- Button Configuration ---

        private void ConfigureButtonLabels()
        {
            ConfigureSingleButton(nextLevelButton, nextLevelButtonText, "NIVEAU SUIVANT");
            ConfigureSingleButton(replayButton, replayButtonText, "REJOUER");
            ConfigureSingleButton(worldMapButton, worldMapButtonText, "CARTE DU MONDE");
        }

        private void ConfigureSingleButton(Button button, TextMeshProUGUI explicitLabel, string text)
        {
            if (button == null) return;

            TextMeshProUGUI label = explicitLabel;
            if (label == null)
                label = button.GetComponentInChildren<TextMeshProUGUI>();

            if (label != null)
            {
                label.text = text;
                label.overflowMode = TextOverflowModes.Overflow;
                label.enableWordWrapping = false;
                label.enableAutoSizing = true;
                label.fontSizeMin = 14f;
                label.fontSizeMax = 28f;
            }

            LayoutElement layout = button.GetComponent<LayoutElement>();
            if (layout == null)
                layout = button.gameObject.AddComponent<LayoutElement>();
            layout.preferredWidth = buttonMinWidth;
        }

        // --- Score Helpers ---

        private int GetCurrentScore()
        {
            if (GameManager.Instance != null && GameManager.Instance.Score != null)
                return GameManager.Instance.Score.CurrentScore;
            return 0;
        }

        private int CalculateCauris(int starsEarned)
        {
            if (LevelManager.Instance != null && LevelManager.Instance.CurrentLevel != null)
            {
                LevelData level = LevelManager.Instance.CurrentLevel;
                return level.baseCaurisReward + (level.caurisPerStar * starsEarned);
            }
            return GetCurrentScore() / 10;
        }

        // --- Button Setup ---

        private void SetupButtons()
        {
            if (nextLevelButton != null)
                nextLevelButton.onClick.AddListener(OnNextLevelClicked);
            if (replayButton != null)
                replayButton.onClick.AddListener(OnReplayClicked);
            if (worldMapButton != null)
                worldMapButton.onClick.AddListener(OnWorldMapClicked);
        }

        private void OnNextLevelClicked()
        {
            resultSequence?.Kill();
            confetti?.StopAll();
            gameObject.SetActive(false);

            if (LevelManager.Instance != null)
            {
                string nextId = LevelManager.Instance.GetNextLevelId();
                if (!string.IsNullOrEmpty(nextId))
                {
                    PlayerPrefs.SetString("CurrentLevel", nextId);
                    SceneLoader.LoadGameplay();
                    return;
                }
            }
            SceneLoader.LoadWorldMap();
        }

        private void OnReplayClicked()
        {
            resultSequence?.Kill();
            confetti?.StopAll();
            gameObject.SetActive(false);
            if (GameManager.Instance != null)
                GameManager.Instance.RestartGame();
        }

        private void OnWorldMapClicked()
        {
            resultSequence?.Kill();
            confetti?.StopAll();
            gameObject.SetActive(false);
            SceneLoader.LoadWorldMap();
        }

        private void OnDestroy()
        {
            resultSequence?.Kill();
            if (nextLevelButton != null)
                nextLevelButton.onClick.RemoveListener(OnNextLevelClicked);
            if (replayButton != null)
                replayButton.onClick.RemoveListener(OnReplayClicked);
            if (worldMapButton != null)
                worldMapButton.onClick.RemoveListener(OnWorldMapClicked);
        }
    }
}
