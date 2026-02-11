using UnityEngine;
using MariamJongle.Data;

namespace MariamJongle.Systems
{
    /// <summary>
    /// Creates oscillating difficulty through tide cycles.
    /// Bar speeds fluctuate with a sinusoidal wave pattern.
    /// </summary>
    public class TideSystem : MonoBehaviour
    {
        [Header("Configuration")]
        public bool isActive;
        public float cycleTime = 8f;
        [Range(0f, 0.3f)]
        public float amplitude = 0.2f;

        [Header("Runtime")]
        [SerializeField] private float cycleProgress;

        private void Update()
        {
            if (!isActive) return;

            cycleProgress += Time.deltaTime / cycleTime;
            if (cycleProgress >= 1f) cycleProgress -= 1f;
        }

        /// <summary>
        /// Returns a modifier oscillating between (1-amplitude) and (1+amplitude).
        /// </summary>
        public float GetTideModifier()
        {
            if (!isActive) return 1f;
            float wave = Mathf.Sin(cycleProgress * Mathf.PI * 2f);
            return 1f + (wave * amplitude);
        }

        public void Configure(EnvironmentData env)
        {
            if (env == null || !env.hasTide)
            {
                isActive = false;
                return;
            }

            isActive = true;
            cycleTime = env.tideCycleTime;
            amplitude = env.tideAmplitude;
            cycleProgress = 0f;
        }

        public void ResetState()
        {
            cycleProgress = 0f;
            isActive = false;
        }
    }
}
