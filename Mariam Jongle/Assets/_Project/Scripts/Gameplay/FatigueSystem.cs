using UnityEngine;
using MariamJongle.Core;

namespace MariamJongle.Gameplay
{
    /// <summary>
    /// Limits button spam via per-member fatigue zones.
    /// Tracks taps in a rolling time window per member. When a member exceeds
    /// the tap threshold, it becomes "overheated" and taps are hard-blocked
    /// until the recovery period elapses.
    ///
    /// Design: invisible to good players (normal rotation never triggers fatigue).
    /// Only degenerate spam on a single button is punished.
    ///
    /// Interactions:
    /// - Griot mode: fatigue suspended (invincible)
    /// - Fever mode: thresholds +50% (character is "fired up")
    /// - Tutorial levels 1-1 to 1-3: disabled
    /// - Levels 1-4 to 1-8: gentle thresholds (x1.5)
    /// </summary>
    public class FatigueSystem : Singleton<FatigueSystem>
    {
        [Header("Fatigue Window")]
        [SerializeField] private float fatigueWindow = 3.0f;

        [Header("Tap Thresholds (taps within window before overheat)")]
        [SerializeField] private int piedThreshold = 6;
        [SerializeField] private int teteThreshold = 5;
        [SerializeField] private int epauleThreshold = 4;

        [Header("Recovery")]
        [SerializeField] private float recoveryTime = 2.5f;

        [Header("Duplicate Tap Filter")]
        [SerializeField] private float minTapInterval = 0.05f;

        [Header("Tutorial Leniency")]
        [SerializeField] private float gentleThresholdMultiplier = 1.5f;

        // Per-member state
        private MemberFatigueState piedState;
        private MemberFatigueState teteState;
        private MemberFatigueState epauleState;

        private bool systemEnabled = true;
        private const int RingBufferSize = 16;

        private struct MemberFatigueState
        {
            public float[] tapTimestamps;
            public int writeIndex;
            public int tapCount;
            public bool isOverheated;
            public float recoveryTimer;
            public float lastTapTime;
            public float lastWarningLevel;
        }

        protected override void Awake()
        {
            base.Awake();
            InitBuffers();
        }

        private void OnEnable()
        {
            GameEvents.OnButtonAttempted += HandleButtonAttempted;
        }

        private void OnDisable()
        {
            GameEvents.OnButtonAttempted -= HandleButtonAttempted;
        }

        private void Update()
        {
            if (!systemEnabled) return;
            if (GameManager.Instance == null) return;
            if (GameManager.Instance.CurrentState != GameState.Playing) return;

            UpdateMemberRecovery(ref piedState, "pied");
            UpdateMemberRecovery(ref teteState, "tete");
            UpdateMemberRecovery(ref epauleState, "epaule");
        }

        public void ResetState()
        {
            InitBuffers();
            systemEnabled = ShouldBeEnabled();
        }

        /// <summary>
        /// Check if the fatigue system should be active for the current level.
        /// Disabled for tutorial levels 1-1 to 1-3.
        /// </summary>
        private bool ShouldBeEnabled()
        {
            if (LevelManager.Instance == null) return true;
            var level = LevelManager.Instance.CurrentLevel;
            if (level == null) return true;

            // Disabled for levels 1-1, 1-2, 1-3
            if (level.worldIndex == 1 && level.levelIndex <= 3)
                return false;

            return true;
        }

        /// <summary>
        /// Returns true if current level is in the "gentle" range (1-4 to 1-8).
        /// Thresholds are multiplied by gentleThresholdMultiplier.
        /// </summary>
        private bool IsGentleLevel()
        {
            if (LevelManager.Instance == null) return false;
            var level = LevelManager.Instance.CurrentLevel;
            if (level == null) return false;

            return level.worldIndex == 1 && level.levelIndex >= 4 && level.levelIndex <= 8;
        }

        private int GetThreshold(string member)
        {
            int baseThreshold = member switch
            {
                "pied" => piedThreshold,
                "tete" => teteThreshold,
                "epaule" => epauleThreshold,
                _ => 6
            };

            // Fever mode: +50% threshold (more lenient)
            if (GameManager.Instance != null && GameManager.Instance.IsFeverMode)
                baseThreshold = Mathf.CeilToInt(baseThreshold * 1.5f);

            // Gentle levels: x1.5 threshold
            if (IsGentleLevel())
                baseThreshold = Mathf.CeilToInt(baseThreshold * gentleThresholdMultiplier);

            // Difficulty phase scaling: tighten in phases 3-4, loosen in phase 5
            if (DifficultyManager.Instance != null)
            {
                int phase = DifficultyManager.Instance.CurrentPhase;
                baseThreshold = phase switch
                {
                    3 => baseThreshold,                                    // no change
                    4 => baseThreshold,                                    // no change (window shrinks instead)
                    5 => baseThreshold + 1,                                // +1 tap allowed (speed demands it)
                    _ => baseThreshold
                };
            }

            return baseThreshold;
        }

        private float GetEffectiveWindow()
        {
            float window = fatigueWindow;

            if (DifficultyManager.Instance != null)
            {
                int phase = DifficultyManager.Instance.CurrentPhase;
                window = phase switch
                {
                    3 => fatigueWindow - 0.3f,
                    4 => fatigueWindow - 0.5f,
                    5 => fatigueWindow - 0.5f,
                    _ => fatigueWindow
                };
            }

            return Mathf.Max(window, 1.5f);
        }

