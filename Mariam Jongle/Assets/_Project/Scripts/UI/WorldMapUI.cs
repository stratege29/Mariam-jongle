using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;
using MariamJongle.Core;
using MariamJongle.Data;
using System.Collections.Generic;

namespace MariamJongle.UI
{
    /// <summary>
    /// World Map screen: vertical scrollable map of 6 Ivorian cities.
    /// Bottom = Abidjan (World 1), Top = San Pedro (World 6).
    /// Tap a world to open the level select modal with 16 levels in a grid.
    /// </summary>
    public class WorldMapUI : MonoBehaviour
    {
        [Header("World Scroll")]
        [SerializeField] private ScrollRect worldScrollRect;
        [SerializeField] private WorldNodeUI[] worldNodes;

        [Header("Level Select Modal")]
        [SerializeField] private CanvasGroup levelSelectOverlay;
        [SerializeField] private RectTransform levelSelectPanel;
        [SerializeField] private TextMeshProUGUI worldTitleText;
        [SerializeField] private TextMeshProUGUI worldDescriptionText;
        [SerializeField] private Transform levelGridContainer;
        [SerializeField] private GameObject levelNodePrefab;
        [SerializeField] private Button closeLevelSelectButton;

        [Header("Player Info (Header)")]
        [SerializeField] private CanvasGroup headerCanvasGroup;
        [SerializeField] private TextMeshProUGUI totalStarsText;
        [SerializeField] private TextMeshProUGUI caurisText;

        [Header("Back Button")]
        [SerializeField] private Button backButton;

        [Header("Data")]
        [SerializeField] private LevelDatabase levelDatabase;

        [Header("World Config")]
        [SerializeField] private int[] worldUnlockStars = { 0, 20, 50, 90, 140, 200 };

        [Header("Animation")]
        [SerializeField] private float nodeStaggerDelay = 0.1f;
        [SerializeField] private float nodeAnimDuration = 0.3f;
        [SerializeField] private float levelNodeStaggerDelay = 0.04f;

        [Header("Font Config")]
        [SerializeField] private UIFontConfig fontConfig;

        private static readonly string[] WorldNames =
            { "Abidjan", "Yamoussoukro", "Bouak\u00e9", "Korhogo", "Man", "San Pedro" };
        private static readonly string[] WorldDescriptions =
            { "Plateau \u2192 Pont HKB", "Vers la Basilique", "Le Grand March\u00e9", "Masque S\u00e9noufo", "Les 18 Montagnes", "Le Port" };

        private int selectedWorld = -1;
        private bool levelSelectOpen;
        private Sequence openSequence;
        private Sequence levelSelectSequence;
        private float levelSelectPanelTargetY;
        private bool targetsCached;
        private readonly List<GameObject> spawnedLevelNodes = new List<GameObject>();

        // ==================== LIFECYCLE ====================

        private void Start()
        {
            CacheTargetPositions();
            SetupButtons();
            HideLevelSelectImmediate();
            UpdatePlayerInfo();
            UpdateWorldStates();
            PlayOpenAnimation();
        }

        private void CacheTargetPositions()
        {
            if (targetsCached) return;
            if (levelSelectPanel != null)
                levelSelectPanelTargetY = levelSelectPanel.anchoredPosition.y;
            targetsCached = true;
        }

        private void SetupButtons()
        {
            if (backButton != null)
                backButton.onClick.AddListener(OnBackClicked);
            if (closeLevelSelectButton != null)
                closeLevelSelectButton.onClick.AddListener(CloseLevelSelect);
        }

        // ==================== PLAYER INFO ====================

        private void UpdatePlayerInfo()
        {
            int totalStars = PlayerProgress.GetTotalStars();

            if (totalStarsText != null)
                totalStarsText.text = $"{totalStars}";

            if (caurisText != null)
                caurisText.text = $"{PlayerProgress.GetCauris():N0}";

            if (fontConfig != null)
            {
                fontConfig.ApplyScoreStyle(totalStarsText);
                fontConfig.ApplyLabelStyle(caurisText);
            }
        }

