using UnityEngine;
using MariamJongle.Core;

namespace MariamJongle.Gameplay
{
    /// <summary>
    /// Groove gauge system (0-100). Reacts to djembe taps evaluated by BeatTracker.
    /// Exposes drain/score/star/combo multipliers read by other gameplay systems.
    /// Manages tier transitions (Silence → Cadence → Rythme → Transe → Flow State).
    /// </summary>
    public class GrooveSystem : Singleton<GrooveSystem>
    {
        // --- Groove gains/losses per tap ---
        private const float PerfectBeatGain = 8f;
        private const float GoodBeatGain = 3f;
        private const float MissBeatLoss = 5f;
        private const float DecayPerBeat = 2f;
        private const float OverheatBeatGain = 4f;
        private const float RestBeatPenalty = 3f;

        // --- Tier thresholds (0=Silence, 1=Cadence, 2=Rythme, 3=Transe, 4=Flow) ---
        private static readonly float[] TierThresholds = { 0f, 25f, 50f, 75f, 100f };
        private static readonly string[] TierNames = { "Silence", "Cadence", "Rythme", "Transe", "Flow State" };

        // --- Multipliers per tier ---
        private static readonly float[] DrainMultipliers = { 1.0f, 0.85f, 0.75f, 0.65f, 0.50f };
        private static readonly float[] ScoreMultipliers = { 1.0f, 1.1f, 1.25f, 1.5f, 2.0f };
        private static readonly float[] StarSpawnMultipliers = { 1.0f, 1.1f, 1.2f, 1.3f, 1.3f };
        private static readonly float[] ComboTimeoutMultipliers = { 1.0f, 1.0f, 1.0f, 2.0f, 2.0f };

        // --- Flow State ---
        private const float FlowStateDuration = 5f;

        // --- Runtime state ---
        private float grooveLevel;
        private int grooveTier;
        private bool isFlowState;
        private float flowTimer;
        private bool tappedThisBeat;

        // --- Public API ---
        public float GrooveLevel => grooveLevel;
        public int GrooveTier => grooveTier;
        public bool IsFlowState => isFlowState;
        public float FlowStateTimer => flowTimer;

        public float GetDrainMultiplier() => DrainMultipliers[grooveTier];
        public float GetScoreMultiplier() => ScoreMultipliers[grooveTier];
        public float GetStarSpawnMultiplier() => StarSpawnMultipliers[grooveTier];
        public float GetComboTimeoutMultiplier() => ComboTimeoutMultipliers[grooveTier];
        public string GetTierName() => TierNames[grooveTier];

        private void OnEnable()
        {
            GameEvents.OnBeat += HandleBeat;
        }

        private void OnDisable()
        {
            GameEvents.OnBeat -= HandleBeat;
        }

        private void Update()
        {
            if (!isFlowState) return;

            // Flow State countdown
            flowTimer -= Time.deltaTime;
            if (flowTimer <= 0f)
            {
                ExitFlowState();
            }
        }

        /// <summary>
        /// Called by InputManager when the djembe button is pressed.
        /// Evaluates timing via BeatTracker and adjusts groove accordingly.
        /// </summary>
        public void HandleDjembeTap()
        {
            if (GameManager.Instance == null) return;
            if (GameManager.Instance.CurrentState != GameState.Playing) return;

            tappedThisBeat = true;

            string accuracy = "miss";
            if (BeatTracker.Instance != null)
            {
                accuracy = BeatTracker.Instance.EvaluateTapAccuracy();
            }

            // If a bonus is active, route the tap to the bonus system
            if (DjembeBonusManager.Instance != null && DjembeBonusManager.Instance.IsBonusActive)
            {
                bool consumed = DjembeBonusManager.Instance.TryActivateBonusBeat(accuracy);
                if (consumed)
                {
                    // Fire event for UI feedback but skip normal groove processing
                    GameEvents.FireDjembeTap(accuracy);
                    return;
                }
            }

            // Normal groove tap processing
            bool isTapBeat = BeatTracker.Instance != null
                ? BeatTracker.Instance.IsCurrentBeatTapBeat()
                : true;

            if (isTapBeat)
            {
                switch (accuracy)
                {
                    case "perfect":
                        ModifyGroove(PerfectBeatGain);
                        break;
                    case "good":
                        ModifyGroove(GoodBeatGain);
                        break;
                    default:
                        ModifyGroove(-MissBeatLoss);
                        break;
                }
            }
            else
            {
                ModifyGroove(-RestBeatPenalty);
                accuracy = "rest_miss";
            }

            GameEvents.FireDjembeTap(accuracy);
        }

