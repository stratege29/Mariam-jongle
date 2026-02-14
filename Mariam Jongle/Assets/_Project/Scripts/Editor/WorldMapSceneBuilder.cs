#if UNITY_EDITOR
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEditor;
using UnityEditor.SceneManagement;
using TMPro;
using MariamJongle.UI;

namespace MariamJongle.Editor
{
    /// <summary>
    /// Editor tool that builds the entire WorldMap scene hierarchy + prefabs.
    /// Run via: MariamJongle > Build WorldMap Scene
    /// </summary>
    public static class WorldMapSceneBuilder
    {
        // ==================== COLORS ====================
        private static readonly Color BG_DARK = new Color(0.06f, 0.06f, 0.12f, 1f);
        private static readonly Color HEADER_BG = new Color(0.08f, 0.08f, 0.16f, 0.95f);
        private static readonly Color OVERLAY_COLOR = new Color(0f, 0f, 0f, 0.75f);
        private static readonly Color PANEL_BG = new Color(0.1f, 0.1f, 0.2f, 0.98f);
        private static readonly Color NODE_UNLOCKED = new Color(0.15f, 0.15f, 0.25f, 0.9f);
        private static readonly Color NODE_LOCKED = new Color(0.1f, 0.1f, 0.1f, 0.7f);
        private static readonly Color GOLD = new Color(1f, 0.84f, 0f, 1f);
        private static readonly Color PROGRESS_BG = new Color(0.2f, 0.2f, 0.2f, 0.6f);
        private static readonly Color STAR_EMPTY = new Color(0.3f, 0.3f, 0.3f, 0.4f);
        private static readonly Color LEVEL_UNLOCKED_BG = new Color(0.2f, 0.2f, 0.35f, 1f);
        private static readonly Color LEVEL_LOCKED_BG = new Color(0.12f, 0.12f, 0.12f, 0.8f);
        private static readonly Color BOSS_BG = new Color(0.35f, 0.1f, 0.1f, 1f);
        private static readonly Color CLOSE_BTN = new Color(0.8f, 0.2f, 0.2f, 1f);

        private static readonly string[] WORLD_NAMES =
            { "Abidjan", "Yamoussoukro", "Bouak\u00e9", "Korhogo", "Man", "San Pedro" };
        private static readonly Color[] WORLD_COLORS =
        {
            new Color(0.18f, 0.35f, 0.58f, 0.9f), // Abidjan - bleu ocean
            new Color(0.45f, 0.30f, 0.15f, 0.9f), // Yamoussoukro - terre/marron
            new Color(0.20f, 0.45f, 0.20f, 0.9f), // Bouake - vert marche
            new Color(0.50f, 0.25f, 0.10f, 0.9f), // Korhogo - ocre masque
            new Color(0.15f, 0.40f, 0.15f, 0.9f), // Man - vert montagne
            new Color(0.10f, 0.30f, 0.50f, 0.9f), // San Pedro - bleu port
        };

        // ==================== MENU ENTRY ====================

        [MenuItem("Mariam Jongle/Setup WorldMap Scene", false, 101)]
        public static void BuildWorldMapScene()
        {
            string scenePath = "Assets/_Project/Scenes/WorldMap.unity";

            if (!EditorUtility.DisplayDialog("Setup WorldMap Scene",
                "This will rebuild the entire WorldMap scene hierarchy and create the LevelNode prefab.\n\n" +
                "The WorldMap scene will be opened and its contents replaced.",
                "Continue", "Cancel"))
                return;

            Scene scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);

            // Clear scene
            foreach (GameObject go in scene.GetRootGameObjects())
                Object.DestroyImmediate(go);

            // Build hierarchy
            BuildCamera();
            BuildEventSystem();
            GameObject canvas = BuildCanvas();
            GameObject background = BuildBackground(canvas.transform);
            GameObject header = BuildHeader(canvas.transform);
            GameObject scrollView = BuildWorldScrollView(canvas.transform);
            WorldNodeUI[] worldNodes = BuildWorldNodes(scrollView.transform.Find("Viewport/Content"));

            // Build level select modal (overlay + panel)
            GameObject overlay = BuildLevelSelectOverlay(canvas.transform);
            GameObject levelPanel = BuildLevelSelectPanel(canvas.transform);

            // Build LevelNode prefab
            GameObject levelNodePrefab = BuildLevelNodePrefab();

            // Wire up WorldMapUI
            WorldMapUI worldMapUI = canvas.AddComponent<WorldMapUI>();
            SerializedObject so = new SerializedObject(worldMapUI);