        // ==================== WORLD STATES ====================

        private void UpdateWorldStates()
        {
            int totalStars = PlayerProgress.GetTotalStars();

            for (int i = 0; i < worldNodes.Length && i < 6; i++)
            {
                if (worldNodes[i] == null) continue;

                bool unlocked = i < worldUnlockStars.Length && totalStars >= worldUnlockStars[i];
                int worldNumber = i + 1;
                int worldStars = PlayerProgress.GetWorldStars(worldNumber);
                int maxStars = GetMaxStarsForWorld(worldNumber);
                string worldName = i < WorldNames.Length ? WorldNames[i] : $"Monde {worldNumber}";
                string description = i < WorldDescriptions.Length ? WorldDescriptions[i] : "";
                int starsToUnlock = i < worldUnlockStars.Length ? worldUnlockStars[i] : 999;

                worldNodes[i].Setup(worldNumber, worldName, description, unlocked,
                    worldStars, maxStars, starsToUnlock);

                int capturedIndex = i;
                worldNodes[i].OnClicked = () => OnWorldSelected(capturedIndex);
            }
        }

        private int GetMaxStarsForWorld(int worldNumber)
        {
            if (levelDatabase != null)
                return levelDatabase.GetMaxStarsForWorld(worldNumber);
            return 48; // fallback: 16 levels * 3 stars
        }

        // ==================== OPEN ANIMATION ====================

        private void PlayOpenAnimation()
        {
            openSequence?.Kill();
            openSequence = DOTween.Sequence().SetUpdate(true);

            // Header fade in
            if (headerCanvasGroup != null)
            {
                headerCanvasGroup.alpha = 0f;
                openSequence.Append(headerCanvasGroup.DOFade(1f, 0.2f).SetEase(Ease.OutQuad));
            }

            // World nodes staggered entrance (bottom to top)
            for (int i = 0; i < worldNodes.Length; i++)
            {
                if (worldNodes[i] == null) continue;

                CanvasGroup cg = worldNodes[i].GetComponent<CanvasGroup>();
                RectTransform rt = worldNodes[i].GetComponent<RectTransform>();

                if (cg != null) cg.alpha = 0f;

                float delay = nodeStaggerDelay * i;
                bool fromLeft = i % 2 == 0;
                float offsetX = fromLeft ? -300f : 300f;

                if (rt != null)
                {
                    float targetX = rt.anchoredPosition.x;
                    rt.anchoredPosition = new Vector2(targetX + offsetX, rt.anchoredPosition.y);

                    openSequence.Insert(0.2f + delay,
                        rt.DOAnchorPosX(targetX, nodeAnimDuration).SetEase(Ease.OutBack));
                }

                if (cg != null)
                {
                    openSequence.Insert(0.2f + delay,
                        cg.DOFade(1f, nodeAnimDuration * 0.6f).SetEase(Ease.OutQuad));
                }
            }

            // Auto-scroll to current world
            openSequence.AppendCallback(ScrollToCurrentWorld);
        }

        private void ScrollToCurrentWorld()
        {
            if (worldScrollRect == null || worldNodes.Length == 0) return;

            // Find the highest unlocked world with incomplete stars
            int totalStars = PlayerProgress.GetTotalStars();
            int targetWorld = 0;

            for (int i = 0; i < worldNodes.Length && i < worldUnlockStars.Length; i++)
            {
                if (totalStars >= worldUnlockStars[i])
                {
                    int worldStars = PlayerProgress.GetWorldStars(i + 1);
                    if (worldStars < GetMaxStarsForWorld(i + 1))
                        targetWorld = i;
                }
            }

            // Scroll to that world node (0 = bottom, 1 = top in vertical scroll)
            if (worldNodes.Length > 1)
            {
                float normalizedPos = (float)targetWorld / (worldNodes.Length - 1);
                DOTween.To(() => worldScrollRect.verticalNormalizedPosition,
                    v => worldScrollRect.verticalNormalizedPosition = v,
                    normalizedPos, 0.5f).SetEase(Ease.InOutQuad).SetUpdate(true);
            }
        }

