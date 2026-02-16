using UnityEngine;
using MariamJongle.Core;
using MariamJongle.Data;

namespace MariamJongle.UI
{
    /// <summary>
    /// Manages background ambient particles that intensify with level difficulty.
    /// </summary>
    public class BackgroundParticleController : MonoBehaviour
    {
        [Header("Particle Systems")]
        [SerializeField] private ParticleSystem dustParticles;
        [SerializeField] private ParticleSystem emberParticles;
        [SerializeField] private ParticleSystem sparkParticles;
        [SerializeField] private ParticleSystem fireParticles;
        [SerializeField] private ParticleSystem rainParticles;

        [Header("Intensity Scaling")]
        [SerializeField] private float baseEmissionRate = 5f;
        [SerializeField] private float maxEmissionRate = 50f;

        private float[] baseRates;

        private void OnEnable()
        {
            GameEvents.OnLevelLoaded += HandleLevelLoaded;
            GameEvents.OnSpeedMultiplierChanged += HandleSpeedChanged;
            GameEvents.OnGrooveTierChanged += HandleGrooveTierChanged;
        }

        private void OnDisable()
        {
            GameEvents.OnLevelLoaded -= HandleLevelLoaded;
            GameEvents.OnSpeedMultiplierChanged -= HandleSpeedChanged;
            GameEvents.OnGrooveTierChanged -= HandleGrooveTierChanged;
        }

        private void HandleLevelLoaded(LevelData level)
        {
            StopAll();

            int idx = level.levelIndex;

            if (idx <= 4)
            {
                EnableParticle(dustParticles, baseEmissionRate);
            }
            else if (idx <= 8)
            {
                EnableParticle(dustParticles, baseEmissionRate * 0.5f);
                EnableParticle(emberParticles, baseEmissionRate);
            }
            else if (idx <= 12)
            {
                EnableParticle(emberParticles, baseEmissionRate * 0.5f);
                EnableParticle(sparkParticles, baseEmissionRate * 1.5f);
            }
            else if (idx <= 15)
            {
                EnableParticle(sparkParticles, baseEmissionRate);
                EnableParticle(fireParticles, baseEmissionRate * 2f);
            }
            else
            {
                EnableParticle(rainParticles, maxEmissionRate);
                EnableParticle(sparkParticles, baseEmissionRate);
            }

            TintParticles(level.accentColor);
        }

        private void HandleSpeedChanged(float speedMultiplier)
        {
            float scale = Mathf.Lerp(1f, 2f, (speedMultiplier - 1f) / 1.5f);
            ScaleActiveEmissions(scale);
        }

        private void HandleGrooveTierChanged(int tier)
        {
            if (tier == 4)
            {
                BurstAllActive(30);
            }
        }

        private void EnableParticle(ParticleSystem ps, float rate)
        {
            if (ps == null) return;
            ps.gameObject.SetActive(true);
            var emission = ps.emission;
            emission.rateOverTime = rate;
            ps.Play();
        }

        private void StopAll()
        {
            StopParticle(dustParticles);
            StopParticle(emberParticles);
            StopParticle(sparkParticles);
            StopParticle(fireParticles);
            StopParticle(rainParticles);
        }

        private void StopParticle(ParticleSystem ps)
        {
            if (ps == null) return;
            ps.Stop();
            ps.gameObject.SetActive(false);
        }

        private void TintParticles(Color color)
        {
            TintParticle(dustParticles, color);
            TintParticle(emberParticles, color);
            TintParticle(sparkParticles, color);
            TintParticle(fireParticles, color);
        }

        private void TintParticle(ParticleSystem ps, Color color)
        {
            if (ps == null || !ps.gameObject.activeSelf) return;
            var main = ps.main;
            main.startColor = new Color(color.r, color.g, color.b, 0.4f);
        }

        private void ScaleActiveEmissions(float scale)
        {
            ScaleEmission(dustParticles, scale);
            ScaleEmission(emberParticles, scale);
            ScaleEmission(sparkParticles, scale);
            ScaleEmission(fireParticles, scale);
            ScaleEmission(rainParticles, scale);
        }

        private void ScaleEmission(ParticleSystem ps, float scale)
        {
            if (ps == null || !ps.gameObject.activeSelf) return;
            var emission = ps.emission;
            var rate = emission.rateOverTime;
            emission.rateOverTime = Mathf.Min(rate.constant * scale, maxEmissionRate);
        }

        private void BurstAllActive(int count)
        {
            BurstParticle(dustParticles, count);
            BurstParticle(emberParticles, count);
            BurstParticle(sparkParticles, count);
            BurstParticle(fireParticles, count);
        }

        private void BurstParticle(ParticleSystem ps, int count)
        {
            if (ps == null || !ps.gameObject.activeSelf) return;
            ps.Emit(count);
        }
    }
}
