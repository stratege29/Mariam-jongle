using UnityEngine;
using TMPro;
using MariamJongle.Core;
using MariamJongle.Data;

namespace MariamJongle.UI
{
    /// <summary>
    /// Displays the current level indicator during gameplay with a pulse animation on load.
    /// Uses CanvasGroup for visibility to avoid event unsubscription from SetActive(false).
    /// </summary>
    public class LevelIndicatorUI : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private TextMeshProUGUI levelIdText;
        [SerializeField] private TextMeshProUGUI levelNameText;
        [SerializeField] private CanvasGroup canvasGroup;

        [Header("Animation")]
        [SerializeField] private bool showAnimation = true;
        [SerializeField] private float animDuration = 0.3f;

        private float animTimer;
        private bool isAnimating;
        private Vector3 normalScale;

        private void Awake()
        {
            normalScale = transform.localScale;
            if (canvasGroup == null)
                canvasGroup = GetComponent<CanvasGroup>();
        }

        private void OnEnable()
        {
            GameEvents.OnLevelLoaded += HandleLevelLoaded;
            GameEvents.OnGameStateChanged += HandleGameStateChanged;

            // Catch up: level may have loaded before this panel was activated
            if (LevelManager.Instance != null && LevelManager.Instance.CurrentLevel != null)
                HandleLevelLoaded(LevelManager.Instance.CurrentLevel);
        }

        private void OnDisable()
        {
            GameEvents.OnLevelLoaded -= HandleLevelLoaded;
            GameEvents.OnGameStateChanged -= HandleGameStateChanged;
        }

        private void Update()
        {
            if (!isAnimating) return;

            animTimer += Time.deltaTime;
            float t = animTimer / animDuration;

            if (t >= 1f)
            {
                transform.localScale = normalScale;
                isAnimating = false;
                return;
            }

            // Pulse: scale up to 1.1 then back to 1 using a sine curve
            float pulse = 1f + 0.1f * Mathf.Sin(t * Mathf.PI);
            transform.localScale = normalScale * pulse;
        }

        private void HandleLevelLoaded(LevelData level)
        {
            if (levelIdText != null)
                levelIdText.text = $"NIVEAU {level.levelId}";

            if (levelNameText != null && !string.IsNullOrEmpty(level.levelName))
                levelNameText.text = level.levelName;

            if (showAnimation)
            {
                animTimer = 0f;
                isAnimating = true;
            }
        }

        private void HandleGameStateChanged(GameState state)
        {
            bool visible = state == GameState.Playing || state == GameState.Paused;
            SetVisible(visible);
        }

        private void SetVisible(bool visible)
        {
            if (canvasGroup != null)
            {
                canvasGroup.alpha = visible ? 1f : 0f;
                canvasGroup.blocksRaycasts = visible;
            }
        }
    }
}
