using UnityEngine;

namespace MariamJongle.Data
{
    /// <summary>
    /// Tracks all runtime gameplay state for the current level session.
    /// Used by ObjectiveTracker to evaluate objectives.
    /// </summary>
    [System.Serializable]
    public class GameplayState
    {
        [Header("Score")]
        public int currentScore;
        public int highScore;

        [Header("Time")]
        public float elapsedTime;
        public float remainingTime;

        [Header("Combo")]
        public int currentCombo;
        public int maxCombo;
        public int starsCollected;
        public int missedStars;

        [Header("Taps By Member")]
        public int piedTaps;
        public int teteTaps;
        public int epauleTaps;
        public int bonusTaps;

        [Header("Tap Quality")]
        public int totalTaps;
        public int normalTaps;
        public int goodTaps;
        public int perfectTaps;
        public int clutchTaps;

        [Header("Game State")]
        public bool isPlaying;
        public bool isPaused;
        public bool isGameOver;
        public bool isVictory;

        public void ResetState()
        {
            currentScore = 0;
            elapsedTime = 0f;
            remainingTime = 0f;
            currentCombo = 0;
            maxCombo = 0;
            starsCollected = 0;
            missedStars = 0;
            piedTaps = 0;
            teteTaps = 0;
            epauleTaps = 0;
            bonusTaps = 0;
            totalTaps = 0;
            normalTaps = 0;
            goodTaps = 0;
            perfectTaps = 0;
            clutchTaps = 0;
            isPlaying = false;
            isPaused = false;
            isGameOver = false;
            isVictory = false;
        }

        public void RegisterTap(MemberType member, TapQuality quality)
        {
            totalTaps++;
            switch (member)
            {
                case MemberType.Pied: piedTaps++; break;
                case MemberType.Tete: teteTaps++; break;
                case MemberType.Epaule: epauleTaps++; break;
                case MemberType.Bonus: bonusTaps++; break;
            }
            switch (quality)
            {
                case TapQuality.Normal: normalTaps++; break;
                case TapQuality.Good: goodTaps++; break;
                case TapQuality.Perfect: perfectTaps++; break;
                case TapQuality.Clutch: clutchTaps++; break;
            }
        }

        public void CollectStar()
        {
            starsCollected++;
            currentCombo++;
            if (currentCombo > maxCombo) maxCombo = currentCombo;
        }

        public void MissStar()
        {
            missedStars++;
            currentCombo = 0;
        }

        public int GetMemberTaps(MemberType member)
        {
            return member switch
            {
                MemberType.Pied => piedTaps,
                MemberType.Tete => teteTaps,
                MemberType.Epaule => epauleTaps,
                MemberType.Bonus => bonusTaps,
                _ => 0
            };
        }
    }

    public enum TapQuality
    {
        Normal,     // Bar > 40%
        Good,       // Bar 20-40%
        Perfect,    // Bar 10-20%
        Clutch      // Bar < 10%
    }
}
