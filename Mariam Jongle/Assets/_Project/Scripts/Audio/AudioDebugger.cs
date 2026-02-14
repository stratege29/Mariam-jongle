using UnityEngine;
using MariamJongle.Core;

namespace MariamJongle.Audio
{
    /// <summary>
    /// Diagnostic tool to identify and fix audio system issues.
    /// Attach to any GameObject or will auto-create on app start.
    /// </summary>
    [DefaultExecutionOrder(-50)]
    public class AudioDebugger : MonoBehaviour
    {
        [Header("Auto-Fix")]
        [SerializeField] private bool autoFixIssues = true;
        [SerializeField] private bool playTestSoundOnStart = true;

        [Header("Status")]
        [SerializeField] private bool audioManagerFound = false;
        [SerializeField] private bool audioListenerFound = false;
        [SerializeField] private bool audioSourcesFound = false;
        [SerializeField] private int audioClipsAssigned = 0;

        private void Start()
        {
            DiagnoseAudioSystem();
        }

        [ContextMenu("Diagnose Audio System")]
        public void DiagnoseAudioSystem()
        {
            Debug.Log("=== AUDIO SYSTEM DIAGNOSTIC ===");

            // 1. Check AudioListener
            AudioListener listener = FindObjectOfType<AudioListener>();
            audioListenerFound = listener != null;

            if (audioListenerFound)
            {
                Debug.Log($"✓ AudioListener found on: {listener.gameObject.name}");
            }
            else
            {
                Debug.LogWarning("✗ AudioListener NOT FOUND!");
                if (autoFixIssues)
                {
                    Camera mainCam = Camera.main;
                    if (mainCam != null)
                    {
                        mainCam.gameObject.AddComponent<AudioListener>();
                        Debug.Log("→ Fixed: Added AudioListener to Main Camera");
                        audioListenerFound = true;
                    }
                }
            }

            // 2. Check AudioManager
            audioManagerFound = AudioManager.Instance != null;

            if (audioManagerFound)
            {
                Debug.Log("✓ AudioManager found");

                // Check AudioSources on AudioManager
                AudioSource[] sources = AudioManager.Instance.GetComponents<AudioSource>();
                audioSourcesFound = sources.Length > 0;

                if (audioSourcesFound)
                {
                    Debug.Log($"✓ {sources.Length} AudioSource(s) on AudioManager");
                }
                else
                {
                    Debug.LogWarning("✗ No AudioSources on AudioManager!");
                }
            }
            else
            {
                Debug.LogWarning("✗ AudioManager NOT FOUND!");
                if (autoFixIssues)
                {
                    Debug.Log("→ Creating AudioManager...");
                    CreateAudioManagerWithSources();
                }
            }

            // 3. Check for audio clips
            if (audioManagerFound)
            {
                CheckAudioClips();
            }

            // 4. Test audio playback
            if (playTestSoundOnStart && audioManagerFound && audioListenerFound)
            {
                Invoke(nameof(PlayTestSound), 1f);
            }

            Debug.Log("=== END DIAGNOSTIC ===");
        }

        private void CreateAudioManagerWithSources()
        {
            // Create AudioManager GameObject
            GameObject audioObj = new GameObject("AudioManager");
            DontDestroyOnLoad(audioObj);

            // Add AudioManager
            AudioManager am = audioObj.AddComponent<AudioManager>();

            // Create main music source
            AudioSource musicSource = audioObj.AddComponent<AudioSource>();
            musicSource.playOnAwake = false;
            musicSource.loop = true;
            musicSource.volume = 0.7f;
            musicSource.priority = 0;

            // Use reflection to set private musicSource field
            var field = typeof(AudioManager).GetField("musicSource",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            if (field != null)
            {
                field.SetValue(am, musicSource);
            }

            Debug.Log("✓ AudioManager created with AudioSource");
            audioManagerFound = true;
            audioSourcesFound = true;
        }

        private void CheckAudioClips()
        {
            audioClipsAssigned = 0;

            // Use reflection to check AudioClip fields
            var type = typeof(AudioManager);
            var clipFields = type.GetFields(System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

            foreach (var field in clipFields)
            {
                if (field.FieldType == typeof(AudioClip))
                {
                    var clip = field.GetValue(AudioManager.Instance) as AudioClip;
                    if (clip != null)
                    {
                        audioClipsAssigned++;
                        Debug.Log($"  ✓ {field.Name}: {clip.name}");
                    }
                    else
                    {
                        Debug.Log($"  ✗ {field.Name}: NULL");
                    }
                }
            }

            Debug.Log($"Audio clips assigned: {audioClipsAssigned}/14");

            if (audioClipsAssigned == 0)
            {
                Debug.LogWarning("⚠ NO AUDIO CLIPS ASSIGNED!");
                Debug.LogWarning("→ Run ProceduralAudioGenerator or assign clips in Inspector");
            }
        }

        private void PlayTestSound()
        {
            Debug.Log("[AudioTest] Playing test beep...");

            // Create a simple test beep
            AudioClip testBeep = GenerateTestBeep();

            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlaySFX(testBeep);
                Debug.Log("[AudioTest] Test sound played! If you hear a beep, audio is working.");
            }
            else
            {
                Debug.LogError("[AudioTest] Cannot play - AudioManager is null");
            }
        }

        private AudioClip GenerateTestBeep()
        {
            int sampleRate = 44100;
            float duration = 0.3f;
            int samples = Mathf.CeilToInt(sampleRate * duration);

            AudioClip clip = AudioClip.Create("TestBeep", samples, 1, sampleRate, false);
            float[] data = new float[samples];

            for (int i = 0; i < samples; i++)
            {
                float t = (float)i / samples;
                float freq = 880f; // A5 note
                float phase = 2f * Mathf.PI * freq * t;
                float envelope = Mathf.Exp(-5f * t);
                data[i] = Mathf.Sin(phase) * envelope * 0.3f;
            }

            clip.SetData(data, 0);
            return clip;
        }

        // Public test methods callable from anywhere
        public static void TestPlayBeep()
        {
            var debugger = FindObjectOfType<AudioDebugger>();
            if (debugger != null)
            {
                debugger.PlayTestSound();
            }
            else
            {
                Debug.LogWarning("AudioDebugger not found in scene");
            }
        }
    }
}
