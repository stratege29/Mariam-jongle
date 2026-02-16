using UnityEngine;
using DG.Tweening;
using MariamJongle.Core;
using MariamJongle.Data;

namespace MariamJongle.UI
{
    /// <summary>
    /// Central UI controller. Manages panel visibility based on game state.
    /// Uses DOTween transitions instead of raw SetActive for smooth panel changes.
    /// </summary>
    public class UIManager : Singleton<UIManager>
    {
        [Header("Panels")]
        [SerializeField] private GameObject headerPanel;
        [SerializeField] private GameObject controlsPanel;
        [SerializeField] private GameObject pausePanel;
        [SerializeField] private GameObject gameOverPanel;
        [SerializeField] private GameObject resultPanel;
        [SerializeField] private GameObject comboEffectContainer;
        [SerializeField] private GameObject djembePanel;

        [Header("Canvas Groups (for fade transitions)")]
        [SerializeField] private CanvasGroup headerGroup;
        [SerializeField] private CanvasGroup controlsGroup;
        [SerializeField] private CanvasGroup djembeGroup;

        [Header("Objective HUD")]
        [SerializeField] private CanvasGroup objectiveHUDGroup;

        [Header("Safe Area")]
        [SerializeField] private RectTransform safeAreaRect;

        private void OnEnable()
        {
            GameEvents.OnGameStateChanged += HandleGameStateChanged;
            GameEvents.OnMemberLayoutChanged += HandleMemberLayoutChanged;
            GameEvents.OnLevelLoaded += HandleLevelLoaded;
        }

        private void OnDisable()
        {
            GameEvents.OnGameStateChanged -= HandleGameStateChanged;
            GameEvents.OnMemberLayoutChanged -= HandleMemberLayoutChanged;
            GameEvents.OnLevelLoaded -= HandleLevelLoaded;
        }

        private void Start()
        {
            ApplySafeArea();
            // Sync UI with current game state (GameManager.Start may have already fired)
            if (GameManager.Instance != null)
                HandleGameStateChanged(GameManager.Instance.CurrentState);
            else
                HideAllPanels();
        }

        private void HandleGameStateChanged(GameState state)
        {
            switch (state)
            {
                case GameState.Playing:
                    ShowGameplayUI();
                    break;
                case GameState.Paused:
                    ShowPauseUI();
                    break;
                case GameState.GameOver:
                    ShowGameOverUI();
                    break;
                case GameState.Result:
                    ShowResultUI();
                    break;
                case GameState.Menu:
                    HideAllPanels();
                    break;
            }
        }

        private void ShowGameplayUI()
        {
            // Fade in gameplay panels
            FadeInPanel(headerGroup, headerPanel, 0.2f);
            FadeInPanel(controlsGroup, controlsPanel, 0.2f);
            FadeInPanel(djembeGroup, djembePanel, 0.2f);
            SetActive(comboEffectContainer, true);
            SetObjectiveHUDVisible(true);

            // Hide non-gameplay panels
            FadeOutPanel(null, pausePanel, 0.15f);
            SetActive(gameOverPanel, false);
        }

        private void ShowPauseUI()
        {
            // PauseUI handles its own show animation via modal transition
            SetActive(pausePanel, true);

            // Dim header and controls
            if (headerGroup != null)
            {
                headerGroup.DOKill();
                headerGroup.DOFade(0.5f, 0.2f).SetUpdate(true);
            }
            if (controlsGroup != null)
            {
                controlsGroup.DOKill();
                controlsGroup.DOFade(0.3f, 0.2f).SetUpdate(true);
            }
            if (djembeGroup != null)
            {
                djembeGroup.DOKill();
                djembeGroup.DOFade(0.3f, 0.2f).SetUpdate(true);
            }
        }

        private void ShowGameOverUI()
        {
            // GameOverUI handles its own cinematic sequence
            SetActive(gameOverPanel, true);
            FadeOutPanel(controlsGroup, controlsPanel, 0.3f);
            FadeOutPanel(djembeGroup, djembePanel, 0.3f);
            SetObjectiveHUDVisible(false);
        }