            so.FindProperty("worldScrollRect").objectReferenceValue =
                scrollView.GetComponent<ScrollRect>();
            SetWorldNodesArray(so, worldNodes);
            so.FindProperty("levelSelectOverlay").objectReferenceValue =
                overlay.GetComponent<CanvasGroup>();
            so.FindProperty("levelSelectPanel").objectReferenceValue =
                levelPanel.GetComponent<RectTransform>();
            so.FindProperty("worldTitleText").objectReferenceValue =
                levelPanel.transform.Find("Title").GetComponent<TextMeshProUGUI>();
            so.FindProperty("worldDescriptionText").objectReferenceValue =
                levelPanel.transform.Find("Description").GetComponent<TextMeshProUGUI>();
            so.FindProperty("levelGridContainer").objectReferenceValue =
                levelPanel.transform.Find("LevelGrid/Viewport/Content");
            so.FindProperty("levelNodePrefab").objectReferenceValue = levelNodePrefab;
            so.FindProperty("closeLevelSelectButton").objectReferenceValue =
                levelPanel.transform.Find("CloseButton").GetComponent<Button>();
            so.FindProperty("headerCanvasGroup").objectReferenceValue =
                header.GetComponent<CanvasGroup>();
            so.FindProperty("totalStarsText").objectReferenceValue =
                header.transform.Find("StarsContainer/StarsValue").GetComponent<TextMeshProUGUI>();
            so.FindProperty("caurisText").objectReferenceValue =
                header.transform.Find("CaurisContainer/CaurisValue").GetComponent<TextMeshProUGUI>();
            so.FindProperty("backButton").objectReferenceValue =
                header.transform.Find("BackButton").GetComponent<Button>();

            // Auto-find LevelDatabase ScriptableObject
            string[] dbGuids = AssetDatabase.FindAssets("t:LevelDatabase");
            if (dbGuids.Length > 0)
            {
                string dbPath = AssetDatabase.GUIDToAssetPath(dbGuids[0]);
                var levelDb = AssetDatabase.LoadAssetAtPath<MariamJongle.Data.LevelDatabase>(dbPath);
                so.FindProperty("levelDatabase").objectReferenceValue = levelDb;
                Debug.Log($"[WorldMapSceneBuilder] Auto-assigned LevelDatabase from {dbPath}");
            }
            else
            {
                Debug.LogWarning("[WorldMapSceneBuilder] No LevelDatabase asset found. " +
                    "Assign it manually in the WorldMapUI Inspector.");
            }

            // Auto-find UIFontConfig ScriptableObject
            string[] fontGuids = AssetDatabase.FindAssets("t:UIFontConfig");
            if (fontGuids.Length > 0)
            {
                string fontPath = AssetDatabase.GUIDToAssetPath(fontGuids[0]);
                var fontConfig = AssetDatabase.LoadAssetAtPath<MariamJongle.Data.UIFontConfig>(fontPath);
                so.FindProperty("fontConfig").objectReferenceValue = fontConfig;
                Debug.Log($"[WorldMapSceneBuilder] Auto-assigned UIFontConfig from {fontPath}");
            }

            so.ApplyModifiedProperties();

            // Save
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);

