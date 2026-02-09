using UnityEngine;
using UnityEngine.UI;
using TMPro;
using MariamJongle.Core;
using MariamJongle.Data;

namespace MariamJongle.UI
{
    /// <summary>
    /// Level complete result screen: star animation, score display, cauris earned, navigation buttons.
    /// Programmatically configures button text, star sizing, overlay, and fade-in animation.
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
        [SerializeField] private TextMeshProUGUI scoreText;
        [SerializeField] private TextMeshProUGUI caurisEarnedText;
        [SerializeField] private GameObject newRecordIndicator;

        [Header("Buttons")]
        [SerializeField] private Button nextLevelButton;
        [SerializeField] private Button replayButton;
        [SerializeField] private Button worldMapButton;

        [Header("Button Labels (optional, auto-detected from children)")]
        [SerializeField] private TextMeshProUGUI nextLevelButtonText;
        [SerializeField] private TextMeshProUGUI replayButtonText;
        [SerializeField] private TextMeshProUGUI worldMapButtonText;

        [Header("Overlay & Panel")]
        [SerializeField] private Image overlayBackground;
        [SerializeField] private CanvasGroup panelCanvasGroup;
        [SerializeField] private Color overlayColor = new Color(0f, 0f, 0f, 0.7f);

        [Header("Animation Settings")]
        [SerializeField] private float starAnimDelay = 0.5f;
        [SerializeField] private float starAnimDuration = 0.3f;
        [SerializeField] private float showDelay = 0.5f;
        [SerializeField] private float fadeInDuration = 0.5f;
        [SerializeField] private float buttonMinWidth = 280f;

