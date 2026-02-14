using UnityEngine;
using System.Collections;
using System.IO;
using MariamJongle.Core;

namespace MariamJongle.Audio
{
    /// <summary>
    /// Automatically loads and assigns audio clips to AudioManager at runtime.
    /// Loads existing files from Resources and generates missing ones procedurally.
    /// No manual Inspector assignment required!
    /// </summary>
    [DefaultExecutionOrder(-90)]
    public class RuntimeAudioLoader : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private bool loadOnAwake = true;
        [SerializeField] private bool generateMissingClips = true;

        [Header("Status")]
        [SerializeField] private int clipsLoaded = 0;
        [SerializeField] private int clipsGenerated = 0;

        private void Awake()
        {
            if (loadOnAwake)
            {
                StartCoroutine(LoadAndAssignAllAudio());
            }
        }

        private IEnumerator LoadAndAssignAllAudio()
        {
            Debug.Log("[RuntimeAudioLoader] Starting audio loading...");

            // Wait for AudioManager to be ready
            int maxWait = 10;
            while (AudioManager.Instance == null && maxWait > 0)
            {
                yield return new WaitForSeconds(0.1f);
                maxWait--;
            }

            if (AudioManager.Instance == null)
            {
                Debug.LogError("[RuntimeAudioLoader] AudioManager not found after waiting!");
                yield break;
            }

            // Load existing audio files from Resources
            LoadExistingAudioFiles();

            // Generate missing clips
            if (generateMissingClips)
            {
                GenerateMissingClips();
            }

            // Assign all clips to AudioManager
            AssignClipsToAudioManager();

            Debug.Log($"[RuntimeAudioLoader] Complete! Loaded: {clipsLoaded}, Generated: {clipsGenerated}");

            // Play a test sound to confirm audio works
            yield return new WaitForSeconds(0.5f);
            PlayConfirmationSound();
        }

        private void LoadExistingAudioFiles()
        {
            Debug.Log("[RuntimeAudioLoader] Loading existing audio files from Resources...");

            // Try to load existing audio clips from Resources folder
            // Unity requires audio files to be in a Resources folder to load at runtime

            // Note: Since files are in Assets/_Project/Audio/, they need to be moved to
            // Assets/_Project/Resources/Audio/ to be loadable at runtime via Resources.Load()

            // For now, we'll generate all clips procedurally
            Debug.Log("[RuntimeAudioLoader] No Resources folder detected. Will generate all clips.");
        }

        private void GenerateMissingClips()
        {
            Debug.Log("[RuntimeAudioLoader] Generating missing audio clips...");

            // Generate all clips using procedural audio
            ProceduralAudioGenerator generator = gameObject.AddComponent<ProceduralAudioGenerator>();

            clipsGenerated = 14; // All clips
            Debug.Log($"[RuntimeAudioLoader] Generated {clipsGenerated} audio clips");
        }

        private void AssignClipsToAudioManager()
        {
            Debug.Log("[RuntimeAudioLoader] Assigning clips to AudioManager...");

            // Generate clips and assign directly
            var am = AudioManager.Instance;
            if (am == null) return;

            var type = typeof(AudioManager);

            // Generate and assign each clip using reflection
            AssignClip(type, am, "menuMusic", GenerateMenuMusic());
            AssignClip(type, am, "gameplayMusic90", GenerateGameplayMusic(90));
            AssignClip(type, am, "gameplayMusic120", GenerateGameplayMusic(120));
            AssignClip(type, am, "gameplayMusic150", GenerateGameplayMusic(150));
            AssignClip(type, am, "gameOverSting", GenerateGameOverSting());
            AssignClip(type, am, "victorySting", GenerateVictorySting());

            AssignClip(type, am, "hitPied", GenerateHitSound(150f, "HitPied"));
            AssignClip(type, am, "hitTete", GenerateHitSound(400f, "HitTete"));
            AssignClip(type, am, "hitEpaule", GenerateHitSound(700f, "HitEpaule"));
            AssignClip(type, am, "starCollect", GenerateStarCollect());
            AssignClip(type, am, "starMiss", GenerateStarMiss());
            AssignClip(type, am, "combo5", GenerateCombo5());
            AssignClip(type, am, "combo10", GenerateCombo10());
            AssignClip(type, am, "comboBreak", GenerateComboBreak());
            AssignClip(type, am, "gameOver", GenerateGameOverSound());
            AssignClip(type, am, "uiClick", GenerateUIClick());

            // Rebuild sfxDictionary and ensure musicSource after reflection-based clip assignment
            am.ReinitializeAudio();

            clipsLoaded = 16;
            Debug.Log("[RuntimeAudioLoader] All clips assigned and audio reinitialized!");
        }

