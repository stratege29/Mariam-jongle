using UnityEngine;

namespace MariamJongle.Core
{
    /// <summary>
    /// Runs before any scene loads. Sets target framerate, screen orientation,
    /// and other app-level configuration.
    /// </summary>
    public static class AppInitializer
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Initialize()
        {
            // Target 60 FPS
            Application.targetFrameRate = 60;

            // Prevent screen from sleeping during gameplay
            Screen.sleepTimeout = SleepTimeout.NeverSleep;

            // Force portrait
            Screen.orientation = ScreenOrientation.Portrait;
            Screen.autorotateToPortrait = true;
            Screen.autorotateToPortraitUpsideDown = false;
            Screen.autorotateToLandscapeLeft = false;
            Screen.autorotateToLandscapeRight = false;

            // VSync off (we control framerate manually)
            QualitySettings.vSyncCount = 0;

            Debug.Log("[MariamJongle] App initialized - 60 FPS, Portrait mode");
        }
    }
}