        private void HandleButtonAttempted(string member)
        {
            // Bonus button bypasses fatigue entirely
            if (member == "bonus")
            {
                GameEvents.FireButtonPressed(member);
                return;
            }

            // System disabled (tutorial levels)
            if (!systemEnabled)
            {
                GameEvents.FireButtonPressed(member);
                return;
            }

            // Griot mode: fatigue suspended
            if (GameManager.Instance != null && GameManager.Instance.IsGriotMode)
            {
                GameEvents.FireButtonPressed(member);
                return;
            }

            ref MemberFatigueState state = ref GetStateRef(member);

            // Duplicate tap filter (accidental double-tap)
            if (Time.time - state.lastTapTime < minTapInterval)
            {
                GameEvents.FireButtonBlocked(member, FatigueBlockReason.Cooldown);
                return;
            }

            // Hard block if overheated
            if (state.isOverheated)
            {
                GameEvents.FireButtonBlocked(member, FatigueBlockReason.MemberOverheated);
                return;
            }

            // Record the tap
            RecordTap(ref state);

            // Count taps within the rolling window
            float window = GetEffectiveWindow();
            int tapsInWindow = CountTapsInWindow(ref state, window);
            int threshold = GetThreshold(member);

            // Fire warning level
            float warningLevel = Mathf.Clamp01((float)tapsInWindow / threshold);
            if (!Mathf.Approximately(warningLevel, state.lastWarningLevel))
            {
                state.lastWarningLevel = warningLevel;
                GameEvents.FireFatigueChanged(member, warningLevel);
            }

            // Check if this tap crosses the threshold
            if (tapsInWindow >= threshold)
            {
                // Enter overheated state
                state.isOverheated = true;
                state.recoveryTimer = recoveryTime;
                GameEvents.FireMemberOverheated(member);
                GameEvents.FireButtonBlocked(member, FatigueBlockReason.MemberOverheated);
                return;
            }

            // Tap allowed - rotation rewards: rest the OTHER members
            RestOtherMembers(member);

            // Fire the normal button pressed event
            GameEvents.FireButtonPressed(member);
        }

        /// <summary>
        /// When a tap goes through on one member, clear fatigue on the others.
        /// This rewards rotation: tapping "tete" rests "pied" and "epaule".
        /// If another member was overheated, end the overheat immediately.
        /// </summary>
        private void RestOtherMembers(string activeMember)
        {
            if (activeMember != "pied") RestMember(ref piedState, "pied");
            if (activeMember != "tete") RestMember(ref teteState, "tete");
            if (activeMember != "epaule") RestMember(ref epauleState, "epaule");
        }

        private void RestMember(ref MemberFatigueState state, string member)
        {
            bool wasOverheated = state.isOverheated;

            // Clear tap history
            state.tapCount = 0;
            state.writeIndex = 0;

            // End overheat if active
            if (state.isOverheated)
            {
                state.isOverheated = false;
                state.recoveryTimer = 0f;
            }

            // Fire events if state changed
            if (state.lastWarningLevel > 0f)
            {
                state.lastWarningLevel = 0f;
                GameEvents.FireFatigueChanged(member, 0f);
            }

            if (wasOverheated)
            {
                GameEvents.FireMemberRecovered(member);
            }
        }

        private void UpdateMemberRecovery(ref MemberFatigueState state, string member)
        {
            if (!state.isOverheated) return;

            state.recoveryTimer -= Time.deltaTime;

            if (state.recoveryTimer <= 0f)
            {
                state.isOverheated = false;
                state.recoveryTimer = 0f;
                state.lastWarningLevel = 0f;

                // Clear tap history so the player starts fresh
                state.tapCount = 0;
                state.writeIndex = 0;

                GameEvents.FireFatigueChanged(member, 0f);
                GameEvents.FireMemberRecovered(member);
            }
        }

        private void RecordTap(ref MemberFatigueState state)
        {
            state.lastTapTime = Time.time;
            state.tapTimestamps[state.writeIndex] = Time.time;
            state.writeIndex = (state.writeIndex + 1) % RingBufferSize;
            if (state.tapCount < RingBufferSize)
                state.tapCount++;
        }

        private int CountTapsInWindow(ref MemberFatigueState state, float window)
        {
            float cutoff = Time.time - window;
            int count = 0;

            for (int i = 0; i < state.tapCount; i++)
            {
                if (state.tapTimestamps[i] >= cutoff)
                    count++;
            }

            return count;
        }

        private ref MemberFatigueState GetStateRef(string member)
        {
            switch (member)
            {
                case "pied": return ref piedState;
                case "tete": return ref teteState;
                case "epaule": return ref epauleState;
                default: return ref piedState;
            }
        }

        private void InitBuffers()
        {
            piedState = CreateFreshState();
            teteState = CreateFreshState();
            epauleState = CreateFreshState();
        }

        private MemberFatigueState CreateFreshState()
        {
            return new MemberFatigueState
            {
                tapTimestamps = new float[RingBufferSize],
                writeIndex = 0,
                tapCount = 0,
                isOverheated = false,
                recoveryTimer = 0f,
                lastTapTime = -1f,
                lastWarningLevel = 0f
            };
        }

        // --- Public API for other systems ---

        public bool IsMemberOverheated(string member) => GetStateRef(member).isOverheated;

        public float GetFatigueLevel(string member)
        {
            if (!systemEnabled) return 0f;

            ref MemberFatigueState state = ref GetStateRef(member);
            if (state.isOverheated) return 1f;

            float window = GetEffectiveWindow();
            int tapsInWindow = CountTapsInWindow(ref state, window);
            int threshold = GetThreshold(member);

            return Mathf.Clamp01((float)tapsInWindow / threshold);
        }

        public bool IsEnabled => systemEnabled;
    }
}
