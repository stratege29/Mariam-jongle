using UnityEngine;
using TMPro;
using UnityEngine.UI;
using MariamJongle.Core;
using MariamJongle.Audio;
using MariamJongle.Data;

namespace MariamJongle.UI
{
    /// <summary>
    /// Settings panel: audio sliders, language toggle, haptic toggle,
    /// restore purchases, credits, reset progress with confirmation.
    /// </summary>
    public class SettingsUI : MonoBehaviour
    {
        [Header("Audio")]
        [SerializeField] private Slider musicSlider;
        [SerializeField] private Slider sfxSlider;

        [Header("Language")]
        [SerializeField] private Button languageToggleButton;
        [SerializeField] private TextMeshProUGUI languageLabel;

        [Header("Haptic")]
        [SerializeField] private Toggle hapticToggle;

        [Header("Purchases")]
        [SerializeField] private Button restorePurchasesButton;

        [Header("Other")]
        [SerializeField] private Button creditsButton;
        [SerializeField] private Button resetButton;

        [Header("Reset Confirmation")]
        [SerializeField] private GameObject confirmPanel;
        [SerializeField] private Button confirmYesButton;
        [SerializeField] private Button confirmNoButton;

        [Header("Close")]
        [SerializeField] private Button closeButton;

        private void Start()
        {
            InitializeSliders();
            InitializeHaptic();
            SetupButtons();

            if (confirmPanel != null)
                confirmPanel.SetActive(false);

            UpdateLanguageLabel();
        }

        private void InitializeSliders()
        {
            if (musicSlider != null)
            {
                musicSlider.value = AudioManager.Instance != null ? AudioManager.Instance.MusicVolume : PlayerPrefs.GetFloat("MusicVolume", 0.7f);
                musicSlider.onValueChanged.AddListener(OnMusicVolumeChanged);
            }

            if (sfxSlider != null)
            {
                sfxSlider.value = AudioManager.Instance != null ? AudioManager.Instance.SFXVolume : PlayerPrefs.GetFloat("SFXVolume", 1f);
                sfxSlider.onValueChanged.AddListener(OnSFXVolumeChanged);
            }
        }

        private void InitializeHaptic()
        {
            if (hapticToggle != null)
            {
                hapticToggle.isOn = PlayerPrefs.GetInt("HapticEnabled", 1) == 1;
                hapticToggle.onValueChanged.AddListener(OnHapticToggle);
            }
        }

        private void SetupButtons()
        {
            if (languageToggleButton != null)
                languageToggleButton.onClick.AddListener(OnLanguageToggle);
            if (restorePurchasesButton != null)
                restorePurchasesButton.onClick.AddListener(OnRestorePurchases);
            if (creditsButton != null)
                creditsButton.onClick.AddListener(OnCredits);
            if (resetButton != null)
                resetButton.onClick.AddListener(OnResetProgress);
            if (confirmYesButton != null)
                confirmYesButton.onClick.AddListener(OnConfirmReset);
            if (confirmNoButton != null)
                confirmNoButton.onClick.AddListener(OnCancelReset);
            if (closeButton != null)
                closeButton.onClick.AddListener(OnClose);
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

        private void OnLanguageToggle()
        {
            if (LocalizationManager.Instance == null) return;

            string current = LocalizationManager.Instance.CurrentLanguage;
            string next = current == "fr" ? "en" : "fr";
            LocalizationManager.Instance.SetLanguage(next);
            UpdateLanguageLabel();
        }

        private void UpdateLanguageLabel()
        {
            if (languageLabel == null) return;

            if (LocalizationManager.Instance != null)
            {
                string lang = LocalizationManager.Instance.CurrentLanguage;
                languageLabel.text = lang == "fr" ? "Fran\u00e7ais" : "English";
            }
            else
            {
                languageLabel.text = "Fran\u00e7ais";
            }
        }

        private void OnHapticToggle(bool enabled)
        {
            PlayerPrefs.SetInt("HapticEnabled", enabled ? 1 : 0);
            PlayerPrefs.Save();
        }

        private void OnRestorePurchases()
        {
            if (IAPManager.Instance != null)
                IAPManager.Instance.RestorePurchases(null);
        }

        private void OnCredits()
        {
            Debug.Log("[SettingsUI] Credits - TODO: show credits panel.");
        }

        private void OnResetProgress()
        {
            if (confirmPanel != null)
                confirmPanel.SetActive(true);
        }

        private void OnConfirmReset()
        {
            PlayerProgress.ResetAll();

            if (confirmPanel != null)
                confirmPanel.SetActive(false);

            RefreshUI();
            Debug.Log("[SettingsUI] Progress reset.");
        }

        private void OnCancelReset()
        {
            if (confirmPanel != null)
                confirmPanel.SetActive(false);
        }

        private void OnClose()
        {
            gameObject.SetActive(false);
        }

        private void RefreshUI()
        {
            if (musicSlider != null)
                musicSlider.value = 0.7f;
            if (sfxSlider != null)
                sfxSlider.value = 1f;
            if (hapticToggle != null)
                hapticToggle.isOn = true;

            if (LocalizationManager.Instance != null)
                LocalizationManager.Instance.SetLanguage("fr");

            UpdateLanguageLabel();
        }

        private void OnDestroy()
        {
            if (musicSlider != null)
                musicSlider.onValueChanged.RemoveListener(OnMusicVolumeChanged);
            if (sfxSlider != null)
                sfxSlider.onValueChanged.RemoveListener(OnSFXVolumeChanged);
            if (hapticToggle != null)
                hapticToggle.onValueChanged.RemoveListener(OnHapticToggle);
            if (languageToggleButton != null)
                languageToggleButton.onClick.RemoveListener(OnLanguageToggle);
            if (restorePurchasesButton != null)
                restorePurchasesButton.onClick.RemoveListener(OnRestorePurchases);
            if (creditsButton != null)
                creditsButton.onClick.RemoveListener(OnCredits);
            if (resetButton != null)
                resetButton.onClick.RemoveListener(OnResetProgress);
            if (confirmYesButton != null)
                confirmYesButton.onClick.RemoveListener(OnConfirmReset);
            if (confirmNoButton != null)
                confirmNoButton.onClick.RemoveListener(OnCancelReset);
            if (closeButton != null)
                closeButton.onClick.RemoveListener(OnClose);
        }
    }
}
