using UnityEngine;
using MariamJongle.Core;

namespace MariamJongle.UI
{
    /// <summary>
    /// Central UI controller. Manages panel visibility based on game state.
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

        [Header("Safe Area")]
        [SerializeField] private RectTransform safeAreaRect;

        private void OnEnable()
        {
            GameEvents.OnGameStateChanged += HandleGameStateChanged;
        }

        private void OnDisable()
        {
            GameEvents.OnGameStateChanged -= HandleGameStateChanged;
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
            SetActive(headerPanel, true);
            SetActive(controlsPanel, true);
            SetActive(djembePanel, true);
            SetActive(pausePanel, false);
            SetActive(gameOverPanel, false);
            SetActive(comboEffectContainer, true);
        }

        private void ShowPauseUI()
        {
            SetActive(pausePanel, true);
        }

        private void ShowGameOverUI()
        {
            SetActive(gameOverPanel, true);
            SetActive(controlsPanel, false);
            SetActive(djembePanel, false);
        }

        private void ShowResultUI()
        {
            SetActive(resultPanel, true);
            SetActive(controlsPanel, false);
            SetActive(djembePanel, false);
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
        }

        private void SetActive(GameObject obj, bool active)
        {
            if (obj != null) obj.SetActive(active);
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
            {
                GameManager.Instance.PauseGame();
            }
        }

        public void OnResumeButtonClicked()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.ResumeGame();
            }
        }

        public void OnRestartButtonClicked()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.RestartGame();
            }
        }

        public void OnMainMenuButtonClicked()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.GoToMainMenu();
            }
        }
    }
}
