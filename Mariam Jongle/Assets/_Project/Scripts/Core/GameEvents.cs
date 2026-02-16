using System;
using UnityEngine;
using MariamJongle.Data;

namespace MariamJongle.Core
{
    /// <summary>
    /// Reason why a button tap was blocked by the fatigue system.
    /// </summary>
    public enum FatigueBlockReason
    {
        MemberOverheated,
        Cooldown
    }

    /// <summary>
    /// Central event bus for decoupled game communication.
    /// All game-wide events are declared here as static events.
    /// </summary>
    public static class GameEvents
    {
        // Reset all static events when entering Play mode (handles disabled domain reload)
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            OnGameStateChanged = null;
            OnGameStart = null;
            OnGameOver = null;
            OnGamePause = null;
            OnGameResume = null;
            OnButtonPressed = null;
            OnButtonAttempted = null;
            OnButtonBlocked = null;
            OnBarDepleted = null;
            OnBarValueChanged = null;
            OnMemberBarHit = null;
            OnScoreChanged = null;
            OnScorePopup = null;
            OnComboChanged = null;
            OnComboMilestone = null;
            OnComboLost = null;
            OnStarSpawned = null;
            OnStarCollected = null;
            OnStarMissed = null;
            OnMemberHit = null;
            OnSpeedMultiplierChanged = null;
            OnMusicBPMChanged = null;
            OnLevelCompleted = null;
            OnCaurisEarned = null;
            OnTutorialStart = null;
            OnTutorialStepChanged = null;
            OnTutorialComplete = null;
            OnSaveCompleted = null;
            OnSaveError = null;
            OnAdRewardEarned = null;
            OnAdFailed = null;
            OnItemPurchased = null;
            OnEquipmentChanged = null;
            OnLevelLoaded = null;
            OnLevelObjectiveProgress = null;
            OnLevelWon = null;
            OnStarThresholdReached = null;
            OnObjectiveCompleted = null;
            OnDifficultyPhaseChanged = null;
            OnLivesChanged = null;
            OnBallHeightChanged = null;
            OnBallDropped = null;
            OnBossPhaseChanged = null;
            OnMemberOverheated = null;
            OnMemberRecovered = null;
            OnFatigueChanged = null;
            OnBeat = null;
            OnBeatPhase = null;
            OnDjembeTap = null;
            OnGrooveChanged = null;
            OnGrooveTierChanged = null;
            OnFlowStateActivated = null;
            OnFlowStateEnded = null;
            OnBeatAccuracy = null;
            OnChainCombo = null;
            OnScreenFlash = null;
            OnMemberLayoutChanged = null;
            OnLevelIntroComplete = null;
            OnScorePenalty = null;
            OnForgivingDepletion = null;
            OnSpeedBurstStarted = null;
            OnSpeedBurstEnded = null;
            OnSpeedBurstWarning = null;
            OnDjembeBonusSpawned = null;
            OnDjembeBonusTapped = null;
            OnDjembeBonusActivated = null;
            OnDjembeBonusMissed = null;
            OnDjembeBonusEffectStarted = null;
            OnDjembeBonusEffectEnded = null;
        }

        // --- Game State ---
        public static event Action<GameState> OnGameStateChanged;
        public static event Action OnGameStart;
        public static event Action OnGameOver;
        public static event Action OnGamePause;
        public static event Action OnGameResume;

        // --- Input ---
        public static event Action<string> OnButtonPressed; // "pied", "tete", "epaule", "bonus"
        public static event Action<string> OnButtonAttempted; // Raw tap before fatigue gating
        public static event Action<string, FatigueBlockReason> OnButtonBlocked; // Tap rejected by fatigue

        // --- Fatigue ---
        public static event Action<string> OnMemberOverheated;        // member entered fatigue lockout
        public static event Action<string> OnMemberRecovered;         // member recovered from fatigue
        public static event Action<string, float> OnFatigueChanged;   // member, level 0-1

