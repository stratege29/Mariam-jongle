#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace MariamJongle.Editor
{
    public static class iOSBuilder
    {
        private static readonly string[] Scenes = new string[]
        {
            "Assets/_Project/Scenes/_Preload.unity",
            "Assets/_Project/Scenes/MainMenu.unity",
            "Assets/_Project/Scenes/WorldMap.unity",
            "Assets/_Project/Scenes/Gameplay.unity",
            "Assets/_Project/Scenes/Loading.unity"
        };

        [MenuItem("Mariam Jongle/Build iOS", false, 200)]
        public static void BuildiOS()
        {
            string buildPath = "../Builds/iOS";
            PerformBuild(buildPath);
        }

        public static void PerformBuild(string buildPath = "../Builds/iOS")
        {
            // Ensure iOS platform
            if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.iOS)
            {
                Debug.Log("[iOSBuilder] Switching to iOS platform...");
                EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.iOS, BuildTarget.iOS);
            }

            // Player settings
            PlayerSettings.iOS.buildNumber = "1";
            PlayerSettings.iOS.appleEnableAutomaticSigning = true;

            BuildPlayerOptions options = new BuildPlayerOptions
            {
                scenes = Scenes,
                locationPathName = buildPath,
                target = BuildTarget.iOS,
                options = BuildOptions.None
            };

            Debug.Log($"[iOSBuilder] Building iOS to {buildPath}...");
            BuildReport report = BuildPipeline.BuildPlayer(options);
            BuildSummary summary = report.summary;

            if (summary.result == BuildResult.Succeeded)
            {
                Debug.Log($"[iOSBuilder] Build succeeded: {summary.totalSize} bytes, {summary.totalTime}");
            }
            else
            {
                Debug.LogError($"[iOSBuilder] Build failed: {summary.result}");
                foreach (var step in report.steps)
                {
                    foreach (var msg in step.messages)
                    {
                        if (msg.type == LogType.Error || msg.type == LogType.Warning)
                            Debug.LogError($"  {msg.content}");
                    }
                }
            }
        }

        // Called from command line: -executeMethod MariamJongle.Editor.iOSBuilder.CommandLineBuild
        public static void CommandLineBuild()
        {
            string buildPath = GetCommandLineArg("-buildPath", "../Builds/iOS");
            Debug.Log($"[iOSBuilder] CLI build to: {buildPath}");
            PerformBuild(buildPath);
        }

        private static string GetCommandLineArg(string name, string defaultValue)
        {
            string[] args = System.Environment.GetCommandLineArgs();
            for (int i = 0; i < args.Length - 1; i++)
            {
                if (args[i] == name)
                    return args[i + 1];
            }
            return defaultValue;
        }
    }
}
#endif
