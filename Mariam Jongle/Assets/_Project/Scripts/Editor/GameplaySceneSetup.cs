using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using UnityEditor;
using UnityEditor.Events;
using TMPro;
using MariamJongle.Core;
using MariamJongle.Gameplay;
using MariamJongle.Audio;
using MariamJongle.UI;
using MariamJongle.Input;
using MariamJongle.Data;

namespace MariamJongle.Editor
{
    public static class GameplaySceneSetup
    {
        [MenuItem("Mariam Jongle/Setup Gameplay Scene")]
        public static void SetupGameplayScene()
        {
            var activeScene = UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene();
            if (!activeScene.name.Contains("Gameplay"))
            {
                EditorUtility.DisplayDialog("Wrong Scene!",
                    $"Current scene is '{activeScene.name}'.\n\nPlease open the Gameplay scene first!\n(Assets/_Project/Scenes/Gameplay.unity)",
                    "OK");
                return;
            }

            if (!EditorUtility.DisplayDialog("Setup Gameplay Scene",
                "This will replace all setup GameObjects in the Gameplay scene.",
                "Continue", "Cancel"))
                return;

            // ===== CLEANUP all known setup objects =====
            DestroyAllExisting("--- MANAGERS ---");
            DestroyAllExisting("AudioManager");
            DestroyAllExisting("SceneLoader");
            DestroyAllExisting("Mariam");
            DestroyAllExisting("Ball");
            DestroyAllExisting("GameCanvas");
            DestroyAllExisting("MenuCanvas");
            DestroyAllExisting("EventSystem");

            // ===== MANAGERS =====
            var managers = CreateEmpty("--- MANAGERS ---");

            var gmObj = CreateChild(managers, "GameManager");
            var gm = gmObj.AddComponent<GameManager>();

            var dmObj = CreateChild(managers, "DifficultyManager");
            var dm = dmObj.AddComponent<DifficultyManager>();

            var lmObj = CreateChild(managers, "LevelManager");
            var lm = lmObj.AddComponent<LevelManager>();

            var imObj = CreateChild(managers, "InputManager");
            var im = imObj.AddComponent<InputManager>();

            var ssObj = CreateChild(managers, "ScoreSystem");
            var ss = ssObj.AddComponent<ScoreSystem>();

            var csObj = CreateChild(managers, "ComboSystem");
            var cs = csObj.AddComponent<ComboSystem>();

            var scObj = CreateChild(managers, "StarController");
            var sc = scObj.AddComponent<StarController>();

            // AudioManager (PersistentSingleton - must be root for DontDestroyOnLoad)
            var amObj = CreateEmpty("AudioManager");
            var am = amObj.AddComponent<AudioManager>();
            var musicSource = amObj.AddComponent<AudioSource>();
            musicSource.playOnAwake = false;
            musicSource.loop = true;
            musicSource.volume = 0.7f;

            // ===== MARIAM =====
            var mariamObj = CreateEmpty("Mariam");
            mariamObj.transform.position = Vector3.zero;
            mariamObj.transform.rotation = Quaternion.Euler(0, 180f, 0); // Face the camera
            var mc = mariamObj.AddComponent<MariamController>();

            // Hit Points
            var hitPoints = CreateChild(mariamObj, "HitPoints");
            var piedHP = CreateChild(hitPoints, "PiedHitPoint");
            piedHP.transform.localPosition = new Vector3(0.3f, 0.2f, 0.3f);
            var teteHP = CreateChild(hitPoints, "TeteHitPoint");
            teteHP.transform.localPosition = new Vector3(0f, 1.7f, 0.2f);
            var epauleHP = CreateChild(hitPoints, "EpauleHitPoint");
            epauleHP.transform.localPosition = new Vector3(0.5f, 1.3f, 0.1f);

            // Try to load Mariam model as visual child
            // The Animator must be on the same GameObject as the skeleton (the model root)
            Animator animator;
            var mariamModel = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Models/Mariam/Mariam.fbx");
            if (mariamModel != null)
            {
                var instance = (GameObject)PrefabUtility.InstantiatePrefab(mariamModel, mariamObj.transform);
                instance.name = "MariamModel";
                instance.transform.localPosition = Vector3.zero;
                instance.transform.localRotation = Quaternion.identity;

                // Apply Mariam material to all renderers
                var mariamMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/_Project/Materials/Characters/Mariam_Mat.mat");
                if (mariamMat != null)
                {
                    foreach (var renderer in instance.GetComponentsInChildren<Renderer>())
                    {
                        var mats = renderer.sharedMaterials;
                        for (int m = 0; m < mats.Length; m++)
                            mats[m] = mariamMat;
                        renderer.sharedMaterials = mats;
                    }
                }

                // Use the Animator on the model (where the skeleton lives)
                animator = instance.GetComponent<Animator>();
                if (animator == null)
                    animator = instance.AddComponent<Animator>();

                // Load and assign Avatar from the model FBX
                var modelAssets = AssetDatabase.LoadAllAssetsAtPath("Assets/_Project/Models/Mariam/Mariam.fbx");
                foreach (var asset in modelAssets)
                {
                    if (asset is Avatar av)
                    {
                        animator.avatar = av;
                        break;
                    }
                }
            }
            else
            {
                // Fallback: no model, put Animator on parent
                animator = mariamObj.AddComponent<Animator>();
            }

            // Load and assign the Animator Controller
            var animController = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(
                "Assets/_Project/Animations/Mariam/MariamAnimator.controller");
            if (animController != null)
                animator.runtimeAnimatorController = animController;
            else
                Debug.LogWarning("[GameplaySceneSetup] MariamAnimator.controller not found. Run 'Mariam Jongle > Create Mariam Animator' first.");

            // Wire MariamController
            SetPrivateField(mc, "animator", animator);
            SetPrivateField(mc, "piedHitPoint", piedHP.transform);
            SetPrivateField(mc, "teteHitPoint", teteHP.transform);
            SetPrivateField(mc, "epauleHitPoint", epauleHP.transform);

            // ===== BALL =====
            var ballObj = CreateEmpty("Ball");
            ballObj.transform.position = new Vector3(0f, 1.5f, 0.3f);
            var bc = ballObj.AddComponent<BallController>();
            var rb = ballObj.AddComponent<Rigidbody>();
            rb.useGravity = false;
            rb.isKinematic = true;
            var sphereCol = ballObj.AddComponent<SphereCollider>();
            sphereCol.radius = 0.15f;

            // Wire BallController
            SetPrivateField(bc, "rb", rb);
            SetPrivateField(bc, "mariam", mc);

            // Try to load Ball model (.fbx preferred, .glb as fallback)
            GameObject ballModelAsset = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Models/Ball/Ball.fbx");
            if (ballModelAsset == null)
                ballModelAsset = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Models/Ball/Ball.glb");

            if (ballModelAsset != null)
            {
                var ballInstance = (GameObject)PrefabUtility.InstantiatePrefab(ballModelAsset, ballObj.transform);
                ballInstance.name = "BallModel";
                ballInstance.transform.localPosition = Vector3.zero;
                ballInstance.transform.localScale = Vector3.one * 0.01f; // Meshy models are typically 100x scale

                // Apply Ball material to all renderers
                var ballMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/_Project/Materials/Ball/Ball_Mat.mat");
                if (ballMat != null)
                {
                    foreach (var renderer in ballInstance.GetComponentsInChildren<Renderer>())
                    {
                        var mats = renderer.sharedMaterials;
                        for (int m = 0; m < mats.Length; m++)
                            mats[m] = ballMat;
                        renderer.sharedMaterials = mats;
                    }
                }

                Debug.Log("[GameplaySceneSetup] Ball model loaded from FBX. Adjust BallModel scale in Inspector if needed.");
            }
            else
            {
                // Fallback: create a visible sphere primitive
                var ballVisual = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                ballVisual.name = "BallVisual";
                ballVisual.transform.SetParent(ballObj.transform, false);
                ballVisual.transform.localPosition = Vector3.zero;
                ballVisual.transform.localScale = Vector3.one * 0.3f;
                Object.DestroyImmediate(ballVisual.GetComponent<Collider>());
                var ballRenderer = ballVisual.GetComponent<MeshRenderer>();
                var ballMat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
                ballMat.color = new Color(1f, 0.84f, 0f);
                ballMat.SetFloat("_Smoothness", 0.8f);
                ballRenderer.sharedMaterial = ballMat;
                Debug.LogWarning("[GameplaySceneSetup] Ball model not found. Created fallback sphere.");
            }

            // Trail on a separate child so it doesn't hide the ball mesh
            var trailObj = CreateChild(ballObj, "Trail");
            var trail = trailObj.AddComponent<TrailRenderer>();
            trail.time = 0.3f;
            trail.startWidth = 0.1f;
            trail.endWidth = 0f;
            trail.material = new Material(Shader.Find("Sprites/Default"));
            trail.startColor = new Color(1f, 0.8f, 0f, 0.5f);
            trail.endColor = new Color(1f, 0.8f, 0f, 0f);
            SetPrivateField(bc, "trail", trail);

            // ===== CANVAS =====
            var canvasObj = new GameObject("GameCanvas");
            var canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 0;
            var scaler = canvasObj.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080, 1920);
            scaler.matchWidthOrHeight = 0.5f;
            canvasObj.AddComponent<GraphicRaycaster>();
            var uiManager = canvasObj.AddComponent<UIManager>();

