using UnityEngine;
using MariamJongle.Data;

namespace MariamJongle.Systems
{
    /// <summary>
    /// Applies wind force to the ball based on environment settings.
    /// </summary>
    public class WindSystem : MonoBehaviour
    {
        [Header("Configuration")]
        public bool isActive;
        public float minStrength = -0.3f;
        public float maxStrength = 0.3f;
        public float changeInterval = 5f;

        [Header("Runtime")]
        [SerializeField] private float currentStrength;
        private float targetStrength;
        private float changeTimer;

        private void Update()
        {
            if (!isActive) return;

            changeTimer -= Time.deltaTime;
            if (changeTimer <= 0f)
            {
                targetStrength = Random.Range(minStrength, maxStrength);
                changeTimer = changeInterval;
            }

            currentStrength = Mathf.Lerp(currentStrength, targetStrength, Time.deltaTime * 2f);
        }

        public Vector3 GetWindForce()
        {
            return new Vector3(currentStrength, 0, 0);
        }

        public void ApplyWindToBall(Rigidbody ballRb)
        {
            if (!isActive || ballRb == null) return;
            ballRb.AddForce(GetWindForce(), ForceMode.Impulse);
        }

        public void Configure(EnvironmentData env)
        {
            if (env == null || !env.hasWind)
            {
                isActive = false;
                return;
            }

            isActive = true;
            minStrength = env.windStrengthMin;
            maxStrength = env.windStrengthMax;
            changeInterval = env.windChangeInterval;
            changeTimer = 0f;
        }

        public void ResetState()
        {
            currentStrength = 0f;
            targetStrength = 0f;
            changeTimer = 0f;
        }
    }
}
