using UnityEngine;
using System.Collections;

namespace MariamJongle.Audio
{
    /// <summary>
    /// Generates procedural audio clips for missing SFX and placeholder music.
    /// Useful for testing audio system before final assets are ready.
    /// Can generate African percussion-inspired rhythmic sounds for Coupe-Decale feel.
    /// </summary>
    public class ProceduralAudioGenerator : MonoBehaviour
    {
        [Header("Generation Settings")]
        [SerializeField] private int sampleRate = 44100;
        [SerializeField] private bool generateOnAwake = true;

        private void Awake()
        {
            if (generateOnAwake)
            {
                GenerateAllMissingSounds();
            }
        }

        /// <summary>
        /// Generate all missing audio clips and assign to AudioManager.
        /// </summary>
        public void GenerateAllMissingSounds()
        {
            Debug.Log("[ProceduralAudio] Generating missing audio clips...");

            // Generate missing SFX
            AudioClip starMiss = GenerateStarMissSound();
            AudioClip combo10 = GenerateCombo10Sound();
            AudioClip uiClick = GenerateUIClickSound();
            AudioClip victorySting = GenerateVictoryStingSound();

            // Generate missing music tracks
            AudioClip menuMusic = GenerateMenuMusic();
            AudioClip gameplay120 = GenerateGameplayMusic(120);
            AudioClip gameplay150 = GenerateGameplayMusic(150);
            AudioClip gameOverSting = GenerateGameOverStingSound();

            Debug.Log("[ProceduralAudio] Generation complete! Assign clips manually in AudioManager Inspector.");
        }

        // --- SFX Generation ---

        /// <summary>
        /// Generate "miss" sound - descending pitch buzz (negative feedback)
        /// </summary>
        private AudioClip GenerateStarMissSound()
        {
            float duration = 0.15f;
            int samples = Mathf.CeilToInt(sampleRate * duration);
            AudioClip clip = AudioClip.Create("Generated_StarMiss", samples, 1, sampleRate, false);

            float[] data = new float[samples];
            for (int i = 0; i < samples; i++)
            {
                float t = (float)i / samples;
                float freq = Mathf.Lerp(400f, 150f, t); // Descending buzz
                float phase = 2f * Mathf.PI * freq * t;

                // Sawtooth wave for harsh "miss" sound
                float sawtooth = (phase / (2f * Mathf.PI)) % 1f * 2f - 1f;

                // Exponential decay envelope
                float envelope = Mathf.Exp(-5f * t);

                data[i] = sawtooth * envelope * 0.3f;
            }

            clip.SetData(data, 0);
            return clip;
        }

        /// <summary>
        /// Generate combo milestone sound - triumphant chord
        /// </summary>
        private AudioClip GenerateCombo10Sound()
        {
            float duration = 0.4f;
            int samples = Mathf.CeilToInt(sampleRate * duration);
            AudioClip clip = AudioClip.Create("Generated_Combo10", samples, 1, sampleRate, false);

            float[] data = new float[samples];
            for (int i = 0; i < samples; i++)
            {
                float t = (float)i / samples;

                // Major chord: root + major third + fifth (C-E-G at 523Hz)
                float c = Mathf.Sin(2f * Mathf.PI * 523f * t);
                float e = Mathf.Sin(2f * Mathf.PI * 659f * t);
                float g = Mathf.Sin(2f * Mathf.PI * 784f * t);

                // ADSR envelope
                float envelope = t < 0.1f ? t / 0.1f : Mathf.Exp(-3f * (t - 0.1f));

                data[i] = (c + e * 0.7f + g * 0.5f) * envelope * 0.2f;
            }

            clip.SetData(data, 0);
            return clip;
        }