            // EventSystem
            if (Object.FindFirstObjectByType<UnityEngine.EventSystems.EventSystem>() == null)
            {
                var esObj = new GameObject("EventSystem");
                esObj.AddComponent<UnityEngine.EventSystems.EventSystem>();
                esObj.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
            }

            // SafeArea
            var safeArea = CreateUIChild(canvasObj, "SafeArea");
            StretchFull(safeArea);

            // --- Header Panel ---
            var header = CreateUIChild(safeArea, "Header");
            var headerRect = header.GetComponent<RectTransform>();
            headerRect.anchorMin = new Vector2(0, 0.92f);
            headerRect.anchorMax = new Vector2(1, 1);
            headerRect.offsetMin = Vector2.zero;
            headerRect.offsetMax = Vector2.zero;
            var headerLayout = header.AddComponent<HorizontalLayoutGroup>();
            headerLayout.childAlignment = TextAnchor.MiddleCenter;
            headerLayout.spacing = 20;
            headerLayout.padding = new RectOffset(20, 20, 10, 10);
            headerLayout.childControlWidth = true;
            headerLayout.childControlHeight = true;
            headerLayout.childForceExpandWidth = true;
            headerLayout.childForceExpandHeight = true;

            // Score
            var scoreObj = CreateTMPText(header, "ScoreText", "0", 48, TextAlignmentOptions.Left);
            var scoreUI = scoreObj.AddComponent<ScoreUI>();
            SetPrivateField(scoreUI, "scoreText", scoreObj.GetComponent<TextMeshProUGUI>());
            SetPrivateField(scoreUI, "scoreRect", scoreObj.GetComponent<RectTransform>());

