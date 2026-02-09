using UnityEngine;
using UnityEditor;
using UnityEditor.Animations;
using System.Collections.Generic;

namespace MariamJongle.Editor
{
    public static class MariamAnimatorSetup
    {
        private const string ControllerPath = "Assets/_Project/Animations/Mariam/MariamAnimator.controller";
        private const string AnimationsFolder = "Assets/_Project/Animations/Mariam";
        private const string ModelPath = "Assets/_Project/Models/Mariam/Mariam.fbx";

        [MenuItem("Mariam Jongle/Create Mariam Animator")]
        public static void CreateMariamAnimator()
        {
            // Ensure directories exist
            if (!AssetDatabase.IsValidFolder("Assets/_Project/Animations"))
                AssetDatabase.CreateFolder("Assets/_Project", "Animations");
            if (!AssetDatabase.IsValidFolder(AnimationsFolder))
                AssetDatabase.CreateFolder("Assets/_Project/Animations", "Mariam");

            // Step 1: Configure FBX import settings (Avatar setup)
            EditorUtility.DisplayProgressBar("Mariam Animator", "Configuring model import...", 0.1f);
            var avatar = ConfigureModelImport();

            EditorUtility.DisplayProgressBar("Mariam Animator", "Configuring animation imports...", 0.3f);
            ConfigureAnimationImports(avatar);

            // Step 2: Create the AnimatorController
            EditorUtility.DisplayProgressBar("Mariam Animator", "Creating Animator Controller...", 0.6f);
            CreateController(avatar);

            EditorUtility.ClearProgressBar();

            EditorUtility.DisplayDialog("Animator Created!",
                $"MariamAnimator.controller created at:\n{ControllerPath}\n\n" +
                "What was done:\n" +
                "- Model FBX configured with Avatar (Generic rig)\n" +
                "- Animation FBXs linked to model Avatar\n" +
                "- 6 states + transitions configured\n\n" +
                "Next: Run 'Mariam Jongle > Setup Gameplay Scene' to assign it.",
                "OK");
        }

        /// <summary>
        /// Configure the model FBX to generate a Generic Avatar.
        /// Returns the created Avatar, or null if model not found.
        /// </summary>
        private static Avatar ConfigureModelImport()
        {
            var modelImporter = AssetImporter.GetAtPath(ModelPath) as ModelImporter;
            if (modelImporter == null)
            {
                Debug.LogWarning($"[MariamAnimatorSetup] Model not found at {ModelPath}. Placeholders will be used.");
                return null;
            }

            bool needsReimport = false;

            if (modelImporter.animationType != ModelImporterAnimationType.Generic)
            {
                modelImporter.animationType = ModelImporterAnimationType.Generic;
                needsReimport = true;
            }

            if (modelImporter.avatarSetup != ModelImporterAvatarSetup.CreateFromThisModel)
            {
                modelImporter.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
                needsReimport = true;
            }

            if (needsReimport)
            {
                Debug.Log("[MariamAnimatorSetup] Reimporting model with Generic rig + Avatar creation...");
                modelImporter.SaveAndReimport();
            }

            // Load the generated Avatar
            var avatar = LoadAvatarFromAsset(ModelPath);
            if (avatar != null)
                Debug.Log($"[MariamAnimatorSetup] Avatar loaded: {avatar.name}");
            else
                Debug.LogWarning("[MariamAnimatorSetup] Avatar could not be loaded from model FBX.");

            return avatar;
        }

        /// <summary>
        /// Configure all animation FBXs to use the model's Avatar.
        /// </summary>
        private static void ConfigureAnimationImports(Avatar sourceAvatar)
        {
            string[] animFiles = {
                "Mariam_HitPied", "Mariam_HitTete", "Mariam_HitEpaule",
                "Mariam_Fail", "Mariam_Celebrate"
            };

            foreach (var fileName in animFiles)
            {
                string path = $"{AnimationsFolder}/{fileName}.fbx";
                var importer = AssetImporter.GetAtPath(path) as ModelImporter;
                if (importer == null) continue;

                bool needsReimport = false;

                if (importer.animationType != ModelImporterAnimationType.Generic)
                {
                    importer.animationType = ModelImporterAnimationType.Generic;
                    needsReimport = true;
                }

                // If we have a source avatar, use CopyFromOther; otherwise CreateFromThisModel
                if (sourceAvatar != null)
                {
                    if (importer.avatarSetup != ModelImporterAvatarSetup.CopyFromOther ||
                        importer.sourceAvatar != sourceAvatar)
                    {
                        importer.avatarSetup = ModelImporterAvatarSetup.CopyFromOther;
                        importer.sourceAvatar = sourceAvatar;
                        needsReimport = true;
                    }
                }
                else
                {
                    if (importer.avatarSetup != ModelImporterAvatarSetup.CreateFromThisModel)
                    {
                        importer.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
                        needsReimport = true;
                    }
                }

                if (needsReimport)
                {
                    Debug.Log($"[MariamAnimatorSetup] Reimporting {fileName}.fbx with avatar setup...");
                    importer.SaveAndReimport();
                }
            }
        }