            Debug.Log("[WorldMapSceneBuilder] Scene built successfully! " +
                      "Prefab saved at Assets/_Project/Prefabs/UI/LevelNode.prefab");
        }

        // ==================== CAMERA ====================

        private static void BuildCamera()
        {
            GameObject camGo = new GameObject("Main Camera");
            Camera cam = camGo.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = BG_DARK;
            cam.orthographic = true;
            cam.orthographicSize = 5f;
            camGo.tag = "MainCamera";
        }

        // ==================== EVENT SYSTEM ====================

        private static void BuildEventSystem()
        {
            GameObject esGo = new GameObject("EventSystem");
            esGo.AddComponent<UnityEngine.EventSystems.EventSystem>();
            esGo.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
        }

        // ==================== CANVAS ====================

        private static GameObject BuildCanvas()
        {
            GameObject canvasGo = new GameObject("WorldMapCanvas");
            Canvas canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 0;

            CanvasScaler scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080, 1920);
            scaler.matchWidthOrHeight = 0.5f;

            canvasGo.AddComponent<GraphicRaycaster>();

            return canvasGo;
        }

        // ==================== BACKGROUND ====================

        private static GameObject BuildBackground(Transform parent)
        {
            GameObject bg = CreateUIElement("Background", parent);
            StretchFull(bg);
            Image bgImg = bg.AddComponent<Image>();
            bgImg.color = BG_DARK;
            bgImg.raycastTarget = false;
            return bg;
        }

        // ==================== HEADER ====================

        private static GameObject BuildHeader(Transform parent)
        {
            // Header container (top anchored, 160px high)
            GameObject header = CreateUIElement("Header", parent);
            RectTransform hrt = header.GetComponent<RectTransform>();
            hrt.anchorMin = new Vector2(0, 1);
            hrt.anchorMax = new Vector2(1, 1);
            hrt.pivot = new Vector2(0.5f, 1);
            hrt.anchoredPosition = Vector2.zero;
            hrt.sizeDelta = new Vector2(0, 160);

            Image hBg = header.AddComponent<Image>();
            hBg.color = HEADER_BG;
            hBg.raycastTarget = true;

            CanvasGroup hCg = header.AddComponent<CanvasGroup>();

            // Add horizontal layout
            HorizontalLayoutGroup hlg = header.AddComponent<HorizontalLayoutGroup>();
            hlg.padding = new RectOffset(40, 40, 30, 20);
            hlg.spacing = 30;
            hlg.childAlignment = TextAnchor.MiddleCenter;
            hlg.childForceExpandWidth = false;
            hlg.childForceExpandHeight = false;
            hlg.childControlWidth = false;
            hlg.childControlHeight = true;

            // Back button
            GameObject backBtn = CreateUIElement("BackButton", header.transform);
            RectTransform backRt = backBtn.GetComponent<RectTransform>();
            backRt.sizeDelta = new Vector2(80, 80);
            Image backBg = backBtn.AddComponent<Image>();
            backBg.color = new Color(0.3f, 0.3f, 0.4f, 0.8f);
            Button backButton = backBtn.AddComponent<Button>();
            ColorBlock backColors = backButton.colors;
            backColors.normalColor = new Color(0.3f, 0.3f, 0.4f, 0.8f);
            backColors.highlightedColor = new Color(0.4f, 0.4f, 0.5f, 0.9f);
            backColors.pressedColor = new Color(0.2f, 0.2f, 0.3f, 1f);
            backButton.colors = backColors;

            GameObject backLabel = CreateUIElement("Label", backBtn.transform);
            TextMeshProUGUI backText = backLabel.AddComponent<TextMeshProUGUI>();
            backText.text = "<";
            backText.fontSize = 40;
            backText.alignment = TextAlignmentOptions.Center;
            backText.color = Color.white;
            StretchFull(backLabel);

            // Stars container
            GameObject starsContainer = CreateUIElement("StarsContainer", header.transform);
            RectTransform starsRt = starsContainer.GetComponent<RectTransform>();
            starsRt.sizeDelta = new Vector2(200, 80);
            HorizontalLayoutGroup starsHlg = starsContainer.AddComponent<HorizontalLayoutGroup>();
            starsHlg.spacing = 8;
            starsHlg.childAlignment = TextAnchor.MiddleCenter;
            starsHlg.childForceExpandWidth = false;
            starsHlg.childControlWidth = false;

            GameObject starsIcon = CreateUIElement("StarsIcon", starsContainer.transform);
            starsIcon.GetComponent<RectTransform>().sizeDelta = new Vector2(40, 40);
            TextMeshProUGUI starIconTmp = starsIcon.AddComponent<TextMeshProUGUI>();
            starIconTmp.text = "\u2605";
            starIconTmp.fontSize = 36;
            starIconTmp.color = GOLD;
            starIconTmp.alignment = TextAlignmentOptions.Center;

            GameObject starsValue = CreateUIElement("StarsValue", starsContainer.transform);
            starsValue.GetComponent<RectTransform>().sizeDelta = new Vector2(120, 50);
            TextMeshProUGUI starsValueTmp = starsValue.AddComponent<TextMeshProUGUI>();
            starsValueTmp.text = "0";
            starsValueTmp.fontSize = 36;
            starsValueTmp.color = Color.white;
            starsValueTmp.alignment = TextAlignmentOptions.MidlineLeft;

            // Cauris container
            GameObject caurisContainer = CreateUIElement("CaurisContainer", header.transform);
            RectTransform caurisRt = caurisContainer.GetComponent<RectTransform>();
            caurisRt.sizeDelta = new Vector2(250, 80);
            HorizontalLayoutGroup caurisHlg = caurisContainer.AddComponent<HorizontalLayoutGroup>();
            caurisHlg.spacing = 8;
            caurisHlg.childAlignment = TextAnchor.MiddleCenter;
            caurisHlg.childForceExpandWidth = false;
            caurisHlg.childControlWidth = false;

            GameObject caurisIcon = CreateUIElement("CaurisIcon", caurisContainer.transform);
            caurisIcon.GetComponent<RectTransform>().sizeDelta = new Vector2(40, 40);
            TextMeshProUGUI caurisIconTmp = caurisIcon.AddComponent<TextMeshProUGUI>();
            caurisIconTmp.text = "\u25C9";
            caurisIconTmp.fontSize = 32;
            caurisIconTmp.color = GOLD;
            caurisIconTmp.alignment = TextAlignmentOptions.Center;

            GameObject caurisValue = CreateUIElement("CaurisValue", caurisContainer.transform);
            caurisValue.GetComponent<RectTransform>().sizeDelta = new Vector2(160, 50);
            TextMeshProUGUI caurisValueTmp = caurisValue.AddComponent<TextMeshProUGUI>();
            caurisValueTmp.text = "0";
            caurisValueTmp.fontSize = 32;
            caurisValueTmp.color = Color.white;
            caurisValueTmp.alignment = TextAlignmentOptions.MidlineLeft;

            return header;
        }

        // ==================== WORLD SCROLL VIEW ====================

        private static GameObject BuildWorldScrollView(Transform parent)
        {
            // ScrollView container
            GameObject scrollView = CreateUIElement("WorldScrollView", parent);
            RectTransform svRt = scrollView.GetComponent<RectTransform>();
            svRt.anchorMin = new Vector2(0, 0);
            svRt.anchorMax = new Vector2(1, 1);
            svRt.offsetMin = new Vector2(0, 0);       // bottom
            svRt.offsetMax = new Vector2(0, -160);     // top minus header height

            ScrollRect sr = scrollView.AddComponent<ScrollRect>();
            sr.horizontal = false;
            sr.vertical = true;
            sr.movementType = ScrollRect.MovementType.Elastic;
            sr.elasticity = 0.1f;
            sr.decelerationRate = 0.135f;
            sr.scrollSensitivity = 20f;

            Image scrollBg = scrollView.AddComponent<Image>();
            scrollBg.color = Color.clear;

            // Viewport
            GameObject viewport = CreateUIElement("Viewport", scrollView.transform);
            StretchFull(viewport);
            Image vpMask = viewport.AddComponent<Image>();
            vpMask.color = Color.white;
            vpMask.raycastTarget = true;
            Mask mask = viewport.AddComponent<Mask>();
            mask.showMaskGraphic = false;
            sr.viewport = viewport.GetComponent<RectTransform>();

            // Content
            GameObject content = CreateUIElement("Content", viewport.transform);
            RectTransform contentRt = content.GetComponent<RectTransform>();
            contentRt.anchorMin = new Vector2(0, 0);
            contentRt.anchorMax = new Vector2(1, 0);
            contentRt.pivot = new Vector2(0.5f, 0);
            contentRt.anchoredPosition = Vector2.zero;

            VerticalLayoutGroup vlg = content.AddComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(30, 30, 30, 30);
            vlg.spacing = 25;
            vlg.childAlignment = TextAnchor.LowerCenter;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;
            vlg.childControlWidth = true;
            vlg.childControlHeight = false;

            ContentSizeFitter csf = content.AddComponent<ContentSizeFitter>();
            csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            sr.content = contentRt;

            return scrollView;
        }

        // ==================== WORLD NODES (6) ====================

        private static WorldNodeUI[] BuildWorldNodes(Transform contentParent)
        {
            WorldNodeUI[] nodes = new WorldNodeUI[6];

            for (int i = 0; i < 6; i++)
            {
                nodes[i] = BuildSingleWorldNode(contentParent, i + 1, WORLD_NAMES[i], WORLD_COLORS[i]);
            }

            return nodes;
        }

        private static WorldNodeUI BuildSingleWorldNode(Transform parent, int worldNumber,
            string worldName, Color worldColor)
        {
            // Root node
            GameObject nodeGo = CreateUIElement($"WorldNode_{worldNumber}_{worldName}", parent);
            RectTransform nodeRt = nodeGo.GetComponent<RectTransform>();
            nodeRt.sizeDelta = new Vector2(0, 220);

            // Background
            Image nodeBg = nodeGo.AddComponent<Image>();
            nodeBg.color = worldColor;
            nodeBg.raycastTarget = true;

            // Round corners feel (slight transparency)
            // Button component
            Button nodeBtn = nodeGo.AddComponent<Button>();
            ColorBlock cb = nodeBtn.colors;
            cb.normalColor = Color.white;
            cb.highlightedColor = new Color(1f, 1f, 1f, 0.9f);
            cb.pressedColor = new Color(0.8f, 0.8f, 0.8f, 1f);
            nodeBtn.colors = cb;
            nodeBtn.targetGraphic = nodeBg;

            // CanvasGroup for animation
            CanvasGroup nodeCg = nodeGo.AddComponent<CanvasGroup>();

            // Layout element
            LayoutElement le = nodeGo.AddComponent<LayoutElement>();
            le.preferredHeight = 220;
            le.flexibleWidth = 1;

            // --- Content layout ---
            VerticalLayoutGroup nodeVlg = nodeGo.AddComponent<VerticalLayoutGroup>();
            nodeVlg.padding = new RectOffset(30, 30, 20, 20);
            nodeVlg.spacing = 8;
            nodeVlg.childAlignment = TextAnchor.MiddleLeft;
            nodeVlg.childForceExpandWidth = true;
            nodeVlg.childForceExpandHeight = false;
            nodeVlg.childControlWidth = true;
            nodeVlg.childControlHeight = false;

            // World name text
            GameObject nameTxtGo = CreateUIElement("NameText", nodeGo.transform);
            nameTxtGo.GetComponent<RectTransform>().sizeDelta = new Vector2(0, 50);
            TextMeshProUGUI nameTmp = nameTxtGo.AddComponent<TextMeshProUGUI>();
            nameTmp.text = $"MONDE {worldNumber} - {worldName.ToUpper()}";
            nameTmp.fontSize = 32;
            nameTmp.fontStyle = FontStyles.Bold;
            nameTmp.color = Color.white;
            nameTmp.alignment = TextAlignmentOptions.MidlineLeft;
            nameTmp.raycastTarget = false;

            // Description text
            GameObject descGo = CreateUIElement("DescriptionText", nodeGo.transform);
            descGo.GetComponent<RectTransform>().sizeDelta = new Vector2(0, 30);
            TextMeshProUGUI descTmp = descGo.AddComponent<TextMeshProUGUI>();
            descTmp.text = "";
            descTmp.fontSize = 20;
            descTmp.color = new Color(1f, 1f, 1f, 0.7f);
            descTmp.alignment = TextAlignmentOptions.MidlineLeft;
            descTmp.raycastTarget = false;

            // Stars row (horizontal: progress bar + star count)
            GameObject starsRow = CreateUIElement("StarsRow", nodeGo.transform);
            starsRow.GetComponent<RectTransform>().sizeDelta = new Vector2(0, 40);
            HorizontalLayoutGroup starsHlg = starsRow.AddComponent<HorizontalLayoutGroup>();
            starsHlg.spacing = 15;
            starsHlg.childAlignment = TextAnchor.MiddleLeft;
            starsHlg.childForceExpandWidth = false;
            starsHlg.childForceExpandHeight = true;
            starsHlg.childControlWidth = false;
            starsHlg.childControlHeight = true;

            // Progress bar background
            GameObject progressBg = CreateUIElement("ProgressBar", starsRow.transform);
            RectTransform progressBgRt = progressBg.GetComponent<RectTransform>();
            progressBgRt.sizeDelta = new Vector2(500, 20);
            Image progressBgImg = progressBg.AddComponent<Image>();
            progressBgImg.color = PROGRESS_BG;
            progressBgImg.raycastTarget = false;
            LayoutElement progressLe = progressBg.AddComponent<LayoutElement>();
            progressLe.preferredWidth = 500;
            progressLe.flexibleWidth = 1;

            // Progress fill (child of progress bar)
            GameObject progressFillGo = CreateUIElement("Fill", progressBg.transform);
            RectTransform fillRt = progressFillGo.GetComponent<RectTransform>();
            fillRt.anchorMin = new Vector2(0, 0);
            fillRt.anchorMax = new Vector2(1, 1);
            fillRt.offsetMin = Vector2.zero;
            fillRt.offsetMax = Vector2.zero;
            Image fillImg = progressFillGo.AddComponent<Image>();
            fillImg.color = GOLD;
            fillImg.type = Image.Type.Filled;
            fillImg.fillMethod = Image.FillMethod.Horizontal;
            fillImg.fillAmount = 0f;
            fillImg.raycastTarget = false;

            // Stars text (e.g. "12/48")
            GameObject starsTextGo = CreateUIElement("StarsText", starsRow.transform);
            starsTextGo.GetComponent<RectTransform>().sizeDelta = new Vector2(120, 30);
            TextMeshProUGUI starsTmp = starsTextGo.AddComponent<TextMeshProUGUI>();
            starsTmp.text = "0/48";
            starsTmp.fontSize = 22;
            starsTmp.color = GOLD;
            starsTmp.alignment = TextAlignmentOptions.MidlineLeft;
            starsTmp.raycastTarget = false;
            LayoutElement starsLe = starsTextGo.AddComponent<LayoutElement>();
            starsLe.preferredWidth = 120;

            // Unlock requirement text (hidden when unlocked)
            GameObject unlockGo = CreateUIElement("UnlockRequirement", nodeGo.transform);
            unlockGo.GetComponent<RectTransform>().sizeDelta = new Vector2(0, 30);
            TextMeshProUGUI unlockTmp = unlockGo.AddComponent<TextMeshProUGUI>();
            unlockTmp.text = "";
            unlockTmp.fontSize = 18;
            unlockTmp.color = new Color(1f, 0.6f, 0.6f, 0.8f);
            unlockTmp.alignment = TextAlignmentOptions.Center;
            unlockTmp.raycastTarget = false;
            unlockGo.SetActive(false);

            // Lock icon (positioned absolutely, not part of VerticalLayout)
            GameObject lockGo = CreateUIElement("LockIcon", nodeGo.transform);
            RectTransform lockRt = lockGo.GetComponent<RectTransform>();
            lockRt.anchorMin = new Vector2(1, 0.5f);
            lockRt.anchorMax = new Vector2(1, 0.5f);
            lockRt.pivot = new Vector2(1, 0.5f);
            lockRt.anchoredPosition = new Vector2(-30, 0);
            lockRt.sizeDelta = new Vector2(50, 50);
            Image lockImg = lockGo.AddComponent<Image>();
            lockImg.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Knob.psd");
            lockImg.color = new Color(1f, 1f, 1f, 0.8f);
            lockImg.raycastTarget = false;

            // Lock label (child of lock icon)
            GameObject lockLabelGo = CreateUIElement("LockLabel", lockGo.transform);
            StretchFull(lockLabelGo);
            TextMeshProUGUI lockTmp = lockLabelGo.AddComponent<TextMeshProUGUI>();
            lockTmp.text = "\uD83D\uDD12";
            lockTmp.fontSize = 24;
            lockTmp.color = Color.black;
            lockTmp.alignment = TextAlignmentOptions.Center;
            lockTmp.raycastTarget = false;

            // Wire up WorldNodeUI component
            WorldNodeUI nodeUI = nodeGo.AddComponent<WorldNodeUI>();
            SerializedObject so = new SerializedObject(nodeUI);
            so.FindProperty("nameText").objectReferenceValue = nameTmp;
            so.FindProperty("descriptionText").objectReferenceValue = descTmp;
            so.FindProperty("starsText").objectReferenceValue = starsTmp;
            so.FindProperty("unlockRequirementText").objectReferenceValue = unlockTmp;
            so.FindProperty("lockIcon").objectReferenceValue = lockImg;
            so.FindProperty("progressFill").objectReferenceValue = fillImg;
            so.FindProperty("backgroundImage").objectReferenceValue = nodeBg;
            so.FindProperty("button").objectReferenceValue = nodeBtn;
            so.FindProperty("canvasGroup").objectReferenceValue = nodeCg;
            so.FindProperty("unlockedBgColor").colorValue = worldColor;
            so.FindProperty("lockedBgColor").colorValue = NODE_LOCKED;
            so.ApplyModifiedProperties();

            return nodeUI;
        }

        // ==================== LEVEL SELECT OVERLAY ====================

        private static GameObject BuildLevelSelectOverlay(Transform parent)
        {
            GameObject overlay = CreateUIElement("LevelSelectOverlay", parent);
            StretchFull(overlay);

            Image overlayImg = overlay.AddComponent<Image>();
            overlayImg.color = OVERLAY_COLOR;
            overlayImg.raycastTarget = true;

            CanvasGroup cg = overlay.AddComponent<CanvasGroup>();
            cg.alpha = 0f;
            cg.blocksRaycasts = false;
            overlay.SetActive(false);

            return overlay;
        }

        // ==================== LEVEL SELECT PANEL ====================

        private static GameObject BuildLevelSelectPanel(Transform parent)
        {
            // Panel container (centered, 90% width, 75% height)
            GameObject panel = CreateUIElement("LevelSelectPanel", parent);
            RectTransform prt = panel.GetComponent<RectTransform>();
            prt.anchorMin = new Vector2(0.05f, 0.1f);
            prt.anchorMax = new Vector2(0.95f, 0.92f);
            prt.offsetMin = Vector2.zero;
            prt.offsetMax = Vector2.zero;

            Image panelBg = panel.AddComponent<Image>();
            panelBg.color = PANEL_BG;
            panelBg.raycastTarget = true;

            VerticalLayoutGroup panelVlg = panel.AddComponent<VerticalLayoutGroup>();
            panelVlg.padding = new RectOffset(25, 25, 20, 20);
            panelVlg.spacing = 15;
            panelVlg.childAlignment = TextAnchor.UpperCenter;
            panelVlg.childForceExpandWidth = true;
            panelVlg.childForceExpandHeight = false;
            panelVlg.childControlWidth = true;
            panelVlg.childControlHeight = false;

            // Title text
            GameObject titleGo = CreateUIElement("Title", panel.transform);
            titleGo.GetComponent<RectTransform>().sizeDelta = new Vector2(0, 60);
            TextMeshProUGUI titleTmp = titleGo.AddComponent<TextMeshProUGUI>();
            titleTmp.text = "MONDE 1 - ABIDJAN";
            titleTmp.fontSize = 36;
            titleTmp.fontStyle = FontStyles.Bold;
            titleTmp.color = GOLD;
            titleTmp.alignment = TextAlignmentOptions.Center;
            titleTmp.raycastTarget = false;

            // Description text
            GameObject descGo = CreateUIElement("Description", panel.transform);
            descGo.GetComponent<RectTransform>().sizeDelta = new Vector2(0, 35);
            TextMeshProUGUI descTmp = descGo.AddComponent<TextMeshProUGUI>();
            descTmp.text = "Plateau \u2192 Pont HKB";
            descTmp.fontSize = 22;
            descTmp.color = new Color(1f, 1f, 1f, 0.6f);
            descTmp.alignment = TextAlignmentOptions.Center;
            descTmp.raycastTarget = false;

            // Level grid (ScrollView with GridLayout)
            GameObject levelGrid = BuildLevelGrid(panel.transform);

            // Close button
            GameObject closeBtn = CreateUIElement("CloseButton", panel.transform);
            RectTransform closeBtnRt = closeBtn.GetComponent<RectTransform>();
            closeBtnRt.sizeDelta = new Vector2(200, 60);
            Image closeBtnBg = closeBtn.AddComponent<Image>();
            closeBtnBg.color = CLOSE_BTN;
            Button closeBtnComp = closeBtn.AddComponent<Button>();
            ColorBlock closeCb = closeBtnComp.colors;
            closeCb.normalColor = CLOSE_BTN;
            closeCb.highlightedColor = new Color(0.9f, 0.3f, 0.3f, 1f);
            closeCb.pressedColor = new Color(0.6f, 0.15f, 0.15f, 1f);
            closeBtnComp.colors = closeCb;
            closeBtnComp.targetGraphic = closeBtnBg;
            LayoutElement closeLe = closeBtn.AddComponent<LayoutElement>();
            closeLe.preferredHeight = 60;
            closeLe.preferredWidth = 200;

            GameObject closeLabelGo = CreateUIElement("Label", closeBtn.transform);
            StretchFull(closeLabelGo);
            TextMeshProUGUI closeLabel = closeLabelGo.AddComponent<TextMeshProUGUI>();
            closeLabel.text = "RETOUR";
            closeLabel.fontSize = 26;
            closeLabel.fontStyle = FontStyles.Bold;
            closeLabel.color = Color.white;
            closeLabel.alignment = TextAlignmentOptions.Center;

            panel.SetActive(false);

            return panel;
        }

        private static GameObject BuildLevelGrid(Transform parent)
        {
            // Outer ScrollView for levels
            GameObject gridScroll = CreateUIElement("LevelGrid", parent);
            RectTransform gsRt = gridScroll.GetComponent<RectTransform>();
            gsRt.sizeDelta = new Vector2(0, 0);
            LayoutElement gsLe = gridScroll.AddComponent<LayoutElement>();
            gsLe.flexibleHeight = 1;
            gsLe.flexibleWidth = 1;

            ScrollRect sr = gridScroll.AddComponent<ScrollRect>();
            sr.horizontal = false;
            sr.vertical = true;
            sr.movementType = ScrollRect.MovementType.Elastic;

            Image gridBg = gridScroll.AddComponent<Image>();
            gridBg.color = Color.clear;

            // Viewport
            GameObject viewport = CreateUIElement("Viewport", gridScroll.transform);
            StretchFull(viewport);
            Image vpImg = viewport.AddComponent<Image>();
            vpImg.color = Color.white;
            Mask vpMask = viewport.AddComponent<Mask>();
            vpMask.showMaskGraphic = false;
            sr.viewport = viewport.GetComponent<RectTransform>();

            // Content with GridLayout
            GameObject content = CreateUIElement("Content", viewport.transform);
            RectTransform contentRt = content.GetComponent<RectTransform>();
            contentRt.anchorMin = new Vector2(0, 1);
            contentRt.anchorMax = new Vector2(1, 1);
            contentRt.pivot = new Vector2(0.5f, 1);
            contentRt.anchoredPosition = Vector2.zero;

            GridLayoutGroup glg = content.AddComponent<GridLayoutGroup>();
            glg.cellSize = new Vector2(220, 200);
            glg.spacing = new Vector2(15, 15);
            glg.padding = new RectOffset(15, 15, 15, 15);
            glg.startCorner = GridLayoutGroup.Corner.UpperLeft;
            glg.startAxis = GridLayoutGroup.Axis.Horizontal;
            glg.childAlignment = TextAnchor.UpperCenter;
            glg.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            glg.constraintCount = 4;

            ContentSizeFitter csf = content.AddComponent<ContentSizeFitter>();
            csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            sr.content = contentRt;

            return gridScroll;
        }

        // ==================== LEVEL NODE PREFAB ====================

        private static GameObject BuildLevelNodePrefab()
        {
            GameObject nodeGo = new GameObject("LevelNode");

            // Root: RectTransform
            RectTransform rt = nodeGo.AddComponent<RectTransform>();
            rt.sizeDelta = new Vector2(220, 200);

            // Background
            Image bg = nodeGo.AddComponent<Image>();
            bg.color = LEVEL_UNLOCKED_BG;
            bg.raycastTarget = true;

            // Button
            Button btn = nodeGo.AddComponent<Button>();
            ColorBlock bcb = btn.colors;
            bcb.normalColor = Color.white;
            bcb.highlightedColor = new Color(1f, 1f, 1f, 0.85f);
            bcb.pressedColor = new Color(0.7f, 0.7f, 0.7f, 1f);
            bcb.disabledColor = new Color(0.5f, 0.5f, 0.5f, 0.5f);
            btn.colors = bcb;
            btn.targetGraphic = bg;

            // CanvasGroup
            CanvasGroup cg = nodeGo.AddComponent<CanvasGroup>();

            // --- Level Number ---
            GameObject numGo = CreateUIElement("LevelNumber", nodeGo.transform);
            RectTransform numRt = numGo.GetComponent<RectTransform>();
            numRt.anchorMin = new Vector2(0, 0.5f);
            numRt.anchorMax = new Vector2(1, 1);
            numRt.offsetMin = new Vector2(0, 0);
            numRt.offsetMax = new Vector2(0, -10);
            TextMeshProUGUI numTmp = numGo.AddComponent<TextMeshProUGUI>();
            numTmp.text = "1";
            numTmp.fontSize = 48;
            numTmp.fontStyle = FontStyles.Bold;
            numTmp.color = Color.white;
            numTmp.alignment = TextAlignmentOptions.Center;
            numTmp.raycastTarget = false;

            // --- Level Name ---
            GameObject nameGo = CreateUIElement("LevelName", nodeGo.transform);
            RectTransform nameRt = nameGo.GetComponent<RectTransform>();
            nameRt.anchorMin = new Vector2(0, 0.35f);
            nameRt.anchorMax = new Vector2(1, 0.55f);
            nameRt.offsetMin = new Vector2(5, 0);
            nameRt.offsetMax = new Vector2(-5, 0);
            TextMeshProUGUI nameTmp = nameGo.AddComponent<TextMeshProUGUI>();
            nameTmp.text = "";
            nameTmp.fontSize = 14;
            nameTmp.color = new Color(1f, 1f, 1f, 0.7f);
            nameTmp.alignment = TextAlignmentOptions.Center;
            nameTmp.enableAutoSizing = true;
            nameTmp.fontSizeMin = 10;
            nameTmp.fontSizeMax = 14;
            nameTmp.raycastTarget = false;

            // --- Stars Row (3 stars) ---
            GameObject starsRow = CreateUIElement("StarsRow", nodeGo.transform);
            RectTransform starsRt = starsRow.GetComponent<RectTransform>();
            starsRt.anchorMin = new Vector2(0.1f, 0.05f);
            starsRt.anchorMax = new Vector2(0.9f, 0.3f);
            starsRt.offsetMin = Vector2.zero;
            starsRt.offsetMax = Vector2.zero;
            HorizontalLayoutGroup starsHlg = starsRow.AddComponent<HorizontalLayoutGroup>();
            starsHlg.spacing = 8;
            starsHlg.childAlignment = TextAnchor.MiddleCenter;
            starsHlg.childForceExpandWidth = false;
            starsHlg.childForceExpandHeight = false;
            starsHlg.childControlWidth = false;
            starsHlg.childControlHeight = false;

            Image star1 = CreateStarImage("Star1", starsRow.transform);
            Image star2 = CreateStarImage("Star2", starsRow.transform);
            Image star3 = CreateStarImage("Star3", starsRow.transform);

            // --- Boss Frame (hidden by default) ---
            GameObject bossFrame = CreateUIElement("BossFrame", nodeGo.transform);
            StretchFull(bossFrame);
            Image bossImg = bossFrame.AddComponent<Image>();
            bossImg.color = new Color(0.8f, 0.1f, 0.1f, 0.3f);
            bossImg.raycastTarget = false;
            bossFrame.SetActive(false);

            // --- Lock Overlay ---
            GameObject lockOverlay = CreateUIElement("LockOverlay", nodeGo.transform);
            StretchFull(lockOverlay);
            Image lockImg = lockOverlay.AddComponent<Image>();
            lockImg.color = new Color(0f, 0f, 0f, 0.5f);
            lockImg.raycastTarget = false;

            GameObject lockIcon = CreateUIElement("LockIcon", lockOverlay.transform);
            RectTransform lockIconRt = lockIcon.GetComponent<RectTransform>();
            lockIconRt.anchorMin = new Vector2(0.3f, 0.3f);
            lockIconRt.anchorMax = new Vector2(0.7f, 0.7f);
            lockIconRt.offsetMin = Vector2.zero;
            lockIconRt.offsetMax = Vector2.zero;
            TextMeshProUGUI lockTmp = lockIcon.AddComponent<TextMeshProUGUI>();
            lockTmp.text = "\uD83D\uDD12";
            lockTmp.fontSize = 36;
            lockTmp.color = new Color(1f, 1f, 1f, 0.6f);
            lockTmp.alignment = TextAlignmentOptions.Center;
            lockTmp.raycastTarget = false;

            lockOverlay.SetActive(false);

            // --- Wire LevelNodeUI ---
            LevelNodeUI nodeUI = nodeGo.AddComponent<LevelNodeUI>();
            SerializedObject so = new SerializedObject(nodeUI);
            so.FindProperty("levelNumberText").objectReferenceValue = numTmp;
            so.FindProperty("levelNameText").objectReferenceValue = nameTmp;
            so.FindProperty("star1").objectReferenceValue = star1;
            so.FindProperty("star2").objectReferenceValue = star2;
            so.FindProperty("star3").objectReferenceValue = star3;
            so.FindProperty("bossFrame").objectReferenceValue = bossFrame;
            so.FindProperty("backgroundImage").objectReferenceValue = bg;
            so.FindProperty("lockOverlay").objectReferenceValue = lockOverlay;
            so.FindProperty("button").objectReferenceValue = btn;
            so.FindProperty("canvasGroup").objectReferenceValue = cg;
            so.ApplyModifiedProperties();

            // Save as prefab
            string prefabDir = "Assets/_Project/Prefabs/UI";
            if (!AssetDatabase.IsValidFolder(prefabDir))
            {
                if (!AssetDatabase.IsValidFolder("Assets/_Project/Prefabs"))
                    AssetDatabase.CreateFolder("Assets/_Project", "Prefabs");
                AssetDatabase.CreateFolder("Assets/_Project/Prefabs", "UI");
            }

            string prefabPath = $"{prefabDir}/LevelNode.prefab";
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(nodeGo, prefabPath);
            Object.DestroyImmediate(nodeGo);

            return prefab;
        }

        private static Image CreateStarImage(string name, Transform parent)
        {
            GameObject starGo = CreateUIElement(name, parent);
            RectTransform starRt = starGo.GetComponent<RectTransform>();
            starRt.sizeDelta = new Vector2(35, 35);

            // Image: uses built-in Knob sprite as star placeholder
            // (replace with actual star sprite in Unity Editor later)
            Image starImg = starGo.AddComponent<Image>();
            starImg.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Knob.psd");
            starImg.color = STAR_EMPTY;
            starImg.raycastTarget = false;

            LayoutElement le = starGo.AddComponent<LayoutElement>();
            le.preferredWidth = 35;
            le.preferredHeight = 35;

            return starImg;
        }

        // ==================== UTILITIES ====================

        private static GameObject CreateUIElement(string name, Transform parent)
        {
            GameObject go = new GameObject(name);
            go.AddComponent<RectTransform>();
            go.transform.SetParent(parent, false);
            return go;
        }

        private static void StretchFull(GameObject go)
        {
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        private static void SetWorldNodesArray(SerializedObject so, WorldNodeUI[] nodes)
        {
            SerializedProperty prop = so.FindProperty("worldNodes");
            prop.arraySize = nodes.Length;
            for (int i = 0; i < nodes.Length; i++)
            {
                prop.GetArrayElementAtIndex(i).objectReferenceValue = nodes[i];
            }
        }
    }
}
#endif