            // Combo
            var comboContainer = CreateUIChild(header, "ComboContainer");
            var comboObj = CreateTMPText(comboContainer, "ComboText", "x0", 36, TextAlignmentOptions.Center);
            var milestoneObj = CreateTMPText(comboContainer, "MilestoneText", "", 28, TextAlignmentOptions.Center);
            milestoneObj.SetActive(false);
            var comboUI = comboContainer.AddComponent<ComboUI>();
            SetPrivateField(comboUI, "comboText", comboObj.GetComponent<TextMeshProUGUI>());
            SetPrivateField(comboUI, "comboRect", comboObj.GetComponent<RectTransform>());
            SetPrivateField(comboUI, "comboContainer", comboContainer);
            SetPrivateField(comboUI, "milestoneText", milestoneObj.GetComponent<TextMeshProUGUI>());
            SetPrivateField(comboUI, "milestoneRect", milestoneObj.GetComponent<RectTransform>());

            // Pause Button
            var pauseBtn = CreateButton(header, "PauseButton", "||", 40);

            // --- Controls Area (bottom) ---
            var controls = CreateUIChild(safeArea, "ControlsArea");
            var controlsRect = controls.GetComponent<RectTransform>();
            controlsRect.anchorMin = new Vector2(0, 0);
            controlsRect.anchorMax = new Vector2(1, 0.245f);
            controlsRect.offsetMin = Vector2.zero;
            controlsRect.offsetMax = Vector2.zero;

            // Bars Container
            var barsContainer = CreateUIChild(controls, "BarsContainer");
            var barsRect = barsContainer.GetComponent<RectTransform>();
            barsRect.anchorMin = new Vector2(0.05f, 0.50f);
            barsRect.anchorMax = new Vector2(0.95f, 0.95f);
            barsRect.offsetMin = Vector2.zero;
            barsRect.offsetMax = Vector2.zero;
            var barsLayout = barsContainer.AddComponent<HorizontalLayoutGroup>();
            barsLayout.spacing = 7;
            barsLayout.childControlWidth = true;
            barsLayout.childControlHeight = true;
            barsLayout.childForceExpandWidth = true;
            barsLayout.childForceExpandHeight = true;

            // Create 3 bars
            string[] barNames = { "pied", "tete", "epaule" };
            Color[] barColors = {
                new Color(0.02f, 0.84f, 0.63f),
                new Color(0.3f, 0.6f, 1f),
                new Color(0.9f, 0.22f, 0.27f)
            };
            BarController[] barControllers = new BarController[3];