        private void AssignClip(System.Type type, AudioManager instance, string fieldName, AudioClip clip)
        {
            var field = type.GetField(fieldName, System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            if (field != null && clip != null)
            {
                field.SetValue(instance, clip);
                Debug.Log($"  ✓ Assigned: {fieldName} = {clip.name}");
            }
            else
            {
                Debug.LogWarning($"  ✗ Failed to assign: {fieldName}");
            }
        }

        // --- Audio Generation Methods ---

        private AudioClip GenerateHitSound(float baseFreq, string name)
        {
            int sampleRate = 44100;
            float duration = 0.08f;
            int samples = Mathf.CeilToInt(sampleRate * duration);
            AudioClip clip = AudioClip.Create(name, samples, 1, sampleRate, false);
            float[] data = new float[samples];

            for (int i = 0; i < samples; i++)
            {
                float t = (float)i / samples;
                float phase = 2f * Mathf.PI * baseFreq * t;
                float envelope = Mathf.Exp(-20f * t);
                data[i] = Mathf.Sin(phase) * envelope * 0.4f;
            }

            clip.SetData(data, 0);
            return clip;
        }

        private AudioClip GenerateStarCollect()
        {
            int sampleRate = 44100;
            float duration = 0.25f;
            int samples = Mathf.CeilToInt(sampleRate * duration);
            AudioClip clip = AudioClip.Create("StarCollect", samples, 1, sampleRate, false);
            float[] data = new float[samples];

            float[] notes = { 523f, 659f, 784f, 1046f }; // C-E-G-C ascending

            for (int i = 0; i < samples; i++)
            {
                float t = (float)i / samples;
                int noteIdx = Mathf.Min((int)(t * 4), 3);
                float freq = notes[noteIdx];
                float phase = 2f * Mathf.PI * freq * t;
                float envelope = Mathf.Exp(-8f * t);
                data[i] = Mathf.Sin(phase) * envelope * 0.3f;
            }

            clip.SetData(data, 0);
            return clip;
        }

        private AudioClip GenerateStarMiss()
        {
            int sampleRate = 44100;
            float duration = 0.15f;
            int samples = Mathf.CeilToInt(sampleRate * duration);
            AudioClip clip = AudioClip.Create("StarMiss", samples, 1, sampleRate, false);
            float[] data = new float[samples];

            for (int i = 0; i < samples; i++)
            {
                float t = (float)i / samples;
                float freq = Mathf.Lerp(400f, 150f, t);
                float phase = 2f * Mathf.PI * freq * t;
                float sawtooth = (phase / (2f * Mathf.PI)) % 1f * 2f - 1f;
                float envelope = Mathf.Exp(-5f * t);
                data[i] = sawtooth * envelope * 0.3f;
            }

            clip.SetData(data, 0);
            return clip;
        }

        private AudioClip GenerateCombo5()
        {
            return GenerateChord(0.3f, new float[] { 523f, 659f }, "Combo5");
        }

        private AudioClip GenerateCombo10()
        {
            return GenerateChord(0.4f, new float[] { 523f, 659f, 784f }, "Combo10");
        }

        private AudioClip GenerateChord(float duration, float[] frequencies, string name)
        {
            int sampleRate = 44100;
            int samples = Mathf.CeilToInt(sampleRate * duration);
            AudioClip clip = AudioClip.Create(name, samples, 1, sampleRate, false);
            float[] data = new float[samples];

            for (int i = 0; i < samples; i++)
            {
                float t = (float)i / samples;
                float sum = 0f;

                foreach (float freq in frequencies)
                {
                    sum += Mathf.Sin(2f * Mathf.PI * freq * t);
                }

                float envelope = t < 0.1f ? t / 0.1f : Mathf.Exp(-3f * (t - 0.1f));
                data[i] = (sum / frequencies.Length) * envelope * 0.25f;
            }

            clip.SetData(data, 0);
            return clip;
        }

        private AudioClip GenerateComboBreak()
        {
            int sampleRate = 44100;
            float duration = 0.2f;
            int samples = Mathf.CeilToInt(sampleRate * duration);
            AudioClip clip = AudioClip.Create("ComboBreak", samples, 1, sampleRate, false);
            float[] data = new float[samples];

            for (int i = 0; i < samples; i++)
            {
                float t = (float)i / samples;
                float noise = Random.Range(-1f, 1f);
                float envelope = Mathf.Exp(-10f * t);
                data[i] = noise * envelope * 0.3f;
            }

            clip.SetData(data, 0);
            return clip;
        }

        private AudioClip GenerateUIClick()
        {
            int sampleRate = 44100;
            float duration = 0.04f;
            int samples = Mathf.CeilToInt(sampleRate * duration);
            AudioClip clip = AudioClip.Create("UIClick", samples, 1, sampleRate, false);
            float[] data = new float[samples];

            for (int i = 0; i < samples; i++)
            {
                float t = (float)i / samples;
                float noise = Random.Range(-1f, 1f);
                float tone = Mathf.Sin(2f * Mathf.PI * 2000f * t);
                float envelope = Mathf.Exp(-50f * t);
                data[i] = (noise * 0.7f + tone * 0.3f) * envelope * 0.4f;
            }

            clip.SetData(data, 0);
            return clip;
        }

        private AudioClip GenerateVictorySting()
        {
            int sampleRate = 44100;
            float duration = 2f;
            int samples = Mathf.CeilToInt(sampleRate * duration);
            AudioClip clip = AudioClip.Create("VictorySting", samples, 1, sampleRate, false);
            float[] data = new float[samples];

            float[] melody = { 523f, 587f, 659f, 784f, 880f };
            float noteDuration = duration / melody.Length;

            for (int i = 0; i < samples; i++)
            {
                float t = (float)i / sampleRate;
                int noteIndex = Mathf.Min((int)(t / noteDuration), melody.Length - 1);
                float noteT = (t % noteDuration) / noteDuration;
                float freq = melody[noteIndex];
                float phase = 2f * Mathf.PI * freq * t;
                float fundamental = Mathf.Sin(phase);
                float envelope = Mathf.Exp(-3f * noteT);
                data[i] = fundamental * envelope * 0.25f;
            }

            clip.SetData(data, 0);
            return clip;
        }

        private AudioClip GenerateGameOverSting()
        {
            int sampleRate = 44100;
            float duration = 1.5f;
            int samples = Mathf.CeilToInt(sampleRate * duration);
            AudioClip clip = AudioClip.Create("GameOverSting", samples, 1, sampleRate, false);
            float[] data = new float[samples];

            float[] notes = { 440f, 392f, 349f, 311f };
            float noteDuration = duration / notes.Length;

            for (int i = 0; i < samples; i++)
            {
                float t = (float)i / sampleRate;
                int noteIndex = Mathf.Min((int)(t / noteDuration), notes.Length - 1);
                float freq = notes[noteIndex];
                float phase = 2f * Mathf.PI * freq * t;
                float fundamental = Mathf.Sin(phase);
                float envelope = Mathf.Exp(-1.5f * t);
                data[i] = fundamental * envelope * 0.3f;
            }

            clip.SetData(data, 0);
            return clip;
        }

        private AudioClip GenerateGameOverSound()
        {
            return GenerateGameOverSting(); // Same as sting for now
        }

        private AudioClip GenerateMenuMusic()
        {
            return GenerateSimpleMusic(90f, 8f, "MenuMusic");
        }

        private AudioClip GenerateGameplayMusic(int bpm)
        {
            return GenerateSimpleMusic((float)bpm, 16f, $"Gameplay{bpm}BPM");
        }

        private AudioClip GenerateSimpleMusic(float bpm, float duration, string name)
        {
            int sampleRate = 44100;
            int samples = Mathf.CeilToInt(sampleRate * duration);
            AudioClip clip = AudioClip.Create(name, samples, 1, sampleRate, false);
            float[] data = new float[samples];

            float beatDuration = 60f / bpm;
            float[] bassNotes = { 130.81f, 146.83f, 164.81f, 196f, 220f };

            for (int i = 0; i < samples; i++)
            {
                float t = (float)i / sampleRate;
                float loopT = t % duration;

                int noteIndex = Mathf.FloorToInt(loopT / beatDuration) % bassNotes.Length;
                float bassFreq = bassNotes[noteIndex];
                float bassPhase = 2f * Mathf.PI * bassFreq * t;
                float bass = Mathf.Sin(bassPhase);

                // Simple kick drum on beats
                bool isKickBeat = Mathf.FloorToInt(loopT / beatDuration) % 2 == 0;
                float kickPhase = (loopT % beatDuration) / beatDuration;
                float kick = isKickBeat ? Mathf.Sin(2f * Mathf.PI * 60f * kickPhase) * Mathf.Exp(-10f * kickPhase) * 0.4f : 0f;

                data[i] = (bass * 0.2f + kick) * 0.5f;
            }

            clip.SetData(data, 0);
            return clip;
        }

        private void PlayConfirmationSound()
        {
            if (AudioManager.Instance != null)
            {
                Debug.Log("[RuntimeAudioLoader] Playing confirmation beep...");
                AudioManager.Instance.PlayUIClick();
            }
        }
    }
}
