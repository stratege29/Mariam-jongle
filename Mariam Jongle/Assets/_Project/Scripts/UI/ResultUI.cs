using UnityEngine;
using UnityEngine.UI;
using TMPro;
using MariamJongle.Core;

namespace MariamJongle.UI
{
    /// <summary>
    /// Level complete result screen: star animation, score display, cauris earned, navigation buttons.
    /// </summary>
    public class ResultUI : MonoBehaviour
    {
        [Header("Stars")]
        [SerializeField] private Image star1;
        [SerializeField] private Image star2;
        [SerializeField] private Image star3;
        [SerializeField] private Color starEmptyColor = new Color(0.3f, 0.3f, 0.3f, 0.5f);
        [SerializeField] private Color starFullColor = new Color(1f, 0.84f, 0f);

        [Header("Score")]
        [SerializeField] private TextMeshProUGUI scoreText;
        [SerializeField] private TextMeshProUGUI caurisEarnedText;
        [SerializeField] private GameObject newRecordIndicator;

        [Header("Buttons")]
        [SerializeField] private Button nextLevelButton;
        [SerializeField] private Button replayButton;
        [SerializeField] private Button worldMapButton;

        [Header("Animation Settings")]
        [SerializeField] private float starAnimDelay = 0.5f;
        [SerializeField] private float starAnimDuration = 0.3f;
        [SerializeField] private float showDelay = 0.5f;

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
            UpdateScoreDisplay();
            StartCoroutine(AnimateStars(starsEarned));
        }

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

        private void UpdateScoreDisplay()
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
                // Cauris earned is proportional to score (simple formula for now)
                int cauris = currentScore / 10;
                caurisEarnedText.text = $"+{cauris}";
            }

            if (newRecordIndicator != null)
                newRecordIndicator.SetActive(currentScore > bestScore && currentScore > 0);
        }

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
            // TODO: Load next level via LevelManager when available
            SceneLoader.LoadGameplay();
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