            for (int i = 0; i < 3; i++)
            {
                var barObj = CreateUIChild(barsContainer, "Bar_" + barNames[i]);
                var barImg = barObj.AddComponent<Image>();
                barImg.color = new Color(0.1f, 0.1f, 0.15f, 0.9f);

                // 10 equalizer segments (bottom to top)
                Image[] barSegments = new Image[10];
                for (int j = 0; j < 10; j++)
                {
                    var segObj = CreateUIChild(barObj, "Seg_" + j);
                    var segRect = segObj.GetComponent<RectTransform>();
                    float yMin = 0.12f + j * 0.087f;
                    float yMax = yMin + 0.074f;
                    segRect.anchorMin = new Vector2(0.08f, yMin);
                    segRect.anchorMax = new Vector2(0.92f, yMax);
                    segRect.offsetMin = Vector2.zero;
                    segRect.offsetMax = Vector2.zero;
                    var segImg = segObj.AddComponent<Image>();
                    segImg.color = barColors[i];
                    barSegments[j] = segImg;
                }

                // Star indicator
                var starInd = CreateUIChild(barObj, "StarIndicator");
                starInd.SetActive(false);
                var starImg = starInd.AddComponent<Image>();
                starImg.color = Color.yellow;
                var starIndRect = starInd.GetComponent<RectTransform>();
                starIndRect.anchorMin = new Vector2(0.15f, 0.85f);
                starIndRect.anchorMax = new Vector2(0.85f, 0.98f);
                starIndRect.offsetMin = Vector2.zero;
                starIndRect.offsetMax = Vector2.zero;

                // Bar label at bottom
                var labelObj = CreateTMPText(barObj, "Label", barNames[i].ToUpper(), 14, TextAlignmentOptions.Center);
                var labelRect = labelObj.GetComponent<RectTransform>();
                labelRect.anchorMin = new Vector2(0, 0);
                labelRect.anchorMax = new Vector2(1, 0.11f);
                labelRect.offsetMin = Vector2.zero;
                labelRect.offsetMax = Vector2.zero;
                var labelTmp = labelObj.GetComponent<TextMeshProUGUI>();
                labelTmp.alpha = 0.7f;
                labelTmp.fontSize = 13;

                var barCtrl = barObj.AddComponent<BarController>();
                SetPrivateField(barCtrl, "memberName", barNames[i]);
                SetPrivateField(barCtrl, "segments", barSegments);
                SetPrivateField(barCtrl, "frameImage", barImg);
                SetPrivateField(barCtrl, "starIndicator", starInd);
                barControllers[i] = barCtrl;
            }

            // Buttons Container
            var buttonsContainer = CreateUIChild(controls, "ButtonsContainer");
            var buttonsRect = buttonsContainer.GetComponent<RectTransform>();
            buttonsRect.anchorMin = new Vector2(0.03f, 0.03f);
            buttonsRect.anchorMax = new Vector2(0.97f, 0.48f);
            buttonsRect.offsetMin = Vector2.zero;
            buttonsRect.offsetMax = Vector2.zero;
            var buttonsLayout = buttonsContainer.AddComponent<HorizontalLayoutGroup>();
            buttonsLayout.spacing = 8;
            buttonsLayout.childControlWidth = true;
            buttonsLayout.childControlHeight = true;
            buttonsLayout.childForceExpandWidth = true;
            buttonsLayout.childForceExpandHeight = true;

            // Create 3 buttons (no LayoutElement — HLG controls sizing via force-expand)
            string[] btnLabels = { "PIED", "TETE", "EPAULE" };
            for (int i = 0; i < 3; i++)
            {
                var btnObj = CreateButton(buttonsContainer, "Btn_" + barNames[i], btnLabels[i], 31, false);
                var btnImg = btnObj.GetComponent<Image>();
                btnImg.color = barColors[i];

                var gBtnUI = btnObj.AddComponent<GameButtonUI>();
                SetPrivateField(gBtnUI, "memberName", barNames[i]);
                SetPrivateField(gBtnUI, "buttonImage", btnImg);
                SetPrivateField(gBtnUI, "buttonRect", btnObj.GetComponent<RectTransform>());
                SetPrivateField(gBtnUI, "normalColor", barColors[i]);
                SetPrivateField(gBtnUI, "pressedColor", barColors[i] * 0.8f);

                // Wire Button.onClick → InputManager
                var btn = btnObj.GetComponent<Button>();
                switch (barNames[i])
                {
                    case "pied":
                        UnityEventTools.AddPersistentListener(btn.onClick, new UnityAction(im.OnPiedButtonPressed));
                        break;
                    case "tete":
                        UnityEventTools.AddPersistentListener(btn.onClick, new UnityAction(im.OnTeteButtonPressed));
                        break;
                    case "epaule":
                        UnityEventTools.AddPersistentListener(btn.onClick, new UnityAction(im.OnEpauleButtonPressed));
                        break;
                }
            }

            // --- Combo Effect Container (floating text area) ---
            var comboEffects = CreateUIChild(safeArea, "ComboEffectContainer");
            var comboEffectsRect = comboEffects.GetComponent<RectTransform>();
            comboEffectsRect.anchorMin = new Vector2(0, 0.4f);
            comboEffectsRect.anchorMax = new Vector2(1, 0.9f);
            comboEffectsRect.offsetMin = Vector2.zero;
            comboEffectsRect.offsetMax = Vector2.zero;