        // --- Bars ---
        public static event Action<string> OnBarDepleted;          // memberName
        public static event Action<string, float> OnBarValueChanged; // memberName, value
        public static event Action<string, float> OnMemberBarHit;  // memberName, barValueBeforeRefill

        // --- Score ---
        public static event Action<int> OnScoreChanged;
        public static event Action<int, string> OnScorePopup;     // points, type ("CLUTCH!", "PARFAIT!", etc.)

        // --- Combo ---
        public static event Action<int> OnComboChanged;
        public static event Action<int> OnComboMilestone;         // threshold reached
        public static event Action OnComboLost;

        // --- Stars ---
        public static event Action<string> OnStarSpawned;         // memberName
        public static event Action<string> OnStarCollected;       // memberName
        public static event Action<string> OnStarMissed;          // memberName

        // --- Mariam ---
        public static event Action<string, UnityEngine.Transform> OnMemberHit; // memberName, hitPoint

        // --- Difficulty ---
        public static event Action<float> OnSpeedMultiplierChanged;
        public static event Action<string> OnMusicBPMChanged;     // trackName

        // --- Progression ---
        public static event Action<string, int> OnLevelCompleted;  // levelId, stars
        public static event Action<int> OnCaurisEarned;

        // --- Tutorial ---
        public static event Action OnTutorialStart;
        public static event Action<int> OnTutorialStepChanged;
        public static event Action OnTutorialComplete;

        // --- Save ---
        public static event Action OnSaveCompleted;
        public static event Action<string> OnSaveError;

        // --- Ads ---
        public static event Action<string, int> OnAdRewardEarned;  // rewardType, amount
        public static event Action<string> OnAdFailed;

        // --- Shop ---
        public static event Action<string> OnItemPurchased;        // itemId
        public static event Action<string, EquipmentType> OnEquipmentChanged;

        // --- Level ---
        public static event Action<LevelData> OnLevelLoaded;
        public static event Action<float> OnLevelObjectiveProgress; // 0-1
        public static event Action<int> OnLevelWon;                // stars earned

        // --- Objective Progress ---
        public static event Action<int> OnStarThresholdReached;    // 1, 2, or 3
        public static event Action OnObjectiveCompleted;           // main objective reached

        // --- Difficulty ---
        public static event Action<int> OnDifficultyPhaseChanged;  // phase number

        // --- Lives ---
        public static event Action<int> OnLivesChanged;

        // --- Ball ---
        public static event Action<float> OnBallHeightChanged; // normalizedHeight (0 = ground, 1 = peak)
        public static event Action OnBallDropped;               // ball hit the ground

        // --- Beat & Rhythm ---
        public static event Action OnBeat;                              // Fired every beat
        public static event Action<float> OnBeatPhase;                  // 0-1 position within current beat
        public static event Action<string> OnDjembeTap;                 // "perfect", "good", "miss"

        // --- Groove ---
        public static event Action<float> OnGrooveChanged;              // 0-100 groove level
        public static event Action<int> OnGrooveTierChanged;            // 0-4 tier index
        public static event Action OnFlowStateActivated;                // Entered tier 4 (100%)
        public static event Action OnFlowStateEnded;                    // Left tier 4
        public static event Action<string, int> OnBeatAccuracy;         // member, bonus points
        public static event Action<int, bool> OnChainCombo;               // chainCount, isPerfect

        // --- Screen Effects ---
        /// <summary>
        /// Request a screen-wide color flash overlay.
        /// Color: flash color, float: max alpha, float: duration in seconds.
        /// </summary>
        public static event Action<Color, float, float> OnScreenFlash;

        // --- Boss ---
        /// <summary>
        /// Fired when a boss level transitions to a new phase.
        /// int: phase number (1-8 for level 1-16)
        /// string: pattern type name ("Sequence", "Random", "Mixed", etc.)
        /// </summary>
        public static event Action<int, string> OnBossPhaseChanged;

        // --- Invoke helpers ---
        public static void FireGameStateChanged(GameState state) => OnGameStateChanged?.Invoke(state);
        public static void FireGameStart() => OnGameStart?.Invoke();
        public static void FireGameOver() => OnGameOver?.Invoke();
        public static void FireGamePause() => OnGamePause?.Invoke();
        public static void FireGameResume() => OnGameResume?.Invoke();

