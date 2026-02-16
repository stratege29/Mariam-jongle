using UnityEngine;
using System.Collections;
using MariamJongle.Core;

namespace MariamJongle.Gameplay
{
    /// <summary>
    /// Manages score calculation with timing bonuses and combo multipliers.
    /// Points are awarded based on how low the bar was when the player tapped.
    /// </summary>
    public class ScoreSystem : Singleton<ScoreSystem>
    {
        [Header("Score Values")]
        [SerializeField] private int basePoints = 10;
        [SerializeField] private int goodPoints = 30;
        [SerializeField] private int perfectPoints = 50;
        [SerializeField] private int clutchPoints = 100;
        [SerializeField] private int clutchGroovePoints = 200;
        [SerializeField] private float clutchGrooveGain = 12f;
        [SerializeField] private int starBaseBonus = 100;

        [Header("Thresholds (bar %)")]
        [SerializeField] private float goodThreshold = 40f;
        [SerializeField] private float perfectThreshold = 20f;
        [SerializeField] private float clutchThreshold = 10f;

        private int currentScore;
        private float temporaryScoreMultiplier = 1f;
        private Coroutine scoreMultiplierCoroutine;

        public int CurrentScore => currentScore;

        private void OnEnable()
        {
            GameEvents.OnMemberBarHit += HandleMemberBarHit;
            GameEvents.OnStarCollected += HandleStarCollected;
            GameEvents.OnScorePenalty += HandleScorePenalty;
        }

        private void OnDisable()
        {
            GameEvents.OnMemberBarHit -= HandleMemberBarHit;
            GameEvents.OnStarCollected -= HandleStarCollected;
            GameEvents.OnScorePenalty -= HandleScorePenalty;
        }

        public void ResetState()
        {
            currentScore = 0;
            temporaryScoreMultiplier = 1f;
            if (scoreMultiplierCoroutine != null)
            {
                StopCoroutine(scoreMultiplierCoroutine);
                scoreMultiplierCoroutine = null;
            }
            GameEvents.FireScoreChanged(currentScore);
        }

        public void SetTemporaryScoreMultiplier(float multiplier, float duration)
        {
            if (scoreMultiplierCoroutine != null)
                StopCoroutine(scoreMultiplierCoroutine);

            temporaryScoreMultiplier = multiplier;
            scoreMultiplierCoroutine = StartCoroutine(ScoreMultiplierCoroutine(duration));
        }

        private IEnumerator ScoreMultiplierCoroutine(float duration)
        {
            yield return new WaitForSeconds(duration);
            temporaryScoreMultiplier = 1f;
            scoreMultiplierCoroutine = null;
        }

        /// <summary>
        /// Scores based on the bar's pre-refill value (passed directly by BarController).
        /// Eliminates the race condition where Refill() could run before scoring reads the value.
        /// </summary>
        private void HandleMemberBarHit(string member, float barValue)
        {
            // Calculate points based on how low the bar was
            int points;
            string timing;

            if (barValue <= clutchThreshold)
            {
                // Check if on-beat for Clutch Groove (ultimate technique)
                bool isOnBeat = false;
                if (BeatTracker.Instance != null)
                {
                    isOnBeat = BeatTracker.Instance.EvaluateTapAccuracy() == "perfect";
                }

                if (isOnBeat)
                {
                    points = clutchGroovePoints;
                    timing = "CLUTCH GROOVE!";

                    if (GrooveSystem.Instance != null)
                        GrooveSystem.Instance.AddDirectGroove(clutchGrooveGain);

                    GameEvents.FireBeatAccuracy(member, clutchGroovePoints);
                }
                else
                {
                    points = clutchPoints;
                    timing = "CLUTCH!";
                }
            }
            else if (barValue <= perfectThreshold)
            {
                points = perfectPoints;
                timing = "PARFAIT!";
            }
            else if (barValue <= goodThreshold)
            {
                points = goodPoints;
                timing = "BON";
            }
            else
            {
                points = basePoints;
                timing = "";
            }

            // Apply combo multiplier
            int combo = ComboSystem.Instance != null ? ComboSystem.Instance.CurrentCombo : 0;
            float comboMultiplier = 1f + (combo * 0.1f);
            points = Mathf.RoundToInt(points * comboMultiplier);

            // Fever mode doubles points
            if (GameManager.Instance != null && GameManager.Instance.IsFeverMode)
            {
                points *= 2;
            }

            // Groove score multiplier
            if (GrooveSystem.Instance != null)
            {
                float grooveMult = GrooveSystem.Instance.GetScoreMultiplier();
                points = Mathf.RoundToInt(points * grooveMult);
            }

            // Beat accuracy bonus (tap on-beat = extra points)
            if (BeatTracker.Instance != null)
            {
                string accuracy = BeatTracker.Instance.EvaluateTapAccuracy();
                if (accuracy == "perfect")
                {
                    points += Mathf.RoundToInt(points * 0.5f); // +50%
                }
                else if (accuracy == "good")
                {
                    points += Mathf.RoundToInt(points * 0.2f); // +20%
                }
            }

            AddScore(points, timing);
        }

        private void HandleStarCollected(string member)
        {
            int combo = ComboSystem.Instance != null ? ComboSystem.Instance.CurrentCombo : 1;
            int bonus = starBaseBonus * Mathf.Max(combo, 1);

            // Groove multiplier on star bonus
            if (GrooveSystem.Instance != null)
                bonus = Mathf.RoundToInt(bonus * GrooveSystem.Instance.GetScoreMultiplier());

            AddScore(bonus, $"x{combo}!");
        }

        private void HandleScorePenalty(int amount)
        {
            currentScore = Mathf.Max(0, currentScore - amount);
            GameEvents.FireScoreChanged(currentScore);
            GameEvents.FireScorePopup(-amount, "PENALTY");
        }

        public void AddScore(int points, string type = "")
        {
            // Apply temporary bonus multiplier (Atalaku)
            if (temporaryScoreMultiplier > 1f)
            {
                points = Mathf.RoundToInt(points * temporaryScoreMultiplier);
            }

            currentScore += points;
            GameEvents.FireScoreChanged(currentScore);

            if (!string.IsNullOrEmpty(type))
            {
                GameEvents.FireScorePopup(points, type);
            }
        }

    }
}
