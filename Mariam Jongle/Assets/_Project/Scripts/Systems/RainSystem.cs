using UnityEngine;
using MariamJongle.Data;

namespace MariamJongle.Systems
{
    /// <summary>
    /// Manages rain visual and gameplay effects.
    /// Rain increases bar drain speed, adding difficulty.
    /// </summary>
    public class RainSystem : MonoBehaviour
    {
        [Header("Configuration")]
        public bool isActive;
        [Range(0f, 0.3f)]
        public float barsSpeedBonus = 0.15f;

        [Header("Visual")]
        public ParticleSystem rainParticles;

        [Header("Audio")]
        public AudioSource rainAudio;

        public float GetBarsSpeedModifier()
        {
            return isActive ? (1f + barsSpeedBonus) : 1f;
        }

        public void Configure(EnvironmentData env)
        {
            if (env == null || !env.hasRain)
            {
                isActive = false;
                SetRainVisuals(false);
                return;
            }

            isActive = true;
            barsSpeedBonus = env.rainBarsSpeedBonus;
            SetRainVisuals(true);
        }

        public void SetRainVisuals(bool active)
        {
            if (rainParticles != null)
            {
                if (active) rainParticles.Play();
                else rainParticles.Stop();
            }

            if (rainAudio != null)
            {
                if (active) rainAudio.Play();
                else rainAudio.Stop();
            }
        }

        public void ResetState()
        {
            isActive = false;
            SetRainVisuals(false);
        }
    }
}
