using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;
using MariamJongle.Core;
using MariamJongle.Data;

namespace MariamJongle.UI
{
    public class ObjectiveHUD : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Image objectiveIcon;
        [SerializeField] private TMP_Text objectiveText;
        [SerializeField] private Image progressBar;
        [SerializeField] private Image progressBarBg;
        [SerializeField] private CanvasGroup canvasGroup;

        [Header("Star Markers")]
        [SerializeField] private StarProgressUI star1; // positioned at 40%
        [SerializeField] private StarProgressUI star2; // positioned at 70%
        [SerializeField] private StarProgressUI star3; // positioned at 100%

        [Header("Bar Colors")]
        [SerializeField] private Color colorLow = new Color(0.1f, 0.8f, 0.4f);
        [SerializeField] private Color colorMid = new Color(1f, 0.84f, 0f);
        [SerializeField] private Color colorHigh = new Color(1f, 0.6f, 0f);
        [SerializeField] private Color colorMax = new Color(1f, 0.84f, 0f);

        [Header("Animation")]
        [SerializeField] private float barLerpDuration = 0.3f;
        [SerializeField] private float completePunchScale = 1.05f;

        [Header("Completion")]
        [SerializeField] private Color completedTextColor = new Color(1f, 0.84f, 0f);

        [Header("Font Config")]
        [SerializeField] private UIFontConfig fontConfig;

        private float displayedProgress;
        private Tweener barTween;
        private float lastProgress;

        private void Start()
        {
            if (fontConfig != null)
                fontConfig.ApplyObjectiveStyle(objectiveText);
        }

        private void OnEnable()
        {
            GameEvents.OnLevelObjectiveProgress += OnObjectiveProgress;
            GameEvents.OnStarThresholdReached += OnStarReached;
            GameEvents.OnObjectiveCompleted += OnObjectiveCompleted;
            GameEvents.OnLevelLoaded += OnLevelLoaded;
            GameEvents.OnGameStateChanged += OnGameStateChanged;

            // Catch up if level already loaded
            if (LevelManager.Instance != null && LevelManager.Instance.CurrentLevel != null)
                SetupForLevel(LevelManager.Instance.CurrentLevel);
        }

        private void OnDisable()
        {
            GameEvents.OnLevelObjectiveProgress -= OnObjectiveProgress;
            GameEvents.OnStarThresholdReached -= OnStarReached;
            GameEvents.OnObjectiveCompleted -= OnObjectiveCompleted;
            GameEvents.OnLevelLoaded -= OnLevelLoaded;
            GameEvents.OnGameStateChanged -= OnGameStateChanged;

            barTween?.Kill();
        }

        private void OnLevelLoaded(LevelData levelData)
        {
            if (levelData != null)
                SetupForLevel(levelData);
        }

        private void SetupForLevel(LevelData level)
        {
            // Reset
            displayedProgress = 0f;
            lastProgress = 0f;
            barTween?.Kill();

            if (progressBar != null)
            {
                progressBar.fillAmount = 0f;
                progressBar.color = colorLow;
            }

            if (star1 != null) star1.ResetState();
            if (star2 != null) star2.ResetState();
            if (star3 != null) star3.ResetState();

            // Setup icon and text from objective
            if (level.objective != null)
            {
                if (objectiveIcon != null && level.objective.icon != null)
                    objectiveIcon.sprite = level.objective.icon;

                if (objectiveText != null)
                {
                    objectiveText.text = level.objective.GetObjectiveText();
                    objectiveText.color = Color.white;
                }
            }
        }

        private void OnObjectiveProgress(float progress)
        {
            lastProgress = progress;

            // Smooth bar fill
            barTween?.Kill();
            barTween = DOTween.To(
                () => displayedProgress,
                x =>
                {
                    displayedProgress = x;
                    if (progressBar != null)
                        progressBar.fillAmount = x;
                },
                progress,
                barLerpDuration
            ).SetEase(Ease.OutQuad);

            // Bar color gradient
            if (progressBar != null)
                progressBar.color = GetBarColor(progress);

            // Update text
            UpdateObjectiveText();

            // Check star approaching
            if (star1 != null && progress >= 0.3f && progress < 0.4f)
                star1.StartApproaching();
            if (star2 != null && progress >= 0.6f && progress < 0.7f)
                star2.StartApproaching();
            if (star3 != null && progress >= 0.9f && progress < 1f)
                star3.StartApproaching();
        }

        private void OnStarReached(int star)
        {
            switch (star)
            {
                case 1: if (star1 != null) star1.Unlock(); break;
                case 2: if (star2 != null) star2.Unlock(); break;
                case 3: if (star3 != null) star3.Unlock(); break;
            }

            // Punch the whole HUD
            transform.DOKill();
            transform.DOPunchScale(Vector3.one * (completePunchScale - 1f), 0.2f, 1, 0.3f);
        }

        private void OnObjectiveCompleted()
        {
            if (objectiveText != null)
            {
                objectiveText.text = "OBJECTIF ATTEINT!";
                objectiveText.color = completedTextColor;
                objectiveText.transform.DOKill();
                objectiveText.transform.DOPunchScale(Vector3.one * 0.15f, 0.3f, 1, 0.3f)
                    .SetEase(Ease.OutBack);
            }

            // Gold screen flash
            GameEvents.FireScreenFlash(completedTextColor, 0.2f, 0.15f);
        }

        private void OnGameStateChanged(GameState state)
        {
            if (canvasGroup == null) return;

            float targetAlpha = (state == GameState.Playing || state == GameState.Paused) ? 1f : 0f;
            canvasGroup.DOKill();
            canvasGroup.DOFade(targetAlpha, 0.2f);
            canvasGroup.interactable = false;
            canvasGroup.blocksRaycasts = false;
        }

        private void UpdateObjectiveText()
        {
            if (objectiveText == null) return;
            if (LevelManager.Instance == null) return;

            var level = LevelManager.Instance.CurrentLevel;
            if (level == null || level.objective == null) return;

            var state = LevelManager.Instance.CurrentGameplayState;
            objectiveText.text = $"{level.objective.GetObjectiveText()}: {level.objective.GetProgressText(state)}";
        }

        private Color GetBarColor(float progress)
        {
            if (progress >= 0.7f)
                return Color.Lerp(colorHigh, colorMax, (progress - 0.7f) / 0.3f);
            if (progress >= 0.4f)
                return Color.Lerp(colorMid, colorHigh, (progress - 0.4f) / 0.3f);
            return Color.Lerp(colorLow, colorMid, progress / 0.4f);
        }
    }
}