            // --- Pause Panel ---
            var pausePanel = CreateUIChild(safeArea, "PausePanel");
            StretchFull(pausePanel);
            var pauseBg = pausePanel.AddComponent<Image>();
            pauseBg.color = new Color(0, 0, 0, 0.7f);
            var pauseLayout = pausePanel.AddComponent<VerticalLayoutGroup>();
            pauseLayout.childAlignment = TextAnchor.MiddleCenter;
            pauseLayout.spacing = 30;

            CreateTMPText(pausePanel, "PauseTitle", "PAUSE", 64, TextAlignmentOptions.Center);
            var resumeBtn = CreateButton(pausePanel, "ResumeButton", "REPRENDRE", 36);
            var restartBtn1 = CreateButton(pausePanel, "RestartButton", "RECOMMENCER", 36);
            var menuBtn1 = CreateButton(pausePanel, "MenuButton", "MENU", 36);
            pausePanel.SetActive(false);

            // --- GameOver Panel ---
            var gameOverPanel = CreateUIChild(safeArea, "GameOverPanel");
            StretchFull(gameOverPanel);
            var goBg = gameOverPanel.AddComponent<Image>();
            goBg.color = new Color(0, 0, 0, 0.8f);
            var goCanvasGroup = gameOverPanel.AddComponent<CanvasGroup>();
            var goLayout = gameOverPanel.AddComponent<VerticalLayoutGroup>();
            goLayout.childAlignment = TextAnchor.MiddleCenter;
            goLayout.spacing = 20;

            CreateTMPText(gameOverPanel, "GameOverTitle", "PERDU!", 72, TextAlignmentOptions.Center);
            var finalScoreObj = CreateTMPText(gameOverPanel, "FinalScoreText", "Score: 0", 48, TextAlignmentOptions.Center);
            var bestScoreObj = CreateTMPText(gameOverPanel, "BestScoreText", "Meilleur: 0", 32, TextAlignmentOptions.Center);
            var maxComboObj = CreateTMPText(gameOverPanel, "MaxComboText", "Max Combo: x0", 32, TextAlignmentOptions.Center);
            var gameTimeObj = CreateTMPText(gameOverPanel, "GameTimeText", "Temps: 0s", 32, TextAlignmentOptions.Center);
            var newBestObj = CreateUIChild(gameOverPanel, "NewBestIndicator");
            newBestObj.SetActive(false);
            var restartBtn2 = CreateButton(gameOverPanel, "RestartButton2", "REJOUER", 36);
            var menuBtn2 = CreateButton(gameOverPanel, "MenuButton2", "MENU", 36);
            var adBtn = CreateButton(gameOverPanel, "WatchAdButton", "VIE GRATUITE", 28);

            var goUI = gameOverPanel.AddComponent<GameOverUI>();
            SetPrivateField(goUI, "finalScoreText", finalScoreObj.GetComponent<TextMeshProUGUI>());
            SetPrivateField(goUI, "bestScoreText", bestScoreObj.GetComponent<TextMeshProUGUI>());
            SetPrivateField(goUI, "maxComboText", maxComboObj.GetComponent<TextMeshProUGUI>());
            SetPrivateField(goUI, "gameTimeText", gameTimeObj.GetComponent<TextMeshProUGUI>());
            SetPrivateField(goUI, "newBestIndicator", newBestObj);
            SetPrivateField(goUI, "restartButton", restartBtn2.GetComponent<Button>());
            SetPrivateField(goUI, "menuButton", menuBtn2.GetComponent<Button>());
            SetPrivateField(goUI, "watchAdButton", adBtn.GetComponent<Button>());
            SetPrivateField(goUI, "panelCanvasGroup", goCanvasGroup);

            gameOverPanel.SetActive(false);

            // ===== WIRE UIMANAGER =====
            SetPrivateField(uiManager, "headerPanel", header);
            SetPrivateField(uiManager, "controlsPanel", controls);
            SetPrivateField(uiManager, "pausePanel", pausePanel);
            SetPrivateField(uiManager, "gameOverPanel", gameOverPanel);
            SetPrivateField(uiManager, "comboEffectContainer", comboEffects);
            SetPrivateField(uiManager, "safeAreaRect", safeArea.GetComponent<RectTransform>());

            // ===== WIRE GAMEMANAGER =====
            SetPrivateField(gm, "mariam", mc);
            SetPrivateField(gm, "ball", bc);
            SetPrivateField(gm, "bars", barControllers);
            SetPrivateField(gm, "starController", sc);
            SetPrivateField(gm, "scoreSystem", ss);
            SetPrivateField(gm, "comboSystem", cs);
            SetPrivateField(gm, "difficultyManager", dm);

            // ===== WIRE STARCONTROLLER =====
            SetPrivateField(sc, "bars", barControllers);

            // ===== WIRE LEVELMANAGER =====
            SetPrivateField(lm, "difficultyManager", dm);

            // ===== WIRE AUDIOMANAGER =====
            SetPrivateField(am, "musicSource", musicSource);