        /// <summary>
        /// Create the AnimatorController with all states and transitions.
        /// </summary>
        private static void CreateController(Avatar avatar)
        {
            // Delete existing controller if present
            if (AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath) != null)
                AssetDatabase.DeleteAsset(ControllerPath);

            // Also clean up any leftover placeholder clips
            CleanupPlaceholderClips();

            var controller = AnimatorController.CreateAnimatorControllerAtPath(ControllerPath);
            var rootStateMachine = controller.layers[0].stateMachine;

            // ===== PARAMETERS =====
            controller.AddParameter("HitPied", AnimatorControllerParameterType.Trigger);
            controller.AddParameter("HitTete", AnimatorControllerParameterType.Trigger);
            controller.AddParameter("HitEpaule", AnimatorControllerParameterType.Trigger);
            controller.AddParameter("Fail", AnimatorControllerParameterType.Trigger);
            controller.AddParameter("Celebrate", AnimatorControllerParameterType.Trigger);
            controller.AddParameter("IsPlaying", AnimatorControllerParameterType.Bool);

            // ===== LOAD OR CREATE CLIPS =====
            var idleClip = LoadClipFromFBX($"{AnimationsFolder}/Mariam_Idle.fbx")
                ?? CreateIdlePlaceholder();
            var hitPiedClip = LoadClipFromFBX($"{AnimationsFolder}/Mariam_HitPied.fbx")
                ?? CreatePlaceholderClip("HitPied", 0.4f, false);
            var hitTeteClip = LoadClipFromFBX($"{AnimationsFolder}/Mariam_HitTete.fbx")
                ?? CreatePlaceholderClip("HitTete", 0.4f, false);
            var hitEpauleClip = LoadClipFromFBX($"{AnimationsFolder}/Mariam_HitEpaule.fbx")
                ?? CreatePlaceholderClip("HitEpaule", 0.4f, false);
            var failClip = LoadClipFromFBX($"{AnimationsFolder}/Mariam_Fail.fbx")
                ?? CreatePlaceholderClip("Fail", 1f, false);
            var celebrateClip = LoadClipFromFBX($"{AnimationsFolder}/Mariam_Celebrate.fbx")
                ?? CreatePlaceholderClip("Celebrate", 1.5f, false);

            LogClipSource("Idle", idleClip);
            LogClipSource("HitPied", hitPiedClip);
            LogClipSource("HitTete", hitTeteClip);
            LogClipSource("HitEpaule", hitEpauleClip);
            LogClipSource("Fail", failClip);
            LogClipSource("Celebrate", celebrateClip);

            // ===== STATES =====
            var idleState = rootStateMachine.AddState("Idle", new Vector3(0, 0, 0));
            idleState.motion = idleClip;
            rootStateMachine.defaultState = idleState;

            var hitPiedState = rootStateMachine.AddState("HitPied", new Vector3(300, -100, 0));
            hitPiedState.motion = hitPiedClip;

            var hitTeteState = rootStateMachine.AddState("HitTete", new Vector3(300, 0, 0));
            hitTeteState.motion = hitTeteClip;

            var hitEpauleState = rootStateMachine.AddState("HitEpaule", new Vector3(300, 100, 0));
            hitEpauleState.motion = hitEpauleClip;

            var failState = rootStateMachine.AddState("Fail", new Vector3(300, 250, 0));
            failState.motion = failClip;

            var celebrateState = rootStateMachine.AddState("Celebrate", new Vector3(300, 350, 0));
            celebrateState.motion = celebrateClip;

            // ===== TRANSITIONS: Any State -> Hit States =====
            AddAnyStateHitTransition(rootStateMachine, hitPiedState, "HitPied");
            AddAnyStateHitTransition(rootStateMachine, hitTeteState, "HitTete");
            AddAnyStateHitTransition(rootStateMachine, hitEpauleState, "HitEpaule");

            // ===== TRANSITIONS: Any State -> Fail / Celebrate =====
            var toFail = rootStateMachine.AddAnyStateTransition(failState);
            toFail.AddCondition(AnimatorConditionMode.If, 0, "Fail");
            toFail.hasExitTime = false;
            toFail.duration = 0.1f;
            toFail.canTransitionToSelf = false;

            var toCelebrate = rootStateMachine.AddAnyStateTransition(celebrateState);
            toCelebrate.AddCondition(AnimatorConditionMode.If, 0, "Celebrate");
            toCelebrate.hasExitTime = false;
            toCelebrate.duration = 0.1f;
            toCelebrate.canTransitionToSelf = false;