        /// <summary>
        /// Generate UI click - short, crisp percussion
        /// </summary>
        private AudioClip GenerateUIClickSound()
        {
            float duration = 0.05f;
            int samples = Mathf.CeilToInt(sampleRate * duration);
            AudioClip clip = AudioClip.Create("Generated_UIClick", samples, 1, sampleRate, false);

            float[] data = new float[samples];
            for (int i = 0; i < samples; i++)
            {
                float t = (float)i / samples;

                // High-pitched percussive click with noise burst
                float noise = Random.Range(-1f, 1f);
                float tone = Mathf.Sin(2f * Mathf.PI * 2000f * t);

                // Very short envelope for crisp click
                float envelope = Mathf.Exp(-50f * t);

                data[i] = (noise * 0.7f + tone * 0.3f) * envelope * 0.4f;
            }

            clip.SetData(data, 0);
            return clip;
        }

        /// <summary>
        /// Generate victory sting - ascending celebration fanfare (3 seconds)
        /// Inspired by West African celebration music
        /// </summary>
        private AudioClip GenerateVictoryStingSound()
        {
            float duration = 3f;
            int samples = Mathf.CeilToInt(sampleRate * duration);
            AudioClip clip = AudioClip.Create("Generated_VictorySting", samples, 1, sampleRate, false);

            float[] data = new float[samples];

            // Victory melody: ascending scale with African pentatonic feel
            float[] melody = { 523f, 587f, 659f, 784f, 880f }; // C-D-E-G-A pentatonic
            float noteDuration = duration / melody.Length;

            for (int i = 0; i < samples; i++)
            {
                float t = (float)i / samples;
                int noteIndex = Mathf.Min((int)(t / (noteDuration / duration)), melody.Length - 1);
                float noteT = (t % (noteDuration / duration)) / (noteDuration / duration);

                float freq = melody[noteIndex];
                float phase = 2f * Mathf.PI * freq * t;

                // Rich harmonics (like kalimba/balafon)
                float fundamental = Mathf.Sin(phase);
                float harmonic2 = Mathf.Sin(phase * 2f) * 0.3f;
                float harmonic3 = Mathf.Sin(phase * 3f) * 0.15f;

                // Pluck envelope per note
                float envelope = Mathf.Exp(-3f * noteT);

                data[i] = (fundamental + harmonic2 + harmonic3) * envelope * 0.25f;
            }

            clip.SetData(data, 0);
            return clip;
        }

        /// <summary>
        /// Generate game over sting - descending dramatic sequence (2 seconds)
        /// </summary>
        private AudioClip GenerateGameOverStingSound()
        {
            float duration = 2f;
            int samples = Mathf.CeilToInt(sampleRate * duration);
            AudioClip clip = AudioClip.Create("Generated_GameOverSting", samples, 1, sampleRate, false);

            float[] data = new float[samples];

            // Descending minor chord sequence
            float[] notes = { 440f, 392f, 349f, 311f }; // A-G-F-Eb (dramatic descent)
            float noteDuration = duration / notes.Length;

            for (int i = 0; i < samples; i++)
            {
                float t = (float)i / samples;
                int noteIndex = Mathf.Min((int)(t / (noteDuration / duration)), notes.Length - 1);

                float freq = notes[noteIndex];
                float phase = 2f * Mathf.PI * freq * t;

                // Dark, heavy sound with low harmonics
                float fundamental = Mathf.Sin(phase);
                float sub = Mathf.Sin(phase * 0.5f) * 0.4f;

                float envelope = Mathf.Exp(-1.5f * t);

                data[i] = (fundamental + sub) * envelope * 0.3f;
            }

            clip.SetData(data, 0);
            return clip;
        }

        // --- Music Generation ---

