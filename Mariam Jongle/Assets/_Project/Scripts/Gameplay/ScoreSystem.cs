using UnityEngine;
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
        [SerializeField] private int starBaseBonus = 100;

        [Header("Thresholds (bar %)")]
        [SerializeField] private float goodThreshold = 40f;
        [SerializeField] private float perfectThreshold = 20f;
        [SerializeField] private float clutchThreshold = 10f;

        private int currentScore;

        public int CurrentScore => currentScore;

        private void OnEnable()
        {
            GameEvents.OnButtonPressed += HandleButtonPressed;
            GameEvents.OnStarCollected += HandleStarCollected;
        }

        private void OnDisable()
        {
            GameEvents.OnButtonPressed -= HandleButtonPressed;
            GameEvents.OnStarCollected -= HandleStarCollected;
        }

        public void ResetState()
        {
            currentScore = 0;
            GameEvents.FireScoreChanged(currentScore);
        }

        private void HandleButtonPressed(string member)
        {
            if (member == "bonus") return; // Bonus doesn't give regular points

            // Get the bar value via GameManager references (no FindObjectsOfType)
            BarController bar = FindBarByMember(member);
            if (bar == null) return;

            float barValue = bar.CurrentValue;

            // Calculate points based on timing
            int points;
            string timing;

            if (barValue <= clutchThreshold)
            {
                points = clutchPoints;
                timing = "CLUTCH!";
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

            AddScore(points, timing);
        }

        private void HandleStarCollected(string member)
        {
            int combo = ComboSystem.Instance != null ? ComboSystem.Instance.CurrentCombo : 1;
            int bonus = starBaseBonus * Mathf.Max(combo, 1);
            AddScore(bonus, $"x{combo}!");
        }

        public void AddScore(int points, string type = "")
        {
            currentScore += points;
            GameEvents.FireScoreChanged(currentScore);

            if (!string.IsNullOrEmpty(type))
            {
                GameEvents.FireScorePopup(points, type);
            }
        }

        private BarController FindBarByMember(string member)
        {
            if (GameManager.Instance == null) return null;

            BarController[] bars = GameManager.Instance.Bars;
            if (bars == null) return null;

            foreach (var bar in bars)
            {
                if (bar.MemberName == member)
                    return bar;
            }

            return null;
        }
    }
}
