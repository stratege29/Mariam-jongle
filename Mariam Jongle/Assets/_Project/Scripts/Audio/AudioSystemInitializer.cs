using UnityEngine;
using MariamJongle.Core;

namespace MariamJongle.Audio
{
    /// <summary>
    /// Ensures AudioManager is properly initialized with all required components.
    /// Auto-creates AudioManager GameObject if missing and assigns default settings.
    /// </summary>
    [DefaultExecutionOrder(-100)]
    public class AudioSystemInitializer : MonoBehaviour
    {
        [Header("Auto-Setup")]
        [SerializeField] private bool autoCreateAudioManager = true;
        [SerializeField] private bool autoCreateMusicController = true;

        [Header("Default Volumes")]
        [SerializeField] [Range(0f, 1f)] private float defaultMusicVolume = 0.7f;
        [SerializeField] [Range(0f, 1f)] private float defaultSFXVolume = 0.8f;

        private void Awake()
        {
            InitializeAudioSystem();
        }

        private void InitializeAudioSystem()
        {
            // Check if AudioManager exists
            if (AudioManager.Instance == null && autoCreateAudioManager)
            {
                Debug.Log("[AudioInit] AudioManager not found. Creating new AudioManager...");
                CreateAudioManager();
            }
            else if (AudioManager.Instance != null)
            {
                Debug.Log("[AudioInit] AudioManager found and initialized.");
                VerifyAudioManagerSetup();
            }
        }

        private void CreateAudioManager()
        {
            // Create AudioManager GameObject
            GameObject audioObj = new GameObject("AudioManager");
            DontDestroyOnLoad(audioObj);

            // Add AudioManager component
            AudioManager audioManager = audioObj.AddComponent<AudioManager>();

            // Create music AudioSource
            AudioSource musicSource = audioObj.AddComponent<AudioSource>();
            musicSource.playOnAwake = false;
            musicSource.loop = true;
            musicSource.volume = defaultMusicVolume;
            musicSource.priority = 0; // Highest priority

            // Use reflection to assign musicSource (since it's serialized private)
            var field = typeof(AudioManager).GetField("musicSource",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            if (field != null)
            {
                field.SetValue(audioManager, musicSource);
            }

            Debug.Log("[AudioInit] AudioManager created successfully with AudioSource!");

            // Optionally add MusicController for crossfade
            if (autoCreateMusicController)
            {
                MusicController musicController = audioObj.AddComponent<MusicController>();

                // Create two AudioSources for crossfade
                AudioSource sourceA = audioObj.AddComponent<AudioSource>();
                sourceA.playOnAwake = false;
                sourceA.loop = true;

                AudioSource sourceB = audioObj.AddComponent<AudioSource>();
                sourceB.playOnAwake = false;
                sourceB.loop = true;

                var sourceAField = typeof(MusicController).GetField("sourceA",
                    System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                var sourceBField = typeof(MusicController).GetField("sourceB",
                    System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

                if (sourceAField != null && sourceBField != null)
                {
                    sourceAField.SetValue(musicController, sourceA);
                    sourceBField.SetValue(musicController, sourceB);
                }

                Debug.Log("[AudioInit] MusicController added for smooth crossfade transitions!");
            }
        }

        private void VerifyAudioManagerSetup()
        {
            AudioManager am = AudioManager.Instance;
            if (am == null) return;

            // Check if AudioSources exist
            AudioSource[] sources = am.GetComponents<AudioSource>();
            if (sources.Length == 0)
            {
                Debug.LogWarning("[AudioInit] AudioManager has no AudioSources! Please add them in Inspector.");
            }
            else
            {
                Debug.Log($"[AudioInit] AudioManager has {sources.Length} AudioSource(s) configured.");
            }
        }

        // --- Debug Helpers ---

        [ContextMenu("Test Play Menu Music")]
        private void TestPlayMenuMusic()
        {
            if (AudioManager.Instance != null)
            {
                Debug.Log("[AudioTest] Playing menu music test...");
                // Would need to assign test clip
            }
            else
            {
                Debug.LogError("[AudioTest] AudioManager not found!");
            }
        }

        [ContextMenu("Test Play SFX")]
        private void TestPlaySFX()
        {
            if (AudioManager.Instance != null)
            {
                Debug.Log("[AudioTest] Playing SFX test...");
                AudioManager.Instance.PlayUIClick();
            }
            else
            {
                Debug.LogError("[AudioTest] AudioManager not found!");
            }
        }

        [ContextMenu("Print Audio System Status")]
        private void PrintAudioSystemStatus()
        {
            Debug.Log("=== AUDIO SYSTEM STATUS ===");

            if (AudioManager.Instance != null)
            {
                Debug.Log("✓ AudioManager: FOUND");
                Debug.Log($"  Music Volume: {AudioManager.Instance.MusicVolume:F2}");
                Debug.Log($"  SFX Volume: {AudioManager.Instance.SFXVolume:F2}");
            }
            else
            {
                Debug.LogWarning("✗ AudioManager: NOT FOUND");
            }

            MusicController mc = FindObjectOfType<MusicController>();
            if (mc != null)
            {
                Debug.Log("✓ MusicController: FOUND");
            }
            else
            {
                Debug.Log("  MusicController: Not present (optional)");
            }

            ProceduralAudioGenerator gen = FindObjectOfType<ProceduralAudioGenerator>();
            if (gen != null)
            {
                Debug.Log("✓ ProceduralAudioGenerator: FOUND");
            }
            else
            {
                Debug.Log("  ProceduralAudioGenerator: Not present");
            }

            Debug.Log("===========================");
        }
    }
}
