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
using MariamJongle.Utils;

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
            DestroyAllExisting("BackgroundParticles");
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

            var btObj = CreateChild(managers, "BeatTracker");
            var bt = btObj.AddComponent<BeatTracker>();

            var gsObj = CreateChild(managers, "GrooveSystem");
            var gs = gsObj.AddComponent<GrooveSystem>();

            var stcObj = CreateChild(managers, "SpeedTypeController");
            stcObj.AddComponent<SpeedTypeController>();

            var dbmObj = CreateChild(managers, "DjembeBonusManager");
            dbmObj.AddComponent<DjembeBonusManager>();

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

                // Auto-fit: measure mesh bounds, scale so ball diameter ≈ targetDiameter
                float targetDiameter = 0.3f; // 30cm ball
                float modelScale = CalculateBallScale(ballInstance, targetDiameter);
                ballInstance.transform.localScale = Vector3.one * modelScale;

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

                Debug.Log($"[GameplaySceneSetup] Ball model loaded. Auto-scale: {modelScale:F4} (target {targetDiameter}m diameter). Adjust in Inspector if needed.");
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
                ballMat.SetFloat("_Metallic", 0.2f);
                ballRenderer.sharedMaterial = ballMat;
                Debug.LogWarning("[GameplaySceneSetup] Ball model not found. Created fallback sphere (0.3m).");
            }

            // Trail on a separate child so it doesn't hide the ball mesh
            var trailObj = CreateChild(ballObj, "Trail");
            var trail = trailObj.AddComponent<TrailRenderer>();
            trail.time = 0.25f;
            trail.startWidth = 0.15f;
            trail.endWidth = 0.02f;
            trail.numCapVertices = 4;
            trail.material = new Material(Shader.Find("Sprites/Default"));
            trail.startColor = new Color(1f, 0.85f, 0.2f, 0.6f);
            trail.endColor = new Color(1f, 0.85f, 0.2f, 0f);
            trail.minVertexDistance = 0.05f;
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

            // Score + Level indicator in same container
            var scoreContainer = CreateUIChild(header, "ScoreContainer");
            var scoreContainerLayout = scoreContainer.AddComponent<VerticalLayoutGroup>();
            scoreContainerLayout.childAlignment = TextAnchor.UpperLeft;
            scoreContainerLayout.spacing = 2;
            scoreContainerLayout.childControlWidth = true;
            scoreContainerLayout.childControlHeight = true;
            scoreContainerLayout.childForceExpandWidth = true;
            scoreContainerLayout.childForceExpandHeight = false;

            var scoreObj = CreateTMPText(scoreContainer, "ScoreText", "0", 48, TextAlignmentOptions.Left);
            var levelTextObj = CreateTMPText(scoreContainer, "LevelText", "NIVEAU 1-1", 18, TextAlignmentOptions.Left);
            levelTextObj.GetComponent<TextMeshProUGUI>().color = new Color(1f, 0.84f, 0f, 0.85f);
            levelTextObj.GetComponent<LayoutElement>().preferredHeight = 24;

            var scoreUI = scoreContainer.AddComponent<ScoreUI>();
            SetPrivateField(scoreUI, "scoreText", scoreObj.GetComponent<TextMeshProUGUI>());
            SetPrivateField(scoreUI, "scoreRect", scoreObj.GetComponent<RectTransform>());
            SetPrivateField(scoreUI, "levelText", levelTextObj.GetComponent<TextMeshProUGUI>());

            // LevelIndicatorUI (uses CanvasGroup to avoid SetActive issues)
            var levelIndicator = CreateUIChild(header, "LevelIndicator");
            var levelIndCG = levelIndicator.AddComponent<CanvasGroup>();
            var levelIndLayout = levelIndicator.AddComponent<VerticalLayoutGroup>();
            levelIndLayout.childAlignment = TextAnchor.MiddleCenter;
            levelIndLayout.spacing = 0;
            levelIndLayout.childControlWidth = true;
            levelIndLayout.childControlHeight = true;
            levelIndLayout.childForceExpandWidth = true;
            levelIndLayout.childForceExpandHeight = false;

            var levelIdObj = CreateTMPText(levelIndicator, "LevelIdText", "NIVEAU 1-1", 20, TextAlignmentOptions.Center);
            levelIdObj.GetComponent<TextMeshProUGUI>().color = new Color(1f, 0.84f, 0f);
            levelIdObj.GetComponent<LayoutElement>().preferredHeight = 26;
            var levelNameObj = CreateTMPText(levelIndicator, "LevelNameText", "", 14, TextAlignmentOptions.Center);
            levelNameObj.GetComponent<TextMeshProUGUI>().color = new Color(1f, 1f, 1f, 0.7f);
            levelNameObj.GetComponent<LayoutElement>().preferredHeight = 18;

            var levelIndUI = levelIndicator.AddComponent<LevelIndicatorUI>();
            SetPrivateField(levelIndUI, "levelIdText", levelIdObj.GetComponent<TextMeshProUGUI>());
            SetPrivateField(levelIndUI, "levelNameText", levelNameObj.GetComponent<TextMeshProUGUI>());
            SetPrivateField(levelIndUI, "canvasGroup", levelIndCG);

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

            // --- Groove Indicator (header) ---
            var grooveContainer = CreateUIChild(header, "GrooveContainer");
            var grooveContainerLayout = grooveContainer.AddComponent<VerticalLayoutGroup>();
            grooveContainerLayout.childAlignment = TextAnchor.MiddleRight;
            grooveContainerLayout.spacing = 2;
            grooveContainerLayout.childControlWidth = true;
            grooveContainerLayout.childControlHeight = true;
            grooveContainerLayout.childForceExpandWidth = true;
            grooveContainerLayout.childForceExpandHeight = false;

            // Groove bar background
            var grooveBarBg = CreateUIChild(grooveContainer, "GrooveBarBG");
            var grooveBarBgImg = grooveBarBg.AddComponent<Image>();
            grooveBarBgImg.color = new Color(0.15f, 0.15f, 0.2f, 0.8f);
            grooveBarBgImg.raycastTarget = false;
            var grooveBarBgLE = grooveBarBg.AddComponent<LayoutElement>();
            grooveBarBgLE.preferredHeight = 20;

            // Groove bar fill (child of bg for overlay)
            var grooveBarFillObj = CreateUIChild(grooveBarBg, "GrooveBarFill");
            var grooveBarFillRect = grooveBarFillObj.GetComponent<RectTransform>();
            grooveBarFillRect.anchorMin = Vector2.zero;
            grooveBarFillRect.anchorMax = Vector2.one;
            grooveBarFillRect.offsetMin = Vector2.zero;
            grooveBarFillRect.offsetMax = Vector2.zero;
            var grooveBarFillImg = grooveBarFillObj.AddComponent<Image>();
            grooveBarFillImg.type = Image.Type.Filled;
            grooveBarFillImg.fillMethod = Image.FillMethod.Horizontal;
            grooveBarFillImg.fillAmount = 0f;
            grooveBarFillImg.color = new Color(0.4f, 0.4f, 0.4f);
            grooveBarFillImg.raycastTarget = false;

            // Groove percent label
            var groovePercentObj = CreateTMPText(grooveContainer, "GroovePercent", "0%", 16, TextAlignmentOptions.Right);
            groovePercentObj.GetComponent<TextMeshProUGUI>().color = new Color(0.8f, 0.8f, 0.8f);
            groovePercentObj.GetComponent<LayoutElement>().preferredHeight = 20;

            // Tier label
            var grooveTierObj = CreateTMPText(grooveContainer, "GrooveTierLabel", "", 14, TextAlignmentOptions.Right);
            grooveTierObj.GetComponent<TextMeshProUGUI>().fontStyle = FontStyles.Bold;
            grooveTierObj.GetComponent<LayoutElement>().preferredHeight = 18;

            // Tier change flash (full width overlay)
            var tierFlashObj = CreateUIChild(grooveContainer, "TierChangeFlash");
            StretchFull(tierFlashObj);
            var tierFlashImg = tierFlashObj.AddComponent<Image>();
            tierFlashImg.color = new Color(1, 1, 1, 0);
            tierFlashImg.raycastTarget = false;

            var grooveUI = grooveContainer.AddComponent<GrooveUI>();
            SetPrivateField(grooveUI, "grooveBarFill", grooveBarFillImg);
            SetPrivateField(grooveUI, "percentLabel", groovePercentObj.GetComponent<TextMeshProUGUI>());
            SetPrivateField(grooveUI, "tierLabel", grooveTierObj.GetComponent<TextMeshProUGUI>());
            SetPrivateField(grooveUI, "tierChangeFlash", tierFlashImg);

            // Pause Button
            var pauseBtn = CreateButton(header, "PauseButton", "||", 40);

            // --- Controls Area (bottom, includes member blocks + djembe) ---
            var controls = CreateUIChild(safeArea, "ControlsArea");
            var controlsRect = controls.GetComponent<RectTransform>();
            controlsRect.anchorMin = new Vector2(0, 0);
            controlsRect.anchorMax = new Vector2(1, 0.14f);
            controlsRect.offsetMin = Vector2.zero;
            controlsRect.offsetMax = Vector2.zero;

            // --- Unified Member Blocks (bar + button merged into one clickable block) ---
            string[] barNames = { "pied", "tete", "epaule" };
            Color[] barColors = {
                new Color(0.02f, 0.84f, 0.63f),  // Teal
                new Color(0.3f, 0.6f, 1f),        // Blue
                new Color(0.9f, 0.22f, 0.27f)     // Red
            };
            Color blockBgNormal = new Color(0.06f, 0.06f, 0.10f, 0.95f);
            Color blockBgPressed = new Color(0.12f, 0.12f, 0.18f, 1f);
            BarController[] barControllers = new BarController[3];

            var blocksContainer = CreateUIChild(controls, "MemberBlocks");
            var blocksRect = blocksContainer.GetComponent<RectTransform>();
            blocksRect.anchorMin = new Vector2(0.03f, 0.03f);
            blocksRect.anchorMax = new Vector2(0.97f, 0.97f);
            blocksRect.offsetMin = Vector2.zero;
            blocksRect.offsetMax = Vector2.zero;
            var blocksLayout = blocksContainer.AddComponent<HorizontalLayoutGroup>();
            blocksLayout.spacing = 12;
            blocksLayout.padding = new RectOffset(4, 4, 4, 4);
            blocksLayout.childControlWidth = true;
            blocksLayout.childControlHeight = true;
            blocksLayout.childForceExpandWidth = true;
            blocksLayout.childForceExpandHeight = true;

            for (int i = 0; i < 3; i++)
            {
                // --- Block container (dark background, clickable) ---
                var blockObj = CreateUIChild(blocksContainer, "Member_" + barNames[i]);
                var blockImg = blockObj.AddComponent<Image>();
                blockImg.color = blockBgNormal;

                // Subtle depth shadow
                var shadow = blockObj.AddComponent<Shadow>();
                shadow.effectColor = new Color(0, 0, 0, 0.4f);
                shadow.effectDistance = new Vector2(2, -2);

                // Button for click detection (no built-in transitions)
                var btn = blockObj.AddComponent<Button>();
                btn.targetGraphic = blockImg;
                btn.transition = Selectable.Transition.None;

                // Press animation via GameButtonUI
                var gBtnUI = blockObj.AddComponent<GameButtonUI>();
                SetPrivateField(gBtnUI, "memberName", barNames[i]);
                SetPrivateField(gBtnUI, "buttonImage", blockImg);
                SetPrivateField(gBtnUI, "buttonRect", blockObj.GetComponent<RectTransform>());
                SetPrivateField(gBtnUI, "normalColor", blockBgNormal);
                SetPrivateField(gBtnUI, "pressedColor", blockBgPressed);
                SetPrivateField(gBtnUI, "pressScale", 0.95f);
                SetPrivateField(gBtnUI, "bounceOvershoot", 1.04f);

                // --- 10 equalizer segments (bottom to top, compact) ---
                Image[] barSegments = new Image[10];
                for (int j = 0; j < 10; j++)
                {
                    var segObj = CreateUIChild(blockObj, "Seg_" + j);
                    var segRect = segObj.GetComponent<RectTransform>();
                    float yMin = 0.03f + j * 0.073f;
                    float yMax = yMin + 0.060f;
                    segRect.anchorMin = new Vector2(0.10f, yMin);
                    segRect.anchorMax = new Vector2(0.90f, yMax);
                    segRect.offsetMin = Vector2.zero;
                    segRect.offsetMax = Vector2.zero;
                    var segImg = segObj.AddComponent<Image>();
                    segImg.color = barColors[i];
                    segImg.raycastTarget = false;
                    barSegments[j] = segImg;
                }

                // --- Body-part icon (overlay on top of segments, large & centered) ---
                var iconObj = CreateUIChild(blockObj, "Icon");
                var iconRect = iconObj.GetComponent<RectTransform>();
                iconRect.anchorMin = new Vector2(0.10f, 0.20f);
                iconRect.anchorMax = new Vector2(0.90f, 0.90f);
                iconRect.offsetMin = Vector2.zero;
                iconRect.offsetMax = Vector2.zero;
                var iconImg = iconObj.AddComponent<Image>();
                iconImg.preserveAspect = true;
                iconImg.raycastTarget = false;
                string iconPath = "Assets/_Project/Art/UI/Icons/icon_" + barNames[i] + ".png";
                var iconSprite = AssetDatabase.LoadAssetAtPath<Sprite>(iconPath);
                if (iconSprite != null)
                {
                    iconImg.sprite = iconSprite;
                    iconImg.color = new Color(1f, 1f, 1f, 0.85f);
                }
                else
                {
                    // Fallback: tinted placeholder
                    iconImg.color = new Color(barColors[i].r, barColors[i].g, barColors[i].b, 0.7f);
                    Debug.LogWarning($"[GameplaySceneSetup] Icon not found: {iconPath}");
                }

                // --- Star indicator (star shape, top-right) ---
                var starInd = CreateUIChild(blockObj, "StarIndicator");
                starInd.SetActive(false);
                var starImg = starInd.AddComponent<Image>();
                starImg.color = new Color(1f, 0.84f, 0f); // gold tint, star sprite applied at runtime
                starImg.raycastTarget = false;
                starImg.preserveAspect = true;
                var starIndRect = starInd.GetComponent<RectTransform>();
                starIndRect.anchorMin = new Vector2(0.65f, 0.75f);
                starIndRect.anchorMax = new Vector2(0.98f, 0.98f);
                starIndRect.offsetMin = Vector2.zero;
                starIndRect.offsetMax = Vector2.zero;

                // --- BarController (game logic: drain, refill, danger) ---
                var barCtrl = blockObj.AddComponent<BarController>();
                SetPrivateField(barCtrl, "memberName", barNames[i]);
                SetPrivateField(barCtrl, "segments", barSegments);
                SetPrivateField(barCtrl, "frameImage", blockImg);
                SetPrivateField(barCtrl, "starIndicator", starInd);
                SetPrivateField(barCtrl, "blockRoot", blockObj);
                barControllers[i] = barCtrl;

                // --- Wire Button.onClick → InputManager ---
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

            // --- Djembe Block (4th button, next to member blocks) ---
            var djembeArea = CreateUIChild(blocksContainer, "DjembeBlock");
            var djembeBlockImg = djembeArea.AddComponent<Image>();
            djembeBlockImg.color = new Color(0.55f, 0.27f, 0.07f, 0.95f); // warm brown
            djembeBlockImg.raycastTarget = true;

            var djembeShadow = djembeArea.AddComponent<Shadow>();
            djembeShadow.effectColor = new Color(0, 0, 0, 0.4f);
            djembeShadow.effectDistance = new Vector2(2, -2);

            // Button is for visual target graphic only; DjembeButtonUI handles input via IPointerDownHandler

            // Beat ring icon (centered)
            var beatRingObj = CreateUIChild(djembeArea, "BeatRing");
            var beatRingRect = beatRingObj.GetComponent<RectTransform>();
            beatRingRect.anchorMin = new Vector2(0.1f, 0.25f);
            beatRingRect.anchorMax = new Vector2(0.9f, 0.85f);
            beatRingRect.offsetMin = Vector2.zero;
            beatRingRect.offsetMax = Vector2.zero;
            var beatRingImg = beatRingObj.AddComponent<Image>();
            beatRingImg.color = Color.white;
            beatRingImg.preserveAspect = true;
            beatRingImg.raycastTarget = false;
            var beatRingSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/_Project/Art/UI/Icons/icon_djembe.png");
            if (beatRingSprite != null)
                beatRingImg.sprite = beatRingSprite;

            // Groove ring fill (circle overlay)
            var grooveRingObj = CreateUIChild(djembeArea, "GrooveRingFill");
            var grooveRingRect = grooveRingObj.GetComponent<RectTransform>();
            grooveRingRect.anchorMin = new Vector2(0.05f, 0.15f);
            grooveRingRect.anchorMax = new Vector2(0.95f, 0.95f);
            grooveRingRect.offsetMin = Vector2.zero;
            grooveRingRect.offsetMax = Vector2.zero;
            var grooveRingImg = grooveRingObj.AddComponent<Image>();
            grooveRingImg.type = Image.Type.Filled;
            grooveRingImg.fillMethod = Image.FillMethod.Radial360;
            grooveRingImg.fillAmount = 0f;
            grooveRingImg.color = new Color(0.4f, 0.4f, 0.4f);
            grooveRingImg.preserveAspect = true;
            grooveRingImg.raycastTarget = false;

            // Accuracy label
            var djAccLabelObj = CreateTMPText(djembeArea, "AccuracyLabel", "", 18, TextAlignmentOptions.Center);
            var djAccLabelRect = djAccLabelObj.GetComponent<RectTransform>();
            djAccLabelRect.anchorMin = new Vector2(0f, 0f);
            djAccLabelRect.anchorMax = new Vector2(1f, 0.2f);
            djAccLabelRect.offsetMin = Vector2.zero;
            djAccLabelRect.offsetMax = Vector2.zero;
            var djAccTmp = djAccLabelObj.GetComponent<TextMeshProUGUI>();
            djAccTmp.alpha = 0f;
            djAccTmp.fontStyle = FontStyles.Bold;

            // CanvasGroup for fade in/out
            var djembeCG = djembeArea.AddComponent<CanvasGroup>();

            // Bonus icon container (centered, over beat ring)
            var bonusIconContainer = CreateUIChild(djembeArea, "BonusIconContainer");
            var bonusIconContainerRect = bonusIconContainer.GetComponent<RectTransform>();
            bonusIconContainerRect.anchorMin = new Vector2(0.2f, 0.3f);
            bonusIconContainerRect.anchorMax = new Vector2(0.8f, 0.8f);
            bonusIconContainerRect.offsetMin = Vector2.zero;
            bonusIconContainerRect.offsetMax = Vector2.zero;
            bonusIconContainer.SetActive(false);

            var bonusIconObj = CreateUIChild(bonusIconContainer, "BonusIcon");
            StretchFull(bonusIconObj);
            var bonusIconImg = bonusIconObj.AddComponent<Image>();
            bonusIconImg.preserveAspect = true;
            bonusIconImg.raycastTarget = false;
            bonusIconImg.color = Color.white;

            var bonusCountdownObj = CreateTMPText(bonusIconContainer, "BonusCountdown", "3", 22, TextAlignmentOptions.Center);
            var bonusCountdownRect = bonusCountdownObj.GetComponent<RectTransform>();
            bonusCountdownRect.anchorMin = new Vector2(0f, -0.1f);
            bonusCountdownRect.anchorMax = new Vector2(1f, 0.25f);
            bonusCountdownRect.offsetMin = Vector2.zero;
            bonusCountdownRect.offsetMax = Vector2.zero;
            var bonusCountdownTmp = bonusCountdownObj.GetComponent<TextMeshProUGUI>();
            bonusCountdownTmp.fontStyle = FontStyles.Bold;
            bonusCountdownTmp.color = new Color(1f, 0.8f, 0f);

            // DjembeButtonUI component
            var djembeUI = djembeArea.AddComponent<DjembeButtonUI>();
            SetPrivateField(djembeUI, "background", djembeBlockImg);
            SetPrivateField(djembeUI, "beatRing", beatRingImg);
            SetPrivateField(djembeUI, "grooveRingFill", grooveRingImg);
            SetPrivateField(djembeUI, "accuracyLabel", djAccTmp);
            SetPrivateField(djembeUI, "buttonRect", djembeArea.GetComponent<RectTransform>());
            SetPrivateField(djembeUI, "bonusIconContainer", bonusIconContainer);
            SetPrivateField(djembeUI, "bonusIcon", bonusIconImg);
            SetPrivateField(djembeUI, "bonusCountdownText", bonusCountdownTmp);

            // --- Combo Effect Container (floating text area) ---
            var comboEffects = CreateUIChild(safeArea, "ComboEffectContainer");
            var comboEffectsRect = comboEffects.GetComponent<RectTransform>();
            comboEffectsRect.anchorMin = new Vector2(0, 0.4f);
            comboEffectsRect.anchorMax = new Vector2(1, 0.9f);
            comboEffectsRect.offsetMin = Vector2.zero;
            comboEffectsRect.offsetMax = Vector2.zero;

            // --- Active Bonus Indicators (top-right HUD) ---
            var bonusIndicatorContainer = CreateUIChild(safeArea, "ActiveBonusIndicators");
            var biRect = bonusIndicatorContainer.GetComponent<RectTransform>();
            biRect.anchorMin = new Vector2(0.55f, 0.85f);
            biRect.anchorMax = new Vector2(1f, 0.92f);
            biRect.offsetMin = Vector2.zero;
            biRect.offsetMax = Vector2.zero;
            var biLayout = bonusIndicatorContainer.AddComponent<VerticalLayoutGroup>();
            biLayout.childAlignment = TextAnchor.UpperRight;
            biLayout.spacing = 4;
            biLayout.childControlWidth = true;
            biLayout.childControlHeight = true;
            biLayout.childForceExpandWidth = false;
            biLayout.childForceExpandHeight = false;
            var bonusIndicatorUI = bonusIndicatorContainer.AddComponent<ActiveBonusIndicatorUI>();
            SetPrivateField(bonusIndicatorUI, "container", biRect);

            // --- Bonus Activation Popup (center screen) ---
            var bonusPopup = CreateUIChild(safeArea, "BonusActivationPopup");
            var bpRect = bonusPopup.GetComponent<RectTransform>();
            bpRect.anchorMin = new Vector2(0.15f, 0.45f);
            bpRect.anchorMax = new Vector2(0.85f, 0.6f);
            bpRect.offsetMin = Vector2.zero;
            bpRect.offsetMax = Vector2.zero;
            var bpCG = bonusPopup.AddComponent<CanvasGroup>();
            bpCG.alpha = 0f;

            var bpNameObj = CreateTMPText(bonusPopup, "BonusNameLabel", "", 48, TextAlignmentOptions.Center);
            var bpNameTmp = bpNameObj.GetComponent<TextMeshProUGUI>();
            bpNameTmp.fontStyle = FontStyles.Bold;
            bpNameTmp.enableAutoSizing = true;
            bpNameTmp.fontSizeMin = 24f;
            bpNameTmp.fontSizeMax = 48f;

            var bpQualityObj = CreateTMPText(bonusPopup, "QualityLabel", "", 28, TextAlignmentOptions.Center);
            var bpQualityTmp = bpQualityObj.GetComponent<TextMeshProUGUI>();
            bpQualityTmp.fontStyle = FontStyles.Bold;

            var bonusPopupUI = bonusPopup.AddComponent<BonusActivationPopupUI>();
            SetPrivateField(bonusPopupUI, "canvasGroup", bpCG);
            SetPrivateField(bonusPopupUI, "bonusNameLabel", bpNameTmp);
            SetPrivateField(bonusPopupUI, "qualityLabel", bpQualityTmp);
            SetPrivateField(bonusPopupUI, "popupRect", bpRect);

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

            // --- Result Panel (Level Complete) ---
            var resultPanelObj = CreateUIChild(safeArea, "ResultPanel");
            StretchFull(resultPanelObj);

            // Dark overlay background (full screen behind content)
            var resOverlay = resultPanelObj.AddComponent<Image>();
            resOverlay.color = new Color(0, 0, 0, 0.7f);
            resOverlay.raycastTarget = true;

            // CanvasGroup for fade-in animation
            var resCG = resultPanelObj.AddComponent<CanvasGroup>();

            // Content container with vertical layout
            var resContent = CreateUIChild(resultPanelObj, "ResultContent");
            StretchFull(resContent);
            var resLayout = resContent.AddComponent<VerticalLayoutGroup>();
            resLayout.childAlignment = TextAnchor.MiddleCenter;
            resLayout.spacing = 20;
            resLayout.padding = new RectOffset(40, 40, 80, 60);
            resLayout.childControlWidth = true;
            resLayout.childControlHeight = false;
            resLayout.childForceExpandWidth = true;
            resLayout.childForceExpandHeight = false;

            // Level name text (populated at runtime)
            var resLevelNameObj = CreateTMPText(resContent, "ResultLevelName", "NIVEAU 1-1", 32, TextAlignmentOptions.Center);
            var resLevelNameTmp = resLevelNameObj.GetComponent<TextMeshProUGUI>();
            resLevelNameTmp.color = new Color(1f, 0.84f, 0f);
            resLevelNameTmp.fontStyle = FontStyles.Bold;
            resLevelNameObj.GetComponent<LayoutElement>().preferredHeight = 50;

            // "NIVEAU TERMINE" title
            var resTitleObj = CreateTMPText(resContent, "ResultTitle", "NIVEAU TERMINE!", 52, TextAlignmentOptions.Center);
            resTitleObj.GetComponent<LayoutElement>().preferredHeight = 70;

            // Stars container (80x80 each, centered)
            var starsContainer = CreateUIChild(resContent, "StarsContainer");
            var starsContainerLE = starsContainer.AddComponent<LayoutElement>();
            starsContainerLE.preferredHeight = 100;
            var starsLayout = starsContainer.AddComponent<HorizontalLayoutGroup>();
            starsLayout.childAlignment = TextAnchor.MiddleCenter;
            starsLayout.spacing = 30;
            starsLayout.childControlWidth = false;
            starsLayout.childControlHeight = false;
            starsLayout.childForceExpandWidth = false;
            starsLayout.childForceExpandHeight = false;

            var star1Obj = CreateUIChild(starsContainer, "Star1");
            var star1Img = star1Obj.AddComponent<Image>();
            star1Img.color = new Color(0.3f, 0.3f, 0.3f, 0.5f);
            star1Obj.GetComponent<RectTransform>().sizeDelta = new Vector2(90, 90);

            var star2Obj = CreateUIChild(starsContainer, "Star2");
            var star2Img = star2Obj.AddComponent<Image>();
            star2Img.color = new Color(0.3f, 0.3f, 0.3f, 0.5f);
            star2Obj.GetComponent<RectTransform>().sizeDelta = new Vector2(90, 90);

            var star3Obj = CreateUIChild(starsContainer, "Star3");
            var star3Img = star3Obj.AddComponent<Image>();
            star3Img.color = new Color(0.3f, 0.3f, 0.3f, 0.5f);
            star3Obj.GetComponent<RectTransform>().sizeDelta = new Vector2(90, 90);

            // Score display
            var resScoreObj = CreateTMPText(resContent, "ResultScoreText", "0", 56, TextAlignmentOptions.Center);
            resScoreObj.GetComponent<LayoutElement>().preferredHeight = 70;

            // Cauris earned
            var resCaurisObj = CreateTMPText(resContent, "ResultCaurisText", "+0 Cauris", 36, TextAlignmentOptions.Center);
            resCaurisObj.GetComponent<TextMeshProUGUI>().color = new Color(1f, 0.84f, 0f);
            resCaurisObj.GetComponent<LayoutElement>().preferredHeight = 50;

            // New record indicator
            var resNewRecordObj = CreateUIChild(resContent, "ResultNewRecord");
            var nrTmp = resNewRecordObj.AddComponent<TextMeshProUGUI>();
            nrTmp.text = "NOUVEAU RECORD!";
            nrTmp.fontSize = 28;
            nrTmp.alignment = TextAlignmentOptions.Center;
            nrTmp.color = new Color(1f, 0.3f, 0.3f);
            nrTmp.fontStyle = FontStyles.Bold;
            var nrLE = resNewRecordObj.AddComponent<LayoutElement>();
            nrLE.preferredHeight = 40;
            resNewRecordObj.SetActive(false);

            // Spacer before buttons
            var resSpacer = CreateUIChild(resContent, "Spacer");
            var resSpacerLE = resSpacer.AddComponent<LayoutElement>();
            resSpacerLE.preferredHeight = 30;

            // Buttons with full width (280 min, auto-sized text)
            var nextLevelBtn = CreateButton(resContent, "NextLevelButton", "NIVEAU SUIVANT", 28);
            nextLevelBtn.GetComponent<Image>().color = new Color(0.02f, 0.84f, 0.63f);
            nextLevelBtn.GetComponent<LayoutElement>().preferredWidth = 500;
            nextLevelBtn.GetComponent<LayoutElement>().preferredHeight = 80;

            var replayBtn3 = CreateButton(resContent, "ReplayButton3", "REJOUER", 28);
            replayBtn3.GetComponent<LayoutElement>().preferredWidth = 500;
            replayBtn3.GetComponent<LayoutElement>().preferredHeight = 80;

            var mapBtn3 = CreateButton(resContent, "WorldMapButton3", "CARTE DU MONDE", 28);
            mapBtn3.GetComponent<LayoutElement>().preferredWidth = 500;
            mapBtn3.GetComponent<LayoutElement>().preferredHeight = 80;

            var resUI = resultPanelObj.AddComponent<ResultUI>();
            SetPrivateField(resUI, "star1", star1Img);
            SetPrivateField(resUI, "star2", star2Img);
            SetPrivateField(resUI, "star3", star3Img);
            SetPrivateField(resUI, "levelNameText", resLevelNameTmp);
            SetPrivateField(resUI, "scoreText", resScoreObj.GetComponent<TextMeshProUGUI>());
            SetPrivateField(resUI, "caurisEarnedText", resCaurisObj.GetComponent<TextMeshProUGUI>());
            SetPrivateField(resUI, "newRecordIndicator", resNewRecordObj);
            SetPrivateField(resUI, "overlayBackground", resOverlay);
            SetPrivateField(resUI, "panelCanvasGroup", resCG);
            SetPrivateField(resUI, "nextLevelButton", nextLevelBtn.GetComponent<Button>());
            SetPrivateField(resUI, "replayButton", replayBtn3.GetComponent<Button>());
            SetPrivateField(resUI, "worldMapButton", mapBtn3.GetComponent<Button>());

            resultPanelObj.SetActive(false);

            // ===== WIRE UIMANAGER =====
            SetPrivateField(uiManager, "headerPanel", header);
            SetPrivateField(uiManager, "controlsPanel", controls);
            SetPrivateField(uiManager, "pausePanel", pausePanel);
            SetPrivateField(uiManager, "gameOverPanel", gameOverPanel);
            SetPrivateField(uiManager, "resultPanel", resultPanelObj);
            SetPrivateField(uiManager, "comboEffectContainer", comboEffects);
            SetPrivateField(uiManager, "djembePanel", djembeArea);
            SetPrivateField(uiManager, "djembeGroup", djembeCG);
            SetPrivateField(uiManager, "safeAreaRect", safeArea.GetComponent<RectTransform>());

            // ===== WIRE GAMEMANAGER =====
            SetPrivateField(gm, "mariam", mc);
            SetPrivateField(gm, "ball", bc);
            SetPrivateField(gm, "bars", barControllers);
            SetPrivateField(gm, "starController", sc);
            SetPrivateField(gm, "scoreSystem", ss);
            SetPrivateField(gm, "comboSystem", cs);
            SetPrivateField(gm, "difficultyManager", dm);
            SetPrivateField(gm, "beatTracker", bt);
            SetPrivateField(gm, "grooveSystem", gs);

            // ===== WIRE STARCONTROLLER =====
            SetPrivateField(sc, "bars", barControllers);

            // ===== WIRE LEVELMANAGER =====
            SetPrivateField(lm, "difficultyManager", dm);

            // Load LevelDatabase if it exists
            var levelDb = AssetDatabase.LoadAssetAtPath<MariamJongle.Data.LevelDatabase>(
                "Assets/_Project/ScriptableObjects/LevelDatabase.asset");
            if (levelDb != null)
                SetPrivateField(lm, "levelDatabase", levelDb);
            else
                Debug.LogWarning("[GameplaySceneSetup] LevelDatabase.asset not found. Run 'Mariam Jongle > Create > Create All Level 1-5 Assets' first.");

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

                // Screen shake on bounces
                var shake = cam.gameObject.GetComponent<CameraShake>();
                if (shake == null)
                    cam.gameObject.AddComponent<CameraShake>();
            }

            // ===== LEVEL INTRO OVERLAY =====
            var introOverlay = CreateUIChild(canvasObj, "LevelIntroOverlay");
            StretchFull(introOverlay);
            var introCG = introOverlay.AddComponent<CanvasGroup>();
            introCG.alpha = 0f;
            var introBg = introOverlay.AddComponent<Image>();
            introBg.color = new Color(0, 0, 0, 0.85f);
            introBg.raycastTarget = true;

            // Content container (centered, slides in)
            var introContent = CreateUIChild(introOverlay, "IntroContent");
            var introContentRect = introContent.GetComponent<RectTransform>();
            introContentRect.anchorMin = new Vector2(0.1f, 0.3f);
            introContentRect.anchorMax = new Vector2(0.9f, 0.7f);
            introContentRect.offsetMin = Vector2.zero;
            introContentRect.offsetMax = Vector2.zero;
            var introLayout = introContent.AddComponent<VerticalLayoutGroup>();
            introLayout.childAlignment = TextAnchor.MiddleCenter;
            introLayout.spacing = 20;
            introLayout.childControlWidth = true;
            introLayout.childControlHeight = false;
            introLayout.childForceExpandWidth = true;
            introLayout.childForceExpandHeight = false;

            // Level number
            var introLevelNum = CreateTMPText(introContent, "LevelNumberText", "1-1", 72, TextAlignmentOptions.Center);
            introLevelNum.GetComponent<TextMeshProUGUI>().color = new Color(1f, 0.84f, 0f);
            introLevelNum.GetComponent<TextMeshProUGUI>().fontStyle = FontStyles.Bold;
            introLevelNum.GetComponent<LayoutElement>().preferredHeight = 90;

            // Location name
            var introLocation = CreateTMPText(introContent, "LocationNameText", "QUARTIER PLATEAU", 36, TextAlignmentOptions.Center);
            introLocation.GetComponent<TextMeshProUGUI>().fontStyle = FontStyles.Bold;
            introLocation.GetComponent<LayoutElement>().preferredHeight = 50;

            // Description
            var introDesc = CreateTMPText(introContent, "DescriptionText", "", 22, TextAlignmentOptions.Center);
            introDesc.GetComponent<TextMeshProUGUI>().color = new Color(1f, 1f, 1f, 0.7f);
            introDesc.GetComponent<LayoutElement>().preferredHeight = 40;

            // Objective row (icon + label)
            var objRow = CreateUIChild(introContent, "ObjectiveRow");
            var objRowLayout = objRow.AddComponent<HorizontalLayoutGroup>();
            objRowLayout.childAlignment = TextAnchor.MiddleCenter;
            objRowLayout.spacing = 15;
            objRowLayout.childControlWidth = false;
            objRowLayout.childControlHeight = false;
            objRowLayout.childForceExpandWidth = false;
            objRowLayout.childForceExpandHeight = false;
            var objRowLE = objRow.AddComponent<LayoutElement>();
            objRowLE.preferredHeight = 60;

            var objIconObj = CreateUIChild(objRow, "ObjectiveIcon");
            var objIconImg = objIconObj.AddComponent<Image>();
            objIconImg.preserveAspect = true;
            objIconImg.color = new Color(1f, 0.84f, 0f);
            objIconImg.raycastTarget = false;
            objIconObj.GetComponent<RectTransform>().sizeDelta = new Vector2(50, 50);

            var objLabel = CreateTMPText(objRow, "ObjectiveLabel", "Score: 500", 28, TextAlignmentOptions.Left);
            objLabel.GetComponent<LayoutElement>().preferredWidth = 400;
            objLabel.GetComponent<LayoutElement>().preferredHeight = 50;

            var introUI = introOverlay.AddComponent<LevelIntroUI>();
            SetPrivateField(introUI, "canvasGroup", introCG);
            SetPrivateField(introUI, "containerRect", introContentRect);
            SetPrivateField(introUI, "levelNumberText", introLevelNum.GetComponent<TextMeshProUGUI>());
            SetPrivateField(introUI, "locationNameText", introLocation.GetComponent<TextMeshProUGUI>());
            SetPrivateField(introUI, "descriptionText", introDesc.GetComponent<TextMeshProUGUI>());
            SetPrivateField(introUI, "objectiveLabel", objLabel.GetComponent<TextMeshProUGUI>());
            SetPrivateField(introUI, "objectiveIcon", objIconImg);

            // Load objective icons if available
            LoadAndSetSprite(introUI, "scoreIcon", "Assets/_Project/Art/UI/Icons/icon_score.png");
            LoadAndSetSprite(introUI, "survivalIcon", "Assets/_Project/Art/UI/Icons/icon_survival.png");
            LoadAndSetSprite(introUI, "comboIcon", "Assets/_Project/Art/UI/Icons/icon_combo.png");
            LoadAndSetSprite(introUI, "memberIcon", "Assets/_Project/Art/UI/Icons/icon_member.png");
            LoadAndSetSprite(introUI, "perfectIcon", "Assets/_Project/Art/UI/Icons/icon_perfect.png");
            LoadAndSetSprite(introUI, "bossIcon", "Assets/_Project/Art/UI/Icons/icon_boss.png");

            introOverlay.SetActive(false);

            // ===== BACKGROUND PARTICLES =====
            var bgParticlesObj = CreateEmpty("BackgroundParticles");
            bgParticlesObj.transform.position = new Vector3(0, 2f, 5f);

            string[] particleNames = { "DustParticles", "EmberParticles", "SparkParticles", "FireParticles", "RainParticles" };
            Color[] particleColors = {
                new Color(0.8f, 0.7f, 0.5f, 0.3f),   // Dust: sandy
                new Color(1f, 0.5f, 0.1f, 0.4f),       // Ember: orange
                new Color(1f, 1f, 0.8f, 0.5f),          // Spark: bright yellow-white
                new Color(1f, 0.3f, 0.05f, 0.4f),       // Fire: deep orange-red
                new Color(0.7f, 0.8f, 1f, 0.3f)         // Rain: blue-white
            };
            float[] particleSizes = { 0.15f, 0.08f, 0.05f, 0.12f, 0.03f };
            float[] particleSpeeds = { 0.3f, 0.8f, 1.5f, 1.2f, 5f };
            float[] particleLifetimes = { 4f, 3f, 1.5f, 2.5f, 2f };

            ParticleSystem[] particleSystems = new ParticleSystem[5];
            for (int p = 0; p < 5; p++)
            {
                var psObj = CreateChild(bgParticlesObj, particleNames[p]);
                var ps = psObj.AddComponent<ParticleSystem>();
                psObj.SetActive(false);

                var main = ps.main;
                main.startColor = particleColors[p];
                main.startSize = particleSizes[p];
                main.startSpeed = particleSpeeds[p];
                main.startLifetime = particleLifetimes[p];
                main.loop = true;
                main.playOnAwake = false;
                main.maxParticles = 100;
                main.simulationSpace = ParticleSystemSimulationSpace.World;

                // Gravity: dust/ember/spark float up, fire floats up fast, rain falls down
                if (p == 4) // rain
                    main.gravityModifier = 1f;
                else
                    main.gravityModifier = -0.1f;

                var emission = ps.emission;
                emission.rateOverTime = 0f;

                var shape = ps.shape;
                shape.shapeType = ParticleSystemShapeType.Box;
                shape.scale = new Vector3(8f, 0.1f, 2f);

                // Renderer setup (use default particle material)
                var renderer = psObj.GetComponent<ParticleSystemRenderer>();
                var particleMat = new Material(Shader.Find("Particles/Standard Unlit"));
                if (particleMat != null)
                {
                    particleMat.SetFloat("_Mode", 1); // Additive
                    renderer.material = particleMat;
                }

                // Size over lifetime: shrink to 0
                var sol = ps.sizeOverLifetime;
                sol.enabled = true;
                sol.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 1f, 1f, 0f));

                // Color over lifetime: fade out
                var col = ps.colorOverLifetime;
                col.enabled = true;
                Gradient grad = new Gradient();
                grad.SetKeys(
                    new GradientColorKey[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                    new GradientAlphaKey[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0f, 1f) }
                );
                col.color = grad;

                particleSystems[p] = ps;
            }

            var bgPC = bgParticlesObj.AddComponent<BackgroundParticleController>();
            SetPrivateField(bgPC, "dustParticles", particleSystems[0]);
            SetPrivateField(bgPC, "emberParticles", particleSystems[1]);
            SetPrivateField(bgPC, "sparkParticles", particleSystems[2]);
            SetPrivateField(bgPC, "fireParticles", particleSystems[3]);
            SetPrivateField(bgPC, "rainParticles", particleSystems[4]);

            // ===== VIGNETTE OVERLAY =====
            var vignetteObj = CreateUIChild(canvasObj, "VignetteOverlay");
            StretchFull(vignetteObj);
            var vignetteImg = vignetteObj.AddComponent<Image>();
            vignetteImg.raycastTarget = false;
            vignetteImg.color = new Color(0, 0, 0, 0);

            // Generate procedural radial gradient sprite for the vignette
            vignetteImg.sprite = CreateRadialGradientSprite(256);
            vignetteImg.type = Image.Type.Sliced;

            // Ensure vignette renders on top (high sibling index in canvas)
            vignetteObj.transform.SetAsLastSibling();

            var vignetteCtrl = vignetteObj.AddComponent<VignetteController>();
            SetPrivateField(vignetteCtrl, "vignetteImage", vignetteImg);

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
            var amMenu = amObj.AddComponent<AudioManager>();
            var ms = amObj.AddComponent<AudioSource>();
            ms.playOnAwake = false;
            ms.loop = true;
            SetPrivateField(amMenu, "musicSource", ms);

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
            tmp.overflowMode = TextOverflowModes.Overflow;
            tmp.enableAutoSizing = true;
            tmp.fontSizeMin = 14f;
            tmp.fontSizeMax = fontSize;
            tmp.margin = new Vector4(10, 5, 10, 5);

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

        /// <summary>
        /// Measures the mesh bounds of a ball model and returns the scale needed
        /// to make it match the target diameter (in Unity units / meters).
        /// </summary>
        private static float CalculateBallScale(GameObject ballInstance, float targetDiameter)
        {
            // Gather all mesh renderers to compute total bounds
            var renderers = ballInstance.GetComponentsInChildren<MeshFilter>();
            if (renderers.Length == 0)
            {
                Debug.LogWarning("[GameplaySceneSetup] Ball model has no MeshFilter. Using fallback scale 1.0.");
                return 1f;
            }

            Bounds combinedBounds = new Bounds(Vector3.zero, Vector3.zero);
            bool first = true;
            foreach (var mf in renderers)
            {
                if (mf.sharedMesh == null) continue;
                Bounds meshBounds = mf.sharedMesh.bounds;
                if (first)
                {
                    combinedBounds = meshBounds;
                    first = false;
                }
                else
                {
                    combinedBounds.Encapsulate(meshBounds);
                }
            }

            float maxExtent = Mathf.Max(combinedBounds.size.x, combinedBounds.size.y, combinedBounds.size.z);
            if (maxExtent < 0.0001f)
            {
                Debug.LogWarning("[GameplaySceneSetup] Ball model has zero-size bounds. Using fallback scale 1.0.");
                return 1f;
            }

            float scale = targetDiameter / maxExtent;
            return scale;
        }

        private static void LoadAndSetAudioClip(AudioManager am, string fieldName, string path)
        {
            var clip = AssetDatabase.LoadAssetAtPath<AudioClip>(path);
            if (clip != null)
                SetPrivateField(am, fieldName, clip);
            else
                Debug.LogWarning($"[GameplaySceneSetup] Audio clip not found: {path}");
        }

        private static void LoadAndSetSprite(object target, string fieldName, string path)
        {
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (sprite != null)
                SetPrivateField(target, fieldName, sprite);
        }

        /// <summary>
        /// Generates a procedural radial gradient texture for the vignette overlay.
        /// Center is transparent, edges are opaque black — classic vignette effect.
        /// </summary>
        private static Sprite CreateRadialGradientSprite(int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            float center = size * 0.5f;
            float maxDist = center * 1.1f; // slightly beyond corner for full coverage

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = (x - center) / center;
                    float dy = (y - center) / center;
                    float dist = Mathf.Sqrt(dx * dx + dy * dy);

                    // Smooth vignette curve: transparent in center, opaque at edges
                    float alpha = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((dist - 0.3f) / 0.7f));
                    tex.SetPixel(x, y, new Color(0, 0, 0, alpha));
                }
            }

            tex.Apply();
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.filterMode = FilterMode.Bilinear;

            // Save as asset for persistence
            string dir = "Assets/_Project/Art/UI/Generated";
            if (!AssetDatabase.IsValidFolder(dir))
            {
                if (!AssetDatabase.IsValidFolder("Assets/_Project/Art/UI"))
                {
                    if (!AssetDatabase.IsValidFolder("Assets/_Project/Art"))
                        AssetDatabase.CreateFolder("Assets/_Project", "Art");
                    AssetDatabase.CreateFolder("Assets/_Project/Art", "UI");
                }
                AssetDatabase.CreateFolder("Assets/_Project/Art/UI", "Generated");
            }

            string texPath = dir + "/VignetteGradient.png";
            System.IO.File.WriteAllBytes(texPath, tex.EncodeToPNG());
            AssetDatabase.ImportAsset(texPath, ImportAssetOptions.ForceUpdate);

            // Configure texture import settings
            var importer = (TextureImporter)AssetImporter.GetAtPath(texPath);
            if (importer != null)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.alphaIsTransparency = true;
                importer.mipmapEnabled = false;
                importer.SaveAndReimport();
            }

            return AssetDatabase.LoadAssetAtPath<Sprite>(texPath);
        }
    }
}