        private Image[] stars;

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
            ResetStars();
        }

        private void HandleLevelCompleted(string levelId, int starsEarned)
        {
            gameObject.SetActive(true);

            ConfigureOverlay();
            ConfigureStarSizes();
            ConfigureButtonLabels();
            UpdateLevelName(levelId);
            UpdateScoreDisplay(starsEarned);

            if (panelCanvasGroup != null)
            {
                panelCanvasGroup.alpha = 0f;
                StartCoroutine(FadeInPanel());
            }

            StartCoroutine(AnimateStars(starsEarned));
        }

        // --- Overlay ---

        private void ConfigureOverlay()
        {
            if (overlayBackground != null)
            {
                overlayBackground.color = overlayColor;
                overlayBackground.raycastTarget = true;
            }
        }

        // --- Fade-in Animation ---

        private System.Collections.IEnumerator FadeInPanel()
        {
            float elapsed = 0f;

            while (elapsed < fadeInDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / fadeInDuration);
                // Ease-out curve for smooth feel
                float easedT = 1f - (1f - t) * (1f - t);
                panelCanvasGroup.alpha = easedT;
                yield return null;
            }

            panelCanvasGroup.alpha = 1f;
        }

        // --- Level Name ---

        private void UpdateLevelName(string levelId)
        {
            if (levelNameText == null) return;

            string displayName = null;

            if (LevelManager.Instance != null && LevelManager.Instance.CurrentLevel != null)
            {
                LevelData level = LevelManager.Instance.CurrentLevel;
                if (!string.IsNullOrEmpty(level.levelName))
                    displayName = $"NIVEAU {level.levelId} - {level.levelName.ToUpper()}";
                else
                    displayName = $"NIVEAU {level.levelId}";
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

                // Enforce minimum star size
                if (rect.sizeDelta.x < minStarSize || rect.sizeDelta.y < minStarSize)
                {
                    rect.sizeDelta = new Vector2(
                        Mathf.Max(rect.sizeDelta.x, minStarSize),
                        Mathf.Max(rect.sizeDelta.y, minStarSize)
                    );
                }

                // Add shadow for depth (before Outline, since Outline extends Shadow)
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

                // Add outline effect if not already present
                Outline outline = stars[i].GetComponent<Outline>();
                if (outline == null)
                {
                    outline = stars[i].gameObject.AddComponent<Outline>();
                }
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

            // Find or use the label
            TextMeshProUGUI label = explicitLabel;
            if (label == null)
            {
                label = button.GetComponentInChildren<TextMeshProUGUI>();
            }

            if (label != null)
            {
                label.text = text;
                label.overflowMode = TextOverflowModes.Overflow;
                label.enableWordWrapping = false;

                // Ensure text fits: auto-size with reasonable bounds
                label.enableAutoSizing = true;
                label.fontSizeMin = 14f;
                label.fontSizeMax = 28f;
            }

            // Set minimum button width via LayoutElement
            LayoutElement layout = button.GetComponent<LayoutElement>();
            if (layout == null)
            {
                layout = button.gameObject.AddComponent<LayoutElement>();
            }
            layout.preferredWidth = buttonMinWidth;
        }

        // --- Star Animation ---

        private System.Collections.IEnumerator AnimateStars(int starsEarned)
        {
            ResetStars();

            yield return new WaitForSeconds(showDelay);

            for (int i = 0; i < starsEarned && i < stars.Length; i++)
            {
                if (stars[i] != null)
                {
                    yield return StartCoroutine(AnimateSingleStar(stars[i]));
                    yield return new WaitForSeconds(starAnimDelay);
                }
            }
        }

        private System.Collections.IEnumerator AnimateSingleStar(Image star)
        {
            star.color = starFullColor;
            RectTransform rect = star.rectTransform;
            Vector3 normalScale = Vector3.one;

            // Scale from 0 to punch (1.3) to 1
            float elapsed = 0f;
            float punchScale = 1.3f;

            while (elapsed < starAnimDuration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / starAnimDuration;

                float scale;
                if (t < 0.6f)
                {
                    // Scale up from 0 to punch
                    scale = Mathf.Lerp(0f, punchScale, t / 0.6f);
                }
                else
                {
                    // Scale down from punch to 1
                    scale = Mathf.Lerp(punchScale, 1f, (t - 0.6f) / 0.4f);
                }

                rect.localScale = normalScale * scale;
                yield return null;
            }

            rect.localScale = normalScale;
        }

        private void ResetStars()
        {
            for (int i = 0; i < stars.Length; i++)
            {
                if (stars[i] != null)
                {
                    stars[i].color = starEmptyColor;
                    stars[i].rectTransform.localScale = Vector3.one;
                }
            }
        }

        // --- Score Display ---

        private void UpdateScoreDisplay(int starsEarned)
        {
            int currentScore = 0;
            int bestScore = 0;

            if (GameManager.Instance != null && GameManager.Instance.Score != null)
                currentScore = GameManager.Instance.Score.CurrentScore;

            bestScore = PlayerPrefs.GetInt("HighScore", 0);

            if (scoreText != null)
                scoreText.text = $"{currentScore:N0}";

            if (caurisEarnedText != null)
            {
                int cauris = 0;

                // Use LevelData reward system if available
                if (LevelManager.Instance != null && LevelManager.Instance.CurrentLevel != null)
                {
                    LevelData level = LevelManager.Instance.CurrentLevel;
                    cauris = level.baseCaurisReward + (level.caurisPerStar * starsEarned);
                }
                else
                {
                    // Fallback: score-based
                    cauris = currentScore / 10;
                }

                caurisEarnedText.text = $"+{cauris} Cauris";
            }

            if (newRecordIndicator != null)
                newRecordIndicator.SetActive(currentScore > bestScore && currentScore > 0);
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
            gameObject.SetActive(false);

            // Set the next level and reload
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

            // No more levels: go to world map
            SceneLoader.LoadWorldMap();
        }

        private void OnReplayClicked()
        {
            gameObject.SetActive(false);
            if (GameManager.Instance != null)
                GameManager.Instance.RestartGame();
        }

        private void OnWorldMapClicked()
        {
            gameObject.SetActive(false);
            SceneLoader.LoadWorldMap();
        }

        private void OnDestroy()
        {
            if (nextLevelButton != null)
                nextLevelButton.onClick.RemoveListener(OnNextLevelClicked);
            if (replayButton != null)
                replayButton.onClick.RemoveListener(OnReplayClicked);
            if (worldMapButton != null)
                worldMapButton.onClick.RemoveListener(OnWorldMapClicked);
        }
    }
}
