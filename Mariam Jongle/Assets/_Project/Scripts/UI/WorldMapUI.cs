using UnityEngine;
using TMPro;
using UnityEngine.UI;
using MariamJongle.Core;
using MariamJongle.Data;

namespace MariamJongle.UI
{
    /// <summary>
    /// World Map screen: shows 6 worlds (Cote d'Ivoire cities).
    /// Each world has a lock state, star count, and level selection.
    /// </summary>
    public class WorldMapUI : MonoBehaviour
    {
        [Header("World Buttons")]
        [SerializeField] private WorldNodeUI[] worldNodes;

        [Header("Level Select Panel")]
        [SerializeField] private GameObject levelSelectPanel;
        [SerializeField] private Transform levelButtonContainer;
        [SerializeField] private GameObject levelButtonPrefab;
        [SerializeField] private TextMeshProUGUI worldTitleText;

        [Header("Player Info")]
        [SerializeField] private TextMeshProUGUI totalStarsText;
        [SerializeField] private TextMeshProUGUI caurisText;

        [Header("Back Button")]
        [SerializeField] private Button backButton;

        [Header("World Unlock Requirements")]
        [SerializeField] private int[] worldUnlockStars = { 0, 20, 50, 90, 140, 200 };

        private int selectedWorld = -1;

        private void Start()
        {
            UpdateWorldStates();
            UpdatePlayerInfo();

            if (backButton != null)
                backButton.onClick.AddListener(OnBackClicked);

            if (levelSelectPanel != null)
                levelSelectPanel.SetActive(false);
        }

        private void UpdateWorldStates()
        {
            int totalStars = PlayerProgress.GetTotalStars();

            for (int i = 0; i < worldNodes.Length; i++)
            {
                if (worldNodes[i] == null) continue;

                bool unlocked = totalStars >= worldUnlockStars[i];
                int worldStars = PlayerProgress.GetWorldStars(i + 1);
                int maxStars = 48; // 16 levels * 3 stars

                worldNodes[i].Setup(i + 1, unlocked, worldStars, maxStars);
                int worldIndex = i;
                worldNodes[i].OnClicked = () => OnWorldSelected(worldIndex);
            }
        }

        private void UpdatePlayerInfo()
        {
            if (totalStarsText != null)
                totalStarsText.text = $"{PlayerProgress.GetTotalStars()}";

            if (caurisText != null)
                caurisText.text = $"{PlayerProgress.GetCauris():N0}";
        }

        private void OnWorldSelected(int worldIndex)
        {
            int totalStars = PlayerProgress.GetTotalStars();
            if (totalStars < worldUnlockStars[worldIndex]) return;

            selectedWorld = worldIndex;
            ShowLevelSelect(worldIndex + 1);
        }

        private void ShowLevelSelect(int worldNumber)
        {
            if (levelSelectPanel == null) return;
            levelSelectPanel.SetActive(true);

            string[] worldNames = { "Abidjan", "Yamoussoukro", "Bouake", "Korhogo", "Man", "San Pedro" };
            if (worldTitleText != null && worldNumber <= worldNames.Length)
                worldTitleText.text = worldNames[worldNumber - 1].ToUpper();

            // Clear existing level buttons
            if (levelButtonContainer != null)
            {
                for (int i = levelButtonContainer.childCount - 1; i >= 0; i--)
                {
                    Destroy(levelButtonContainer.GetChild(i).gameObject);
                }
            }

            // Create 16 level buttons
            for (int i = 1; i <= 16; i++)
            {
                CreateLevelButton(worldNumber, i);
            }
        }

        private void CreateLevelButton(int world, int level)
        {
            if (levelButtonPrefab == null || levelButtonContainer == null) return;

            GameObject btn = Instantiate(levelButtonPrefab, levelButtonContainer);
            string levelId = $"{world}-{level}";

            // Setup button text
            TextMeshProUGUI text = btn.GetComponentInChildren<TextMeshProUGUI>();
            if (text != null) text.text = $"{level}";

            // Setup star display
            int stars = PlayerProgress.GetLevelStars(levelId);
            bool unlocked = level == 1 || PlayerProgress.GetLevelStars($"{world}-{level - 1}") > 0;

            Button button = btn.GetComponent<Button>();
            if (button != null)
            {
                button.interactable = unlocked;
                int capturedWorld = world;
                int capturedLevel = level;
                button.onClick.AddListener(() => OnLevelClicked(capturedWorld, capturedLevel));
            }
        }

        private void OnLevelClicked(int world, int level)
        {
            string levelId = $"{world}-{level}";
            PlayerPrefs.SetString("CurrentLevel", levelId);
            PlayerPrefs.Save();
            SceneLoader.LoadGameplay();
        }

        private void OnBackClicked()
        {
            if (levelSelectPanel != null && levelSelectPanel.activeSelf)
            {
                levelSelectPanel.SetActive(false);
                selectedWorld = -1;
            }
            else
            {
                SceneLoader.LoadMainMenu();
            }
        }

        private void OnDestroy()
        {
            if (backButton != null)
                backButton.onClick.RemoveListener(OnBackClicked);
        }
    }

    /// <summary>
    /// Individual world node on the map (visual representation of a world).
    /// </summary>
    public class WorldNodeUI : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI nameText;
        [SerializeField] private TextMeshProUGUI starsText;
        [SerializeField] private Image lockIcon;
        [SerializeField] private Button button;
        [SerializeField] private CanvasGroup canvasGroup;

        public System.Action OnClicked;

        public void Setup(int worldNumber, bool unlocked, int stars, int maxStars)
        {
            if (lockIcon != null)
                lockIcon.gameObject.SetActive(!unlocked);

            if (starsText != null)
                starsText.text = $"{stars}/{maxStars}";

            if (canvasGroup != null)
                canvasGroup.alpha = unlocked ? 1f : 0.5f;

            if (button != null)
            {
                button.interactable = unlocked;
                button.onClick.RemoveAllListeners();
                button.onClick.AddListener(() => OnClicked?.Invoke());
            }
        }
    }
}