        // ==================== WORLD SELECTION ====================

        private void OnWorldSelected(int worldIndex)
        {
            if (levelSelectOpen) return;

            int totalStars = PlayerProgress.GetTotalStars();
            if (worldIndex >= worldUnlockStars.Length || totalStars < worldUnlockStars[worldIndex])
            {
                // Locked world: shake the node
                if (worldIndex < worldNodes.Length && worldNodes[worldIndex] != null)
                {
                    RectTransform rt = worldNodes[worldIndex].GetComponent<RectTransform>();
                    if (rt != null)
                    {
                        rt.DOKill(true);
                        rt.DOShakeAnchorPos(0.3f, new Vector2(15f, 0f), 10, 90f)
                            .SetUpdate(true);
                    }
                }
                return;
            }

            // Punch scale on the selected node
            if (worldNodes[worldIndex] != null)
            {
                Transform nodeTransform = worldNodes[worldIndex].transform;
                nodeTransform.DOKill(true);
                nodeTransform.DOPunchScale(Vector3.one * -0.05f, 0.2f, 6)
                    .SetUpdate(true);
            }

            selectedWorld = worldIndex;
            ShowLevelSelect(worldIndex + 1);
        }

        // ==================== LEVEL SELECT MODAL ====================

        private void ShowLevelSelect(int worldNumber)
        {
            levelSelectOpen = true;
            CacheTargetPositions();

            // Set title
            if (worldTitleText != null)
            {
                string name = worldNumber <= WorldNames.Length
                    ? WorldNames[worldNumber - 1] : $"Monde {worldNumber}";
                worldTitleText.text = $"MONDE {worldNumber} - {name.ToUpper()}";
            }

            // Set description
            if (worldDescriptionText != null)
            {
                string desc = worldNumber <= WorldDescriptions.Length
                    ? WorldDescriptions[worldNumber - 1] : "";
                worldDescriptionText.text = desc;
            }

            // Populate level grid
            PopulateLevelGrid(worldNumber);

            // Animate in
            levelSelectSequence?.Kill();
            levelSelectSequence = DOTween.Sequence().SetUpdate(true);

            // Overlay fade in
            if (levelSelectOverlay != null)
            {
                levelSelectOverlay.gameObject.SetActive(true);
                levelSelectOverlay.alpha = 0f;
                levelSelectOverlay.blocksRaycasts = true;
                levelSelectSequence.Append(
                    levelSelectOverlay.DOFade(1f, 0.2f).SetEase(Ease.OutQuad));
            }

            // Panel slide from bottom
            if (levelSelectPanel != null)
            {
                levelSelectPanel.gameObject.SetActive(true);
                levelSelectPanel.anchoredPosition = new Vector2(
                    levelSelectPanel.anchoredPosition.x, levelSelectPanelTargetY - 600f);
                levelSelectSequence.Join(
                    levelSelectPanel.DOAnchorPosY(levelSelectPanelTargetY, 0.35f)
                        .SetEase(Ease.OutBack));
            }

            // Staggered scale-in for level nodes
            for (int i = 0; i < spawnedLevelNodes.Count; i++)
            {
                GameObject node = spawnedLevelNodes[i];
                if (node == null) continue;

                node.transform.localScale = Vector3.zero;
                float delay = levelNodeStaggerDelay * i;
                levelSelectSequence.Insert(0.2f + delay,
                    node.transform.DOScale(1f, 0.2f).SetEase(Ease.OutBack));
            }
        }

