using UnityEngine;
using UnityEngine.UI;
using TMPro;
using MariamJongle.Core;
using MariamJongle.Audio;

namespace MariamJongle.UI
{
    /// <summary>
    /// Pause panel: resume/restart/menu buttons, music/SFX volume sliders, current score display.
    /// </summary>
    public class PauseUI : MonoBehaviour
    {
        [Header("Buttons")]
        [SerializeField] private Button resumeButton;
        [SerializeField] private Button restartButton;
        [SerializeField] private Button menuButton;

        [Header("Volume Sliders")]
        [SerializeField] private Slider musicSlider;
        [SerializeField] private Slider sfxSlider;

        [Header("Score Display")]
        [SerializeField] private TextMeshProUGUI currentScoreText;

        private void OnEnable()
        {
            GameEvents.OnGameStateChanged += HandleGameStateChanged;
            GameEvents.OnScoreChanged += HandleScoreChanged;
        }

        private void OnDisable()
        {
            GameEvents.OnGameStateChanged -= HandleGameStateChanged;
            GameEvents.OnScoreChanged -= HandleScoreChanged;
        }

        private void Start()
        {
            SetupButtons();
            InitializeSliders();
        }

        private void HandleGameStateChanged(GameState state)
        {
            if (state == GameState.Paused)
            {
                gameObject.SetActive(true);
                UpdateScoreDisplay();
            }
            else if (state == GameState.Playing)
            {
                gameObject.SetActive(false);
            }
        }

        private void HandleScoreChanged(int score)
        {
            if (currentScoreText != null)
                currentScoreText.text = $"{score:N0}";
        }

        private void UpdateScoreDisplay()
        {
            if (currentScoreText != null && GameManager.Instance != null && GameManager.Instance.Score != null)
                currentScoreText.text = $"{GameManager.Instance.Score.CurrentScore:N0}";
        }

        private void SetupButtons()
        {
            if (resumeButton != null)
                resumeButton.onClick.AddListener(OnResumeClicked);
            if (restartButton != null)
                restartButton.onClick.AddListener(OnRestartClicked);
            if (menuButton != null)
                menuButton.onClick.AddListener(OnMenuClicked);
        }

        private void InitializeSliders()
        {
            if (musicSlider != null)
            {
                musicSlider.value = AudioManager.Instance != null ? AudioManager.Instance.MusicVolume : 0.7f;
                musicSlider.onValueChanged.AddListener(OnMusicVolumeChanged);
            }

            if (sfxSlider != null)
            {
                sfxSlider.value = AudioManager.Instance != null ? AudioManager.Instance.SFXVolume : 1f;
                sfxSlider.onValueChanged.AddListener(OnSFXVolumeChanged);
            }
        }

        private void OnResumeClicked()
        {
            if (GameManager.Instance != null)
                GameManager.Instance.ResumeGame();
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

        private void OnMusicVolumeChanged(float val)
        {
            if (AudioManager.Instance != null)
                AudioManager.Instance.SetMusicVolume(val);
        }

        private void OnSFXVolumeChanged(float val)
        {
            if (AudioManager.Instance != null)
                AudioManager.Instance.SetSFXVolume(val);
        }

        private void OnDestroy()
        {
            if (resumeButton != null)
                resumeButton.onClick.RemoveListener(OnResumeClicked);
            if (restartButton != null)
                restartButton.onClick.RemoveListener(OnRestartClicked);
            if (menuButton != null)
                menuButton.onClick.RemoveListener(OnMenuClicked);
            if (musicSlider != null)
                musicSlider.onValueChanged.RemoveListener(OnMusicVolumeChanged);
            if (sfxSlider != null)
                sfxSlider.onValueChanged.RemoveListener(OnSFXVolumeChanged);
        }
    }
}
