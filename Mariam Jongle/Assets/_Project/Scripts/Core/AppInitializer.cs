using UnityEngine;
using UnityEngine.SceneManagement;
#if UNITY_IOS && !UNITY_EDITOR
using System.Runtime.InteropServices;
#endif

namespace MariamJongle.Core
{
    /// <summary>
    /// Runs before any scene loads. Sets target framerate, screen orientation,
    /// and other app-level configuration. Also handles boot from _Preload scene.
    /// </summary>
    public static class AppInitializer
    {
#if UNITY_IOS && !UNITY_EDITOR
        [DllImport("__Internal")]
        private static extern void MariamJongle_SetAudioPlayback();
#endif

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Initialize()
        {
            // iOS: Force audio to play even when silent switch is on
#if UNITY_IOS && !UNITY_EDITOR
            try
            {
                MariamJongle_SetAudioPlayback();
                Debug.Log("[MariamJongle] iOS audio session set to Playback");
            }
            catch (System.Exception e)
            {
                Debug.LogWarning($"[MariamJongle] Could not set iOS audio session: {e.Message}");
            }
#endif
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

            // Initialize audio system
            InitializeAudioSystem();

            Debug.Log("[MariamJongle] App initialized - 60 FPS, Portrait mode");
        }

        private static void InitializeAudioSystem()
        {
            // Create AudioManager if not already present
            if (Audio.AudioManager.Instance == null)
            {
                GameObject audioObj = new GameObject("AudioManager");
                Object.DontDestroyOnLoad(audioObj);
                audioObj.AddComponent<Audio.AudioManager>();
                Debug.Log("[MariamJongle] AudioManager created");
            }

            // Create RuntimeAudioLoader to generate procedural clips
            if (Object.FindAnyObjectByType<Audio.RuntimeAudioLoader>() == null)
            {
                GameObject loaderObj = new GameObject("RuntimeAudioLoader");
                Object.DontDestroyOnLoad(loaderObj);
                loaderObj.AddComponent<Audio.RuntimeAudioLoader>();
                Debug.Log("[MariamJongle] RuntimeAudioLoader created");
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void OnFirstSceneLoaded()
        {
            string sceneName = SceneManager.GetActiveScene().name;
            if (sceneName == "_Preload")
            {
                Debug.Log("[MariamJongle] Boot from _Preload -> loading MainMenu");
                SceneManager.LoadScene("MainMenu");
            }
        }
    }
}