        private void ShowResultUI()
        {
            // ResultUI handles its own cinematic sequence
            SetActive(resultPanel, true);
            FadeOutPanel(controlsGroup, controlsPanel, 0.3f);
            FadeOutPanel(djembeGroup, djembePanel, 0.3f);
            SetObjectiveHUDVisible(false);
        }

        private void HideAllPanels()
        {
            SetActive(headerPanel, false);
            SetActive(controlsPanel, false);
            SetActive(pausePanel, false);
            SetActive(gameOverPanel, false);
            SetActive(resultPanel, false);
            SetActive(djembePanel, false);
            SetActive(comboEffectContainer, false);
            SetObjectiveHUDVisible(false);

            // Reset canvas group alphas
            ResetCanvasGroup(headerGroup);
            ResetCanvasGroup(controlsGroup);
            ResetCanvasGroup(djembeGroup);
        }

        private void HandleMemberLayoutChanged(int activeCount)
        {
            if (controlsPanel == null) return;

            var layoutGroup = controlsPanel.GetComponent<UnityEngine.UI.HorizontalLayoutGroup>();
            if (layoutGroup != null)
            {
                UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate(
                    controlsPanel.GetComponent<RectTransform>());
            }
        }

        private void HandleLevelLoaded(LevelData level)
        {
            if (level == null) return;

            if (djembePanel != null)
                djembePanel.SetActive(level.djembeEnabled);
            if (djembeGroup != null)
                djembeGroup.alpha = level.djembeEnabled ? 1f : 0f;
        }

        // --- Transition Helpers ---

        private void FadeInPanel(CanvasGroup cg, GameObject panel, float duration)
        {
            if (panel == null) return;
            panel.SetActive(true);

            if (cg != null)
            {
                cg.DOKill();
                cg.alpha = 0f;
                cg.DOFade(1f, duration).SetEase(Ease.OutQuad).SetUpdate(true);
            }
        }

        private void FadeOutPanel(CanvasGroup cg, GameObject panel, float duration)
        {
            if (panel == null) return;

            if (cg != null)
            {
                cg.DOKill();
                cg.DOFade(0f, duration).SetEase(Ease.InQuad).SetUpdate(true)
                    .OnComplete(() => panel.SetActive(false));
            }
            else
            {
                panel.SetActive(false);
            }
        }

        private void ResetCanvasGroup(CanvasGroup cg)
        {
            if (cg == null) return;
            cg.DOKill();
            cg.alpha = 1f;
        }

        private void SetActive(GameObject obj, bool active)
        {
            if (obj != null) obj.SetActive(active);
        }

        private void SetObjectiveHUDVisible(bool visible)
        {
            if (objectiveHUDGroup == null) return;

            objectiveHUDGroup.DOKill();
            objectiveHUDGroup.DOFade(visible ? 1f : 0f, 0.2f).SetUpdate(true);
            objectiveHUDGroup.interactable = false;
            objectiveHUDGroup.blocksRaycasts = false;
        }

        private void ApplySafeArea()
        {
            if (safeAreaRect == null) return;

            Rect safeArea = Screen.safeArea;
            Vector2 anchorMin = safeArea.position;
            Vector2 anchorMax = safeArea.position + safeArea.size;

            anchorMin.x /= Screen.width;
            anchorMin.y /= Screen.height;
            anchorMax.x /= Screen.width;
            anchorMax.y /= Screen.height;

            safeAreaRect.anchorMin = anchorMin;
            safeAreaRect.anchorMax = anchorMax;
        }

        // --- Button Callbacks ---

        public void OnPauseButtonClicked()
        {
            if (GameManager.Instance != null)
                GameManager.Instance.PauseGame();
        }

        public void OnResumeButtonClicked()
        {
            if (GameManager.Instance != null)
                GameManager.Instance.ResumeGame();
        }

        public void OnRestartButtonClicked()
        {
            if (GameManager.Instance != null)
                GameManager.Instance.RestartGame();
        }

        public void OnMainMenuButtonClicked()
        {
            if (GameManager.Instance != null)
                GameManager.Instance.GoToMainMenu();
        }
    }
}