        private void PopulateLevelGrid(int worldNumber)
        {
            // Clear previous
            ClearLevelNodes();

            // Get levels from database, fallback to hardcoded 16
            List<LevelData> levels = null;
            if (levelDatabase != null)
                levels = levelDatabase.GetLevelsForWorld(worldNumber);

            int levelCount = levels != null && levels.Count > 0 ? levels.Count : 16;

            for (int i = 0; i < levelCount; i++)
            {
                if (levelNodePrefab == null || levelGridContainer == null) break;

                GameObject nodeObj = Instantiate(levelNodePrefab, levelGridContainer);
                spawnedLevelNodes.Add(nodeObj);

                int levelIndex = i + 1;
                string levelId = $"{worldNumber}-{levelIndex}";
                int stars = PlayerProgress.GetLevelStars(levelId);
                bool unlocked = levelIndex == 1 ||
                    PlayerProgress.GetLevelStars($"{worldNumber}-{levelIndex - 1}") > 0;

                LevelData levelData = levels != null && i < levels.Count ? levels[i] : null;
                bool isBoss = levelIndex == 16;

                // Configure the level node
                LevelNodeUI nodeUI = nodeObj.GetComponent<LevelNodeUI>();
                if (nodeUI != null)
                {
                    nodeUI.Setup(levelIndex, levelId, stars, unlocked, isBoss, levelData);
                    int capturedWorld = worldNumber;
                    int capturedLevel = levelIndex;
                    nodeUI.OnClicked = () => OnLevelClicked(capturedWorld, capturedLevel);
                }
                else
                {
                    // Fallback: basic button setup (if no LevelNodeUI component)
                    SetupFallbackLevelButton(nodeObj, worldNumber, levelIndex, stars, unlocked);
                }
            }
        }

        private void SetupFallbackLevelButton(GameObject nodeObj, int world, int level, int stars, bool unlocked)
        {
            TextMeshProUGUI text = nodeObj.GetComponentInChildren<TextMeshProUGUI>();
            if (text != null) text.text = $"{level}";

            Button button = nodeObj.GetComponent<Button>();
            if (button != null)
            {
                button.interactable = unlocked;
                int capturedWorld = world;
                int capturedLevel = level;
                button.onClick.AddListener(() => OnLevelClicked(capturedWorld, capturedLevel));
            }

            CanvasGroup cg = nodeObj.GetComponent<CanvasGroup>();
            if (cg != null)
                cg.alpha = unlocked ? 1f : 0.4f;
        }

        private void ClearLevelNodes()
        {
            foreach (GameObject node in spawnedLevelNodes)
            {
                if (node != null)
                {
                    node.transform.DOKill();
                    Destroy(node);
                }
            }
            spawnedLevelNodes.Clear();
        }

        private void CloseLevelSelect()
        {
            if (!levelSelectOpen) return;

            levelSelectSequence?.Kill();
            levelSelectSequence = DOTween.Sequence().SetUpdate(true);

            // Panel slide out
            if (levelSelectPanel != null)
            {
                levelSelectSequence.Append(
                    levelSelectPanel.DOAnchorPosY(levelSelectPanelTargetY - 600f, 0.25f)
                        .SetEase(Ease.InBack));
                levelSelectSequence.AppendCallback(() =>
                    levelSelectPanel.gameObject.SetActive(false));
            }

            // Overlay fade out
            if (levelSelectOverlay != null)
            {
                levelSelectSequence.Join(
                    levelSelectOverlay.DOFade(0f, 0.2f).SetEase(Ease.InQuad));
                levelSelectSequence.AppendCallback(() =>
                {
                    levelSelectOverlay.blocksRaycasts = false;
                    levelSelectOverlay.gameObject.SetActive(false);
                });
            }

            levelSelectSequence.AppendCallback(() =>
            {
                levelSelectOpen = false;
                selectedWorld = -1;
                ClearLevelNodes();
            });
        }

