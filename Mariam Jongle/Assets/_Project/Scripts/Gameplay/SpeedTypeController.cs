using UnityEngine;
using MariamJongle.Core;
using MariamJongle.Data;

namespace MariamJongle.Gameplay
{
    /// <summary>
    /// Modulates the drain speed multiplier based on the level's SpeedType.
    /// Called each frame by DifficultyManager after base speed calculation.
    /// </summary>
    public class SpeedTypeController : Singleton<SpeedTypeController>
    {
        private SpeedType currentType = SpeedType.Constant;
        private float levelBaseSpeed = 1f;
        private float gameTime;

        // Burst state
        private bool isBursting;
        private float burstTimer;
        private float nextBurstTime;
        private const float BurstDuration = 3f;
        private const float BurstMultiplier = 1.8f;
        private const float BurstInterval = 15f;
        private const float BurstWarningTime = 1.5f;

        // Wave state
        private const float WavePeriod = 8f;
        private const float WaveAmplitude = 0.3f;

        public bool IsBursting => isBursting;

        public void Configure(SpeedType type, float baseSpeed)
        {
            currentType = type;
            levelBaseSpeed = baseSpeed;
            gameTime = 0f;
            isBursting = false;
            burstTimer = 0f;
            nextBurstTime = BurstInterval;
        }

        public float GetModifiedSpeed(float baseMultiplier, float deltaTime)
        {
            gameTime += deltaTime;

            return currentType switch
            {
                SpeedType.Constant    => baseMultiplier,
                SpeedType.Staggered   => baseMultiplier,
                SpeedType.Wave        => CalculateWaveSpeed(baseMultiplier),
                SpeedType.Burst       => CalculateBurstSpeed(baseMultiplier),
                SpeedType.Progressive => CalculateProgressiveSpeed(baseMultiplier),
                SpeedType.Inverse     => CalculateInverseSpeed(baseMultiplier),
                _                     => baseMultiplier
            };
        }

        public float GetStaggeredMemberMultiplier(string member)
        {
            if (currentType != SpeedType.Staggered) return 1f;

            return member switch
            {
                "pied"   => 0.8f,
                "tete"   => 1.0f,
                "epaule" => 1.3f,
                _        => 1f
            };
        }

        private float CalculateWaveSpeed(float baseMultiplier)
        {
            float wave = Mathf.Sin(gameTime * (2f * Mathf.PI / WavePeriod));
            return baseMultiplier + (wave * WaveAmplitude * levelBaseSpeed);
        }

        private float CalculateBurstSpeed(float baseMultiplier)
        {
            if (isBursting)
            {
                burstTimer -= Time.deltaTime;
                if (burstTimer <= 0f)
                {
                    isBursting = false;
                    nextBurstTime = gameTime + BurstInterval;
                    GameEvents.FireSpeedBurstEnded();
                }
                return baseMultiplier * BurstMultiplier;
            }

            if (gameTime >= nextBurstTime - BurstWarningTime && gameTime < nextBurstTime)
            {
                GameEvents.FireSpeedBurstWarning(nextBurstTime - gameTime);
            }

            if (gameTime >= nextBurstTime)
            {
                isBursting = true;
                burstTimer = BurstDuration;
                GameEvents.FireSpeedBurstStarted();
                return baseMultiplier * BurstMultiplier;
            }

            return baseMultiplier;
        }

        private float CalculateProgressiveSpeed(float baseMultiplier)
        {
            float maxDuration = 60f;
            if (LevelManager.Instance?.CurrentLevel != null)
                maxDuration = LevelManager.Instance.CurrentLevel.maxDuration;

            float t = Mathf.Clamp01(gameTime / maxDuration);
            float progressiveMultiplier = Mathf.Lerp(0.6f, 1.4f, t);
            return baseMultiplier * progressiveMultiplier;
        }

        private float CalculateInverseSpeed(float baseMultiplier)
        {
            float maxDuration = 60f;
            if (LevelManager.Instance?.CurrentLevel != null)
                maxDuration = LevelManager.Instance.CurrentLevel.maxDuration;

            float t = Mathf.Clamp01(gameTime / maxDuration);
            float inverseMultiplier = Mathf.Lerp(1.4f, 0.6f, t);
            return baseMultiplier * inverseMultiplier;
        }

        public void ResetState()
        {
            gameTime = 0f;
            isBursting = false;
            burstTimer = 0f;
            nextBurstTime = BurstInterval;
        }
    }
}