        public static void FireButtonPressed(string member) => OnButtonPressed?.Invoke(member);
        public static void FireButtonAttempted(string member) => OnButtonAttempted?.Invoke(member);
        public static void FireButtonBlocked(string member, FatigueBlockReason reason) => OnButtonBlocked?.Invoke(member, reason);

        public static void FireBarDepleted(string member) => OnBarDepleted?.Invoke(member);
        public static void FireBarValueChanged(string member, float value) => OnBarValueChanged?.Invoke(member, value);
        public static void FireMemberBarHit(string member, float barValue) => OnMemberBarHit?.Invoke(member, barValue);

        public static void FireScoreChanged(int score) => OnScoreChanged?.Invoke(score);
        public static void FireScorePopup(int points, string type) => OnScorePopup?.Invoke(points, type);

        public static void FireComboChanged(int combo) => OnComboChanged?.Invoke(combo);
        public static void FireComboMilestone(int threshold) => OnComboMilestone?.Invoke(threshold);
        public static void FireComboLost() => OnComboLost?.Invoke();

        public static void FireStarSpawned(string member) => OnStarSpawned?.Invoke(member);
        public static void FireStarCollected(string member) => OnStarCollected?.Invoke(member);
        public static void FireStarMissed(string member) => OnStarMissed?.Invoke(member);

        public static void FireMemberHit(string member, UnityEngine.Transform hitPoint) => OnMemberHit?.Invoke(member, hitPoint);

        public static void FireSpeedMultiplierChanged(float multiplier) => OnSpeedMultiplierChanged?.Invoke(multiplier);
        public static void FireMusicBPMChanged(string trackName) => OnMusicBPMChanged?.Invoke(trackName);

        public static void FireLevelCompleted(string levelId, int stars) => OnLevelCompleted?.Invoke(levelId, stars);
        public static void FireCaurisEarned(int amount) => OnCaurisEarned?.Invoke(amount);

        public static void FireTutorialStart() => OnTutorialStart?.Invoke();
        public static void FireTutorialStepChanged(int step) => OnTutorialStepChanged?.Invoke(step);
        public static void FireTutorialComplete() => OnTutorialComplete?.Invoke();

        public static void FireSaveCompleted() => OnSaveCompleted?.Invoke();
        public static void FireSaveError(string error) => OnSaveError?.Invoke(error);

        public static void FireAdRewardEarned(string rewardType, int amount) => OnAdRewardEarned?.Invoke(rewardType, amount);
        public static void FireAdFailed(string reason) => OnAdFailed?.Invoke(reason);

        public static void FireItemPurchased(string itemId) => OnItemPurchased?.Invoke(itemId);
        public static void FireEquipmentChanged(string itemId, EquipmentType type) => OnEquipmentChanged?.Invoke(itemId, type);

        public static void FireLevelLoaded(LevelData levelData) => OnLevelLoaded?.Invoke(levelData);
        public static void FireLevelObjectiveProgress(float progress) => OnLevelObjectiveProgress?.Invoke(progress);
        public static void FireLevelWon(int stars) => OnLevelWon?.Invoke(stars);

        public static void FireStarThresholdReached(int star) => OnStarThresholdReached?.Invoke(star);
        public static void FireObjectiveCompleted() => OnObjectiveCompleted?.Invoke();

        public static void FireDifficultyPhaseChanged(int phase) => OnDifficultyPhaseChanged?.Invoke(phase);

        public static void FireLivesChanged(int lives) => OnLivesChanged?.Invoke(lives);

        public static void FireBallHeightChanged(float normalizedHeight) => OnBallHeightChanged?.Invoke(normalizedHeight);
        public static void FireBallDropped() => OnBallDropped?.Invoke();

        public static void FireBossPhaseChanged(int phase, string patternName) => OnBossPhaseChanged?.Invoke(phase, patternName);