            // Load audio clips
            LoadAndSetAudioClip(am, "gameplayMusic90", "Assets/_Project/Audio/Music/Gameplay_90BPM.mp3");
            LoadAndSetAudioClip(am, "hitPied", "Assets/_Project/Audio/SFX/Hit_Pied.wav");
            LoadAndSetAudioClip(am, "hitTete", "Assets/_Project/Audio/SFX/Hit_Tete.wav");
            LoadAndSetAudioClip(am, "hitEpaule", "Assets/_Project/Audio/SFX/Hit_Epaule.wav");
            LoadAndSetAudioClip(am, "starCollect", "Assets/_Project/Audio/SFX/Star_Collect.wav");
            LoadAndSetAudioClip(am, "combo5", "Assets/_Project/Audio/SFX/Combo_5.wav");
            LoadAndSetAudioClip(am, "comboBreak", "Assets/_Project/Audio/SFX/Combo_Break.wav");
            LoadAndSetAudioClip(am, "gameOver", "Assets/_Project/Audio/SFX/GameOver.wav");

            // ===== CREATE GAMEDATA SCRIPTABLEOBJECT =====
            CreateGameDataAsset();

            // Load and assign GameData
            var gameData = AssetDatabase.LoadAssetAtPath<GameData>("Assets/_Project/ScriptableObjects/GameData.asset");
            if (gameData != null)
                SetPrivateField(dm, "gameData", gameData);

            // ===== ADJUST CAMERA =====
            var cam = Object.FindFirstObjectByType<Camera>();
            if (cam != null)
            {
                cam.transform.position = new Vector3(0, 1.2f, -5f);
                cam.transform.rotation = Quaternion.Euler(5, 0, 0);
                cam.fieldOfView = 35;
            }

            // Mark scene dirty
            UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
                UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene());

            EditorUtility.DisplayDialog("Setup Complete!",
                "Gameplay scene setup done!\n\n" +
                "Next steps:\n" +
                "1. Save the scene (Ctrl+S)\n" +
                "2. Create an Animator Controller for Mariam\n" +
                "3. Add scenes to Build Settings\n" +
                "4. Press Play to test!",
                "OK");

