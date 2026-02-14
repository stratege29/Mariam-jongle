using UnityEngine;
using MariamJongle.Core;
using MariamJongle.Data;

namespace MariamJongle.Gameplay
{
    /// <summary>
    /// Precise beat tracker synced to audio. Fires OnBeat each beat,
    /// OnBeatPhase each frame, and exposes proximity/accuracy helpers
    /// used by GrooveSystem, RhythmSystem, and visual feedback.
    /// </summary>
    public class BeatTracker : Singleton<BeatTracker>
    {
        [Header("BPM")]
        [SerializeField] private float initialBPM = 90f;

        [Header("Accuracy Windows")]
        [SerializeField] private float perfectWindow = 0.100f; // +/-100ms
        [SerializeField] private float goodWindow = 0.200f;    // +/-200ms

        private float currentBPM;
        private float beatInterval;
        private float timeSinceLastBeat;
        private int beatCount;

        // Optional audio sync source
        private AudioSource syncSource;

        // Rhythm pattern (null = every beat is a tap beat)
        private RhythmPatternData currentPattern;

        // --- Public API ---
        public float CurrentBPM => currentBPM;
        public float BeatInterval => beatInterval;
        public int BeatCount => beatCount;
        public float BeatPhase => beatInterval > 0f ? Mathf.Clamp01(timeSinceLastBeat / beatInterval) : 0f;
        public float PerfectWindow => perfectWindow;
        public float GoodWindow => goodWindow;
        public RhythmPatternData CurrentPattern => currentPattern;

        protected override void Awake()
        {
            base.Awake();
            currentBPM = initialBPM;
            UpdateBeatInterval();
        }

        private void Update()
        {
            if (GameManager.Instance == null) return;
            if (GameManager.Instance.CurrentState != GameState.Playing) return;

            // Advance timer
            timeSinceLastBeat += Time.deltaTime;

            // Fire beat phase each frame (for visuals)
            float phase = BeatPhase;
            GameEvents.FireBeatPhase(phase);

            // Check if we crossed a beat boundary
            while (timeSinceLastBeat >= beatInterval)
            {
                timeSinceLastBeat -= beatInterval;
                beatCount++;
                GameEvents.FireBeat();
            }
        }

        public void SetBPM(float bpm)
        {
            if (bpm <= 0f) return;
            currentBPM = bpm;
            UpdateBeatInterval();
        }

        public void ResetState()
        {
            timeSinceLastBeat = 0f;
            beatCount = 0;
            currentBPM = initialBPM;
            currentPattern = null;
            UpdateBeatInterval();
        }

        /// <summary>
        /// Sets the rhythm pattern for the current level.
        /// Called by LevelManager when loading a level.
        /// </summary>
        public void SetPattern(RhythmPatternData pattern)
        {
            currentPattern = pattern;
        }

        /// <summary>
        /// Returns true if the current beat expects a djembe tap.
        /// If no pattern is set, every beat is a tap beat (classic behavior).
        /// </summary>
        public bool IsCurrentBeatTapBeat()
        {
            if (currentPattern == null) return true;
            return currentPattern.IsTapBeat(beatCount);
        }

        /// <summary>
        /// Distance in seconds to the nearest beat (before or after).
        /// 0 = exactly on the beat, max = BeatInterval/2.
        /// </summary>
        public float GetBeatProximity()
        {
            if (beatInterval <= 0f) return float.MaxValue;
            float distForward = beatInterval - timeSinceLastBeat;
            float distBackward = timeSinceLastBeat;
            return Mathf.Min(distForward, distBackward);
        }

        /// <summary>
        /// Evaluate tap accuracy relative to the nearest beat.
        /// Returns "perfect" (within perfectWindow), "good" (within goodWindow), or "miss".
        /// </summary>
        public string EvaluateTapAccuracy()
        {
            float proximity = GetBeatProximity();
            if (proximity <= perfectWindow) return "perfect";
            if (proximity <= goodWindow) return "good";
            return "miss";
        }

        /// <summary>
        /// Returns time until the next beat (useful for quantized spawns).
        /// </summary>
        public float TimeToNextBeat()
        {
            if (beatInterval <= 0f) return 0f;
            return beatInterval - timeSinceLastBeat;
        }

        /// <summary>
        /// Sync internal timer to an AudioSource to prevent drift.
        /// Call periodically (e.g. every few seconds) when music is playing.
        /// </summary>
        public void SyncToAudioSource(AudioSource source)
        {
            if (source == null || !source.isPlaying || beatInterval <= 0f) return;
            syncSource = source;
            float audioTime = source.time;
            float beatsElapsed = audioTime / beatInterval;
            timeSinceLastBeat = (beatsElapsed % 1f) * beatInterval;
            beatCount = Mathf.FloorToInt(beatsElapsed);
        }

        private void UpdateBeatInterval()
        {
            beatInterval = currentBPM > 0f ? 60f / currentBPM : 0.667f;
        }

        // --- Test helpers (internal access for EditMode tests) ---

        /// <summary>
        /// Directly set timeSinceLastBeat for testing purposes.
        /// </summary>
        internal void SetTimeSinceLastBeat(float time)
        {
            timeSinceLastBeat = time;
        }

        /// <summary>
        /// Get current timeSinceLastBeat for testing.
        /// </summary>
        internal float GetTimeSinceLastBeat() => timeSinceLastBeat;
    }
}