        /// <summary>
        /// Generate menu music - chill Afrobeat loop with kalimba-like tones
        /// </summary>
        private AudioClip GenerateMenuMusic()
        {
            float duration = 16f; // 16-second loop
            int samples = Mathf.CeilToInt(sampleRate * duration);
            AudioClip clip = AudioClip.Create("Generated_MenuMusic", samples, 1, sampleRate, false);

            float[] data = new float[samples];
            float bpm = 90f;
            float beatDuration = 60f / bpm;

            // Simple Afrobeat-inspired chord progression: I-IV-V-IV
            float[] chordRoots = { 261.63f, 349.23f, 392f, 349.23f }; // C-F-G-F

            for (int i = 0; i < samples; i++)
            {
                float t = (float)i / sampleRate;
                float loopT = t % duration;

                // Determine current chord (4 beats per chord)
                int chordIndex = Mathf.FloorToInt(loopT / (beatDuration * 4)) % chordRoots.Length;
                float root = chordRoots[chordIndex];

                // Arpeggio pattern (root - fifth - octave - fifth)
                float beatPhase = (loopT % beatDuration) / beatDuration;
                int arpNote = Mathf.FloorToInt(beatPhase * 4);
                float[] arpMultipliers = { 1f, 1.5f, 2f, 1.5f };
                float freq = root * arpMultipliers[arpNote];

                float phase = 2f * Mathf.PI * freq * t;

                // Kalimba-like timbre with soft harmonics
                float tone = Mathf.Sin(phase) * 0.5f + Mathf.Sin(phase * 2f) * 0.2f;

                // Gentle pluck envelope
                float pluckT = beatPhase * 4f % 1f;
                float envelope = Mathf.Exp(-4f * pluckT);

                data[i] = tone * envelope * 0.15f;
            }

            clip.SetData(data, 0);
            return clip;
        }

        /// <summary>
        /// Generate gameplay music at specific BPM with Coupe-Decale rhythm feel
        /// </summary>
        private AudioClip GenerateGameplayMusic(int bpm)
        {
            float duration = 32f; // 32-second loop
            int samples = Mathf.CeilToInt(sampleRate * duration);
            AudioClip clip = AudioClip.Create($"Generated_Gameplay{bpm}BPM", samples, 1, sampleRate, false);

            float[] data = new float[samples];
            float beatDuration = 60f / bpm;

            // Coupe-Decale inspired bass line (pentatonic)
            float[] bassNotes = { 130.81f, 146.83f, 164.81f, 196f, 220f }; // C2-D2-E2-G2-A2

            for (int i = 0; i < samples; i++)
            {
                float t = (float)i / sampleRate;
                float loopT = t % duration;

                // Bass line (one note per beat)
                int noteIndex = Mathf.FloorToInt(loopT / beatDuration) % bassNotes.Length;
                float bassFreq = bassNotes[noteIndex];
                float bassPhase = 2f * Mathf.PI * bassFreq * t;

                // Rich bass with sub harmonics
                float bass = Mathf.Sin(bassPhase) + Mathf.Sin(bassPhase * 0.5f) * 0.3f;

                // Rhythmic hi-hat pattern (16th notes)
                float sixteenthPhase = (loopT % (beatDuration / 4f)) / (beatDuration / 4f);
                float hihat = Random.Range(-1f, 1f) * Mathf.Exp(-20f * sixteenthPhase) * 0.3f;

                // Kick on beats 1 and 3
                bool isKickBeat = (Mathf.FloorToInt(loopT / beatDuration) % 4 == 0) ||
                                  (Mathf.FloorToInt(loopT / beatDuration) % 4 == 2);
                float kickPhase = (loopT % beatDuration) / beatDuration;
                float kick = isKickBeat ? Mathf.Sin(2f * Mathf.PI * 60f * kickPhase) * Mathf.Exp(-10f * kickPhase) * 0.5f : 0f;

                data[i] = (bass * 0.3f + hihat * 0.15f + kick * 0.4f);
            }

            clip.SetData(data, 0);
            return clip;
        }

        // --- Editor Helper ---

        #if UNITY_EDITOR
        [ContextMenu("Generate All Sounds Now")]
        private void GenerateAllSoundsEditor()
        {
            GenerateAllMissingSounds();
            Debug.Log("[ProceduralAudio] Sounds generated! Check the Console for clip names.");
        }
        #endif
    }
}