            // ===== TRANSITIONS: Hit States -> Idle (exit time) =====
            AddExitTimeTransition(hitPiedState, idleState, 0.8f, 0.15f);
            AddExitTimeTransition(hitTeteState, idleState, 0.8f, 0.15f);
            AddExitTimeTransition(hitEpauleState, idleState, 0.8f, 0.15f);

            // Celebrate -> Idle (exit time, full anim)
            AddExitTimeTransition(celebrateState, idleState, 1f, 0.15f);

            // Fail stays in Fail (no transition back to Idle)

            // Save
            EditorUtility.SetDirty(controller);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log($"[MariamAnimatorSetup] Created Animator Controller at {ControllerPath}");
        }

        // ===== HELPERS =====

        private static Avatar LoadAvatarFromAsset(string assetPath)
        {
            var objects = AssetDatabase.LoadAllAssetsAtPath(assetPath);
            if (objects == null) return null;

            foreach (var obj in objects)
            {
                if (obj is Avatar av)
                    return av;
            }
            return null;
        }

        private static AnimationClip LoadClipFromFBX(string fbxPath)
        {
            var objects = AssetDatabase.LoadAllAssetsAtPath(fbxPath);
            if (objects == null) return null;

            foreach (var obj in objects)
            {
                if (obj is AnimationClip clip && !clip.name.StartsWith("__preview__"))
                    return clip;
            }
            return null;
        }

        /// <summary>
        /// Create a proper Idle placeholder that keeps the bind pose (no T-pose).
        /// Uses a single keyframe on a custom curve property so the character
        /// stays in whatever pose the skeleton defaults to without moving.
        /// </summary>
        private static AnimationClip CreateIdlePlaceholder()
        {
            var clip = new AnimationClip();
            clip.name = "Idle";

            // Use a dummy property to define duration without moving any bones.
            // This ensures the character holds the bind pose rather than T-pose.
            var curve = new AnimationCurve(
                new Keyframe(0f, 0f),
                new Keyframe(2f, 0f)
            );
            clip.SetCurve("", typeof(Animator), "RootMotion", curve);

            var settings = AnimationUtility.GetAnimationClipSettings(clip);
            settings.loopTime = true;
            AnimationUtility.SetAnimationClipSettings(clip, settings);

            string clipPath = $"{AnimationsFolder}/Idle_Placeholder.anim";
            AssetDatabase.CreateAsset(clip, clipPath);
            Debug.Log("[MariamAnimatorSetup] Created Idle placeholder clip (2s, looping)");
            return clip;
        }

        private static AnimationClip CreatePlaceholderClip(string name, float duration, bool loop)
        {
            var clip = new AnimationClip();
            clip.name = name;

            var curve = new AnimationCurve(
                new Keyframe(0f, 0f),
                new Keyframe(duration, 0f)
            );
            clip.SetCurve("", typeof(Animator), "RootMotion", curve);

            if (loop)
            {
                var settings = AnimationUtility.GetAnimationClipSettings(clip);
                settings.loopTime = true;
                AnimationUtility.SetAnimationClipSettings(clip, settings);
            }

            string clipPath = $"{AnimationsFolder}/{name}_Placeholder.anim";
            AssetDatabase.CreateAsset(clip, clipPath);
            Debug.Log($"[MariamAnimatorSetup] Created placeholder clip: {name} ({duration}s, loop={loop})");
            return clip;
        }

        private static void CleanupPlaceholderClips()
        {
            string[] guids = AssetDatabase.FindAssets("_Placeholder t:AnimationClip", new[] { AnimationsFolder });
            foreach (var guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                AssetDatabase.DeleteAsset(path);
            }
        }

        private static void AddAnyStateHitTransition(AnimatorStateMachine sm, AnimatorState targetState, string triggerName)
        {
            var transition = sm.AddAnyStateTransition(targetState);
            transition.AddCondition(AnimatorConditionMode.If, 0, triggerName);
            transition.hasExitTime = false;
            transition.duration = 0.05f;
            transition.canTransitionToSelf = false;
        }

        private static void AddExitTimeTransition(AnimatorState from, AnimatorState to, float exitTime, float transitionDuration)
        {
            var transition = from.AddTransition(to);
            transition.hasExitTime = true;
            transition.exitTime = exitTime;
            transition.duration = transitionDuration;
            transition.hasFixedDuration = true;
        }

        private static void LogClipSource(string stateName, AnimationClip clip)
        {
            string path = AssetDatabase.GetAssetPath(clip);
            bool isPlaceholder = path.Contains("Placeholder");
            Debug.Log($"[MariamAnimatorSetup] {stateName}: {clip.name} ({clip.length}s) {(isPlaceholder ? "[PLACEHOLDER]" : "[FBX]")} - {path}");
        }
    }
}