        private void HideLevelSelectImmediate()
        {
            if (levelSelectOverlay != null)
            {
                levelSelectOverlay.alpha = 0f;
                levelSelectOverlay.blocksRaycasts = false;
                levelSelectOverlay.gameObject.SetActive(false);
            }
            if (levelSelectPanel != null)
                levelSelectPanel.gameObject.SetActive(false);
        }

        // ==================== LEVEL CLICK ====================

        private void OnLevelClicked(int world, int level)
        {
            string levelId = $"{world}-{level}";
            PlayerPrefs.SetString("CurrentLevel", levelId);
            PlayerPrefs.Save();

            // Quick fade out then load
            levelSelectSequence?.Kill();
            openSequence?.Kill();

            if (levelSelectOverlay != null)
            {
                levelSelectOverlay.DOFade(1f, 0.15f).SetUpdate(true)
                    .OnComplete(() => SceneLoader.LoadGameplay());
            }
            else
            {
                SceneLoader.LoadGameplay();
            }
        }

        // ==================== BACK BUTTON ====================

        private void OnBackClicked()
        {
            if (levelSelectOpen)
            {
                CloseLevelSelect();
            }
            else
            {
                // Fade out then go to main menu
                openSequence?.Kill();
                if (headerCanvasGroup != null)
                {
                    headerCanvasGroup.DOFade(0f, 0.2f).SetUpdate(true)
                        .OnComplete(() => SceneLoader.LoadMainMenu());
                }
                else
                {
                    SceneLoader.LoadMainMenu();
                }
            }
        }

        // ==================== CLEANUP ====================

        private void OnDestroy()
        {
            openSequence?.Kill();
            levelSelectSequence?.Kill();

            if (backButton != null)
                backButton.onClick.RemoveListener(OnBackClicked);
            if (closeLevelSelectButton != null)
                closeLevelSelectButton.onClick.RemoveListener(CloseLevelSelect);

            ClearLevelNodes();
        }
    }

    /// <summary>
    /// Individual world node on the scrollable map.
    /// Shows city name, star progress bar, lock state.
    /// </summary>
    public class WorldNodeUI : MonoBehaviour
    {
        [Header("Text")]
        [SerializeField] private TextMeshProUGUI nameText;
        [SerializeField] private TextMeshProUGUI descriptionText;
        [SerializeField] private TextMeshProUGUI starsText;
        [SerializeField] private TextMeshProUGUI unlockRequirementText;

        [Header("Visuals")]
        [SerializeField] private Image lockIcon;
        [SerializeField] private Image progressFill;
        [SerializeField] private Image worldIcon;
        [SerializeField] private Image backgroundImage;

        [Header("Interaction")]
        [SerializeField] private Button button;
        [SerializeField] private CanvasGroup canvasGroup;

        [Header("Colors")]
        [SerializeField] private Color unlockedBgColor = new Color(0.15f, 0.15f, 0.25f, 0.9f);
        [SerializeField] private Color lockedBgColor = new Color(0.1f, 0.1f, 0.1f, 0.7f);
        [SerializeField] private Color progressColor = new Color(1f, 0.84f, 0f, 1f);

        public System.Action OnClicked;

        public void Setup(int worldNumber, string worldName, string description,
            bool unlocked, int stars, int maxStars, int starsToUnlock)
        {
            // Name
            if (nameText != null)
                nameText.text = $"MONDE {worldNumber} - {worldName.ToUpper()}";

            // Description
            if (descriptionText != null)
                descriptionText.text = description;

            // Stars
            if (starsText != null)
                starsText.text = $"{stars}/{maxStars}";

            // Progress bar
            if (progressFill != null)
            {
                float fill = maxStars > 0 ? (float)stars / maxStars : 0f;
                progressFill.fillAmount = fill;
                progressFill.color = progressColor;
            }

            // Lock state
            if (lockIcon != null)
                lockIcon.gameObject.SetActive(!unlocked);

            if (unlockRequirementText != null)
            {
                unlockRequirementText.gameObject.SetActive(!unlocked);
                if (!unlocked)
                    unlockRequirementText.text = $"{starsToUnlock} \u2605 pour d\u00e9bloquer";
            }

            // Alpha
            if (canvasGroup != null)
                canvasGroup.alpha = unlocked ? 1f : 0.5f;

            // Background color
            if (backgroundImage != null)
                backgroundImage.color = unlocked ? unlockedBgColor : lockedBgColor;

            // Button
            if (button != null)
            {
                button.onClick.RemoveAllListeners();
                button.onClick.AddListener(() => OnClicked?.Invoke());
            }
        }
    }

