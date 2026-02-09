using UnityEngine;
using TMPro;
using MariamJongle.Core;

namespace MariamJongle.UI
{
    /// <summary>
    /// Main menu screen: Play, World Map, Shop, Settings.
    /// Displays high score and player cauris.
    /// </summary>
    public class MainMenuUI : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private TextMeshProUGUI highScoreText;
        [SerializeField] private TextMeshProUGUI caurisText;
        [SerializeField] private TextMeshProUGUI titleText;

        [Header("Buttons")]
        [SerializeField] private UnityEngine.UI.Button playButton;
        [SerializeField] private UnityEngine.UI.Button worldMapButton;
        [SerializeField] private UnityEngine.UI.Button shopButton;
        [SerializeField] private UnityEngine.UI.Button settingsButton;

        [Header("Panels")]
        [SerializeField] private GameObject settingsPanel;

        private void Start()
        {
            UpdateUI();
            SetupButtons();
        }

        private void UpdateUI()
        {
            if (highScoreText != null)
            {
                int highScore = PlayerPrefs.GetInt("HighScore", 0);
                highScoreText.text = $"MEILLEUR: {highScore:N0}";
            }

            if (caurisText != null)
            {
                int cauris = PlayerPrefs.GetInt("Cauris", 0);
                caurisText.text = $"{cauris:N0}";
            }
        }

        private void SetupButtons()
        {
            Debug.Log($"[MainMenu] SetupButtons - playButton={(playButton != null ? "OK" : "NULL")}");
            if (playButton != null)
                playButton.onClick.AddListener(OnPlayClicked);
            else
                Debug.LogError("[MainMenu] playButton is NULL! JOUER button won't work.");
            if (worldMapButton != null)
                worldMapButton.onClick.AddListener(OnWorldMapClicked);
            if (shopButton != null)
                shopButton.onClick.AddListener(OnShopClicked);
            if (settingsButton != null)
                settingsButton.onClick.AddListener(OnSettingsClicked);
        }

        private void OnPlayClicked()
        {
            // Default to first unfinished level, or 1-1 if none
            string currentLevel = PlayerPrefs.GetString("CurrentLevel", "1-1");
            if (string.IsNullOrEmpty(currentLevel)) currentLevel = "1-1";
            PlayerPrefs.SetString("CurrentLevel", currentLevel);

            Debug.Log($"[MainMenu] JOUER clicked! Loading level {currentLevel}...");
            SceneLoader.LoadGameplay();
        }

        private void OnWorldMapClicked()
        {
            SceneLoader.LoadWorldMap();
        }

        private void OnShopClicked()
        {
            // TODO: Open shop panel/scene
            Debug.Log("[MainMenu] Shop not yet implemented");
        }

        private void OnSettingsClicked()
        {
            if (settingsPanel != null)
                settingsPanel.SetActive(!settingsPanel.activeSelf);
        }

        private void OnDestroy()
        {
            if (playButton != null)
                playButton.onClick.RemoveListener(OnPlayClicked);
            if (worldMapButton != null)
                worldMapButton.onClick.RemoveListener(OnWorldMapClicked);
            if (shopButton != null)
                shopButton.onClick.RemoveListener(OnShopClicked);
            if (settingsButton != null)
                settingsButton.onClick.RemoveListener(OnSettingsClicked);
        }
    }
}