        /// <summary>
        /// Called when djembe is tapped during a member overheat.
        /// Gives reduced groove gain + can accelerate fatigue recovery.
        /// </summary>
        public void HandleDjembeTapDuringOverheat()
        {
            tappedThisBeat = true;

            string accuracy = "good";
            if (BeatTracker.Instance != null)
            {
                accuracy = BeatTracker.Instance.EvaluateTapAccuracy();
            }

            if (accuracy == "perfect" || accuracy == "good")
            {
                ModifyGroove(OverheatBeatGain);
            }

            GameEvents.FireDjembeTap(accuracy);
        }

        public void ResetState()
        {
            grooveLevel = 0f;
            grooveTier = 0;
            isFlowState = false;
            flowTimer = 0f;
            tappedThisBeat = false;
        }

        /// <summary>
        /// Direct groove modification from external sources (Clutch Groove, Chain Combo).
        /// Bypasses the djembe tap logic.
        /// </summary>
        public void AddDirectGroove(float amount)
        {
            ModifyGroove(amount);
        }

        // --- Internal ---

        private void HandleBeat()
        {
            // Griot mode: groove doesn't decay
            if (GameManager.Instance != null && GameManager.Instance.IsGriotMode)
            {
                tappedThisBeat = false;
                return;
            }

            bool isTapBeat = BeatTracker.Instance != null
                ? BeatTracker.Instance.IsCurrentBeatTapBeat()
                : true;

            // Only decay if this was a tap beat and the player didn't tap.
            // Rest beats: no penalty for correctly staying silent.
            if (isTapBeat && !tappedThisBeat)
            {
                ModifyGroove(-DecayPerBeat);
            }

            tappedThisBeat = false;
        }

        private void ModifyGroove(float delta)
        {
            // Fever mode: gains are x1.5
            if (delta > 0f && GameManager.Instance != null && GameManager.Instance.IsFeverMode)
            {
                delta *= 1.5f;
            }

            int oldTier = grooveTier;
            grooveLevel = Mathf.Clamp(grooveLevel + delta, 0f, 100f);
            grooveTier = CalculateTier(grooveLevel);

            GameEvents.FireGrooveChanged(grooveLevel);

            if (grooveTier != oldTier)
            {
                GameEvents.FireGrooveTierChanged(grooveTier);

                if (grooveTier == 4 && oldTier < 4)
                {
                    EnterFlowState();
                }
                else if (grooveTier < 4 && oldTier == 4)
                {
                    ExitFlowState();
                }
            }
        }

        private static int CalculateTier(float level)
        {
            // Tier 4 requires exactly 100
            if (level >= 100f) return 4;
            if (level >= 75f) return 3;
            if (level >= 50f) return 2;
            if (level >= 25f) return 1;
            return 0;
        }

        private void EnterFlowState()
        {
            isFlowState = true;
            flowTimer = FlowStateDuration;
            GameEvents.FireFlowStateActivated();
        }

        private void ExitFlowState()
        {
            isFlowState = false;
            flowTimer = 0f;
            // Drop groove slightly below 100 to exit tier 4
            grooveLevel = Mathf.Min(grooveLevel, 99f);
            grooveTier = CalculateTier(grooveLevel);
            GameEvents.FireFlowStateEnded();
            GameEvents.FireGrooveTierChanged(grooveTier);
        }

        // --- Test helpers (internal access for EditMode tests) ---

        internal void TestModifyGroove(float delta)
        {
            ModifyGroove(delta);
        }

        internal void SetGrooveLevel(float level)
        {
            grooveLevel = Mathf.Clamp(level, 0f, 100f);
            grooveTier = CalculateTier(grooveLevel);
        }
    }
}