    /// <summary>
    /// Individual level node in the level select grid.
    /// Shows level number, 3 stars, objective type, boss badge.
    /// </summary>
    public class LevelNodeUI : MonoBehaviour
    {
        [Header("Text")]
        [SerializeField] private TextMeshProUGUI levelNumberText;
        [SerializeField] private TextMeshProUGUI levelNameText;

        [Header("Stars")]
        [SerializeField] private Image star1;
        [SerializeField] private Image star2;
        [SerializeField] private Image star3;

        [Header("Visuals")]
        [SerializeField] private Image objectiveIcon;
        [SerializeField] private GameObject bossFrame;
        [SerializeField] private Image backgroundImage;
        [SerializeField] private GameObject lockOverlay;

        [Header("Interaction")]
        [SerializeField] private Button button;
        [SerializeField] private CanvasGroup canvasGroup;

        [Header("Colors")]
        [SerializeField] private Color starEarnedColor = new Color(1f, 0.84f, 0f, 1f);
        [SerializeField] private Color starEmptyColor = new Color(0.3f, 0.3f, 0.3f, 0.4f);
        [SerializeField] private Color unlockedBgColor = new Color(0.2f, 0.2f, 0.35f, 1f);
        [SerializeField] private Color lockedBgColor = new Color(0.12f, 0.12f, 0.12f, 0.8f);
        [SerializeField] private Color completedBgColor = new Color(0.1f, 0.25f, 0.1f, 1f);
        [SerializeField] private Color bossBgColor = new Color(0.35f, 0.1f, 0.1f, 1f);

        public System.Action OnClicked;

        private Image[] Stars => new[] { star1, star2, star3 };

        public void Setup(int levelIndex, string levelId, int starsEarned,
            bool unlocked, bool isBoss, LevelData levelData)
        {
            // Level number
            if (levelNumberText != null)
                levelNumberText.text = isBoss ? "BOSS" : $"{levelIndex}";

            // Level name (from LevelData if available)
            if (levelNameText != null)
            {
                if (levelData != null && !string.IsNullOrEmpty(levelData.levelName))
                    levelNameText.text = levelData.levelName;
                else
                    levelNameText.text = "";
            }

            // Stars
            Image[] stars = Stars;
            for (int i = 0; i < stars.Length; i++)
            {
                if (stars[i] != null)
                    stars[i].color = i < starsEarned ? starEarnedColor : starEmptyColor;
            }

            // Boss frame
            if (bossFrame != null)
                bossFrame.SetActive(isBoss);

            // Lock overlay
            if (lockOverlay != null)
                lockOverlay.SetActive(!unlocked);

            // Background
            if (backgroundImage != null)
            {
                if (!unlocked)
                    backgroundImage.color = lockedBgColor;
                else if (isBoss)
                    backgroundImage.color = bossBgColor;
                else if (starsEarned > 0)
                    backgroundImage.color = completedBgColor;
                else
                    backgroundImage.color = unlockedBgColor;
            }

            // Alpha
            if (canvasGroup != null)
                canvasGroup.alpha = unlocked ? 1f : 0.4f;

            // Button
            if (button != null)
            {
                button.interactable = unlocked;
                button.onClick.RemoveAllListeners();
                if (unlocked)
                    button.onClick.AddListener(() => OnClicked?.Invoke());
            }
        }
    }
}