        public static void FireBeat() => OnBeat?.Invoke();
        public static void FireBeatPhase(float phase) => OnBeatPhase?.Invoke(phase);
        public static void FireDjembeTap(string accuracy) => OnDjembeTap?.Invoke(accuracy);
        public static void FireGrooveChanged(float groove) => OnGrooveChanged?.Invoke(groove);
        public static void FireGrooveTierChanged(int tier) => OnGrooveTierChanged?.Invoke(tier);
        public static void FireFlowStateActivated() => OnFlowStateActivated?.Invoke();
        public static void FireFlowStateEnded() => OnFlowStateEnded?.Invoke();
        public static void FireBeatAccuracy(string member, int bonus) => OnBeatAccuracy?.Invoke(member, bonus);
        public static void FireChainCombo(int count, bool perfect) => OnChainCombo?.Invoke(count, perfect);

        public static void FireMemberOverheated(string member) => OnMemberOverheated?.Invoke(member);
        public static void FireMemberRecovered(string member) => OnMemberRecovered?.Invoke(member);
        public static void FireFatigueChanged(string member, float level) => OnFatigueChanged?.Invoke(member, level);

        public static void FireScreenFlash(Color color, float alpha, float duration) => OnScreenFlash?.Invoke(color, alpha, duration);

        // --- Member Layout ---
        public static event Action<int> OnMemberLayoutChanged;
        public static void FireMemberLayoutChanged(int activeCount) => OnMemberLayoutChanged?.Invoke(activeCount);

        // --- Level Intro ---
        public static event Action OnLevelIntroComplete;
        public static void FireLevelIntroComplete() => OnLevelIntroComplete?.Invoke();

        // --- Forgiving Mode ---
        public static event Action<int> OnScorePenalty;
        public static void FireScorePenalty(int amount) => OnScorePenalty?.Invoke(amount);

        public static event Action<string> OnForgivingDepletion;
        public static void FireForgivingDepletion(string member) => OnForgivingDepletion?.Invoke(member);

        // --- Speed Burst ---
        public static event Action OnSpeedBurstStarted;
        public static void FireSpeedBurstStarted() => OnSpeedBurstStarted?.Invoke();

        public static event Action OnSpeedBurstEnded;
        public static void FireSpeedBurstEnded() => OnSpeedBurstEnded?.Invoke();

        public static event Action<float> OnSpeedBurstWarning;
        public static void FireSpeedBurstWarning(float secondsLeft) => OnSpeedBurstWarning?.Invoke(secondsLeft);

        // --- Djembe Bonuses ---
        public static event Action<string, string, Sprite, int> OnDjembeBonusSpawned;   // bonusId, displayName, icon, beatsRemaining
        public static event Action<int, string> OnDjembeBonusTapped;                     // beatsRemaining, accuracy
        public static event Action<string, float> OnDjembeBonusActivated;                // bonusId, qualityMultiplier
        public static event Action<string> OnDjembeBonusMissed;                          // bonusId
        public static event Action<string, float> OnDjembeBonusEffectStarted;            // bonusId, duration
        public static event Action<string> OnDjembeBonusEffectEnded;                     // bonusId

        public static void FireDjembeBonusSpawned(string bonusId, string displayName, Sprite icon, int beatsRemaining)
            => OnDjembeBonusSpawned?.Invoke(bonusId, displayName, icon, beatsRemaining);
        public static void FireDjembeBonusTapped(int beatsRemaining, string accuracy)
            => OnDjembeBonusTapped?.Invoke(beatsRemaining, accuracy);
        public static void FireDjembeBonusActivated(string bonusId, float quality)
            => OnDjembeBonusActivated?.Invoke(bonusId, quality);
        public static void FireDjembeBonusMissed(string bonusId)
            => OnDjembeBonusMissed?.Invoke(bonusId);
        public static void FireDjembeBonusEffectStarted(string bonusId, float duration)
            => OnDjembeBonusEffectStarted?.Invoke(bonusId, duration);
        public static void FireDjembeBonusEffectEnded(string bonusId)
            => OnDjembeBonusEffectEnded?.Invoke(bonusId);
    }
}