            Debug.Log("[GameplaySceneSetup] Scene setup complete with all managers, Mariam, Ball, and UI.");
        }

        [MenuItem("Mariam Jongle/Import TMP Essential Resources")]
        public static void ImportTMPResources()
        {
            string packagePath = System.IO.Path.GetFullPath(
                "Library/PackageCache/com.unity.ugui@f33505fcd0e6/Package Resources/TMP Essential Resources.unitypackage");

            if (!System.IO.File.Exists(packagePath))
            {
                // Try finding it dynamically
                var searchPattern = "Library/PackageCache/com.unity.ugui@*/Package Resources/TMP Essential Resources.unitypackage";
                var files = System.IO.Directory.GetFiles("Library/PackageCache", "TMP Essential Resources.unitypackage", System.IO.SearchOption.AllDirectories);
                if (files.Length > 0)
                    packagePath = files[0];
                else
                {
                    EditorUtility.DisplayDialog("Error", "TMP Essential Resources.unitypackage not found in package cache.", "OK");
                    return;
                }
            }

            AssetDatabase.ImportPackage(packagePath, false);
            Debug.Log("[GameplaySceneSetup] TMP Essential Resources imported successfully!");
            EditorUtility.DisplayDialog("Success", "TextMeshPro Essential Resources have been imported.", "OK");
        }

        [MenuItem("Mariam Jongle/Create GameData Asset")]
        public static void CreateGameDataAsset()
        {
            string path = "Assets/_Project/ScriptableObjects/GameData.asset";
            var existing = AssetDatabase.LoadAssetAtPath<GameData>(path);
            if (existing != null)
            {
                Debug.Log("[GameplaySceneSetup] GameData.asset already exists.");
                return;
            }

            var gameData = ScriptableObject.CreateInstance<GameData>();
            if (!AssetDatabase.IsValidFolder("Assets/_Project/ScriptableObjects"))
                AssetDatabase.CreateFolder("Assets/_Project", "ScriptableObjects");

            AssetDatabase.CreateAsset(gameData, path);
            AssetDatabase.SaveAssets();
            Debug.Log("[GameplaySceneSetup] Created GameData.asset");
        }

        [MenuItem("Mariam Jongle/Setup MainMenu Scene")]
        public static void SetupMainMenuScene()
        {
            var activeScene = UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene();
            if (!activeScene.name.Contains("MainMenu"))
            {
                EditorUtility.DisplayDialog("Wrong Scene!",
                    $"Current scene is '{activeScene.name}'.\n\nPlease open the MainMenu scene first!\n(Assets/_Project/Scenes/MainMenu.unity)",
                    "OK");
                return;
            }

            if (!EditorUtility.DisplayDialog("Setup MainMenu Scene",
                "This will replace all setup GameObjects in the MainMenu scene.",
                "Continue", "Cancel"))
                return;

            // ===== CLEANUP all known setup objects =====
            DestroyAllExisting("MenuCanvas");
            DestroyAllExisting("AudioManager");
            DestroyAllExisting("SceneLoader");
            DestroyAllExisting("EventSystem");
            DestroyAllExisting("--- MANAGERS ---");
            DestroyAllExisting("GameCanvas");
            DestroyAllExisting("Mariam");
            DestroyAllExisting("Ball");

            // Canvas
            var canvasObj = new GameObject("MenuCanvas");
            var canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasObj.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080, 1920);
            scaler.matchWidthOrHeight = 0.5f;
            canvasObj.AddComponent<GraphicRaycaster>();

            // Background
            var bg = CreateUIChild(canvasObj, "Background");
            StretchFull(bg);
            var bgImg = bg.AddComponent<Image>();
            bgImg.color = new Color(0.15f, 0.08f, 0.25f);

            // Layout
            var layout = CreateUIChild(canvasObj, "MenuLayout");
            StretchFull(layout);
            var vl = layout.AddComponent<VerticalLayoutGroup>();
            vl.childAlignment = TextAnchor.MiddleCenter;
            vl.spacing = 40;
            vl.padding = new RectOffset(100, 100, 200, 200);
            vl.childControlWidth = true;
            vl.childControlHeight = true;
            vl.childForceExpandWidth = true;
            vl.childForceExpandHeight = false;

            // Title
            var titleObj = CreateTMPText(layout, "Title", "MARIAM\nJONGLE", 64, TextAlignmentOptions.Center);
            titleObj.GetComponent<TextMeshProUGUI>().color = new Color(1f, 0.84f, 0f);
            titleObj.GetComponent<LayoutElement>().preferredHeight = 200;

            // Subtitle
            CreateTMPText(layout, "Subtitle", "Ne laisse pas tomber la balle !", 28, TextAlignmentOptions.Center);

            // High Score
            var hsObj = CreateTMPText(layout, "HighScoreText", "Meilleur Score: 0", 24, TextAlignmentOptions.Center);

            // Cauris
            var caurisObj = CreateTMPText(layout, "CaurisText", "Cauris: 0", 24, TextAlignmentOptions.Center);

            // Spacer
            var spacer = CreateUIChild(layout, "Spacer");
            var spacerLE = spacer.AddComponent<LayoutElement>();
            spacerLE.preferredHeight = 50;

            // Play Button
            var playBtn = CreateButton(layout, "PlayButton", "JOUER", 48);
            var playBtnImg = playBtn.GetComponent<Image>();
            playBtnImg.color = new Color(0.02f, 0.84f, 0.63f);
            var playLE = playBtn.GetComponent<LayoutElement>();
            playLE.preferredHeight = 120;
            playLE.preferredWidth = -1;

            // Other buttons
            var wmBtn = CreateButton(layout, "WorldMapButton", "CARTE", 36);
            var wmLE = wmBtn.GetComponent<LayoutElement>();
            wmLE.preferredWidth = 600;
            wmLE.preferredHeight = 100;

            var shopBtn = CreateButton(layout, "ShopButton", "BOUTIQUE", 36);
            var shopLE = shopBtn.GetComponent<LayoutElement>();
            shopLE.preferredWidth = 600;
            shopLE.preferredHeight = 100;

            var settingsBtn = CreateButton(layout, "SettingsButton", "PARAMETRES", 28);
            var settLE = settingsBtn.GetComponent<LayoutElement>();
            settLE.preferredWidth = 600;
            settLE.preferredHeight = 100;

            // Settings Panel (hidden)
            var settingsPanel = CreateUIChild(canvasObj, "SettingsPanel");
            StretchFull(settingsPanel);
            settingsPanel.AddComponent<Image>().color = new Color(0, 0, 0, 0.9f);
            settingsPanel.SetActive(false);

            // MainMenuUI
            var mmUI = canvasObj.AddComponent<MainMenuUI>();
            SetPrivateField(mmUI, "highScoreText", hsObj.GetComponent<TextMeshProUGUI>());
            SetPrivateField(mmUI, "caurisText", caurisObj.GetComponent<TextMeshProUGUI>());
            SetPrivateField(mmUI, "titleText", titleObj.GetComponent<TextMeshProUGUI>());
            SetPrivateField(mmUI, "playButton", playBtn.GetComponent<Button>());
            SetPrivateField(mmUI, "worldMapButton", wmBtn.GetComponent<Button>());
            SetPrivateField(mmUI, "shopButton", shopBtn.GetComponent<Button>());
            SetPrivateField(mmUI, "settingsButton", settingsBtn.GetComponent<Button>());
            SetPrivateField(mmUI, "settingsPanel", settingsPanel);

            // EventSystem
            if (Object.FindFirstObjectByType<UnityEngine.EventSystems.EventSystem>() == null)
            {
                var esObj = new GameObject("EventSystem");
                esObj.AddComponent<UnityEngine.EventSystems.EventSystem>();
                esObj.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
            }

            // AudioManager for MainMenu too (root for DontDestroyOnLoad)
            var amObj = new GameObject("AudioManager");
            amObj.AddComponent<AudioManager>();
            var ms = amObj.AddComponent<AudioSource>();
            ms.playOnAwake = false;
            ms.loop = true;

            // SceneLoader (PersistentSingleton - must be root for DontDestroyOnLoad)
            var slObj = new GameObject("SceneLoader");
            slObj.AddComponent<SceneLoader>();

            UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
                UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene());

            Debug.Log("[GameplaySceneSetup] MainMenu scene setup complete.");
        }

        // ===== HELPERS =====

        private static void DestroyAllExisting(string name)
        {
            // Destroy ALL GameObjects with this name (root and children) to remove duplicates
            var all = Object.FindObjectsByType<GameObject>(FindObjectsSortMode.None);
            foreach (var go in all)
            {
                if (go != null && go.name == name)
                {
                    // Destroy the root-most parent if it's a setup object, or just this object
                    Object.DestroyImmediate(go);
                }
            }
        }

        private static GameObject CreateEmpty(string name)
        {
            var obj = new GameObject(name);
            return obj;
        }

        private static GameObject CreateChild(GameObject parent, string name)
        {
            var obj = new GameObject(name);
            obj.transform.SetParent(parent.transform, false);
            return obj;
        }

        private static GameObject CreateUIChild(GameObject parent, string name)
        {
            var obj = new GameObject(name, typeof(RectTransform));
            obj.transform.SetParent(parent.transform, false);
            return obj;
        }

        private static void StretchFull(GameObject obj)
        {
            var rt = obj.GetComponent<RectTransform>();
            if (rt == null) rt = obj.AddComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        private static GameObject CreateTMPText(GameObject parent, string name, string text, int fontSize, TextAlignmentOptions alignment)
        {
            var obj = new GameObject(name, typeof(RectTransform));
            obj.transform.SetParent(parent.transform, false);
            var tmp = obj.AddComponent<TextMeshProUGUI>();
            tmp.text = text;
            tmp.fontSize = fontSize;
            tmp.alignment = alignment;
            tmp.color = Color.white;
            tmp.enableWordWrapping = true;
            tmp.overflowMode = TextOverflowModes.Ellipsis;
            var le = obj.AddComponent<LayoutElement>();
            le.preferredHeight = fontSize * 1.5f;
            return obj;
        }

        private static GameObject CreateButton(GameObject parent, string name, string label, int fontSize, bool addLayoutElement = true)
        {
            var obj = new GameObject(name, typeof(RectTransform));
            obj.transform.SetParent(parent.transform, false);
            var img = obj.AddComponent<Image>();
            img.color = new Color(0.3f, 0.3f, 0.3f, 0.9f);
            var btn = obj.AddComponent<Button>();
            btn.targetGraphic = img;

            if (addLayoutElement)
            {
                var le = obj.AddComponent<LayoutElement>();
                le.preferredHeight = 80;
                le.preferredWidth = 400;
            }

            var textObj = new GameObject("Text", typeof(RectTransform));
            textObj.transform.SetParent(obj.transform, false);
            StretchFull(textObj);
            var tmp = textObj.AddComponent<TextMeshProUGUI>();
            tmp.text = label;
            tmp.fontSize = fontSize;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.color = Color.white;
            tmp.textWrappingMode = TextWrappingModes.NoWrap;
            tmp.overflowMode = TextOverflowModes.Ellipsis;

            return obj;
        }

        private static void SetPrivateField(object target, string fieldName, object value)
        {
            var type = target.GetType();
            while (type != null)
            {
                var field = type.GetField(fieldName,
                    System.Reflection.BindingFlags.NonPublic |
                    System.Reflection.BindingFlags.Public |
                    System.Reflection.BindingFlags.Instance);
                if (field != null)
                {
                    field.SetValue(target, value);
                    EditorUtility.SetDirty((Object)target);
                    return;
                }
                type = type.BaseType;
            }
            Debug.LogWarning($"[GameplaySceneSetup] Field '{fieldName}' not found on {target.GetType().Name}");
        }

        private static void LoadAndSetAudioClip(AudioManager am, string fieldName, string path)
        {
            var clip = AssetDatabase.LoadAssetAtPath<AudioClip>(path);
            if (clip != null)
                SetPrivateField(am, fieldName, clip);
            else
                Debug.LogWarning($"[GameplaySceneSetup] Audio clip not found: {path}");
        }
    }
}
