using UnityEngine;
using MariamJongle.Core;

namespace MariamJongle.Utils
{
    /// <summary>
    /// Adds screen shake to the camera on successful ball bounces.
    /// Intensity varies by body part: foot = strongest, head = lightest.
    /// Attach to the Main Camera.
    /// </summary>
    public class CameraShake : MonoBehaviour
    {
        [SerializeField] private float baseIntensity = 0.04f;
        [SerializeField] private float baseDuration = 0.08f;

        private Vector3 originalLocalPos;
        private float shakeTimer;
        private float currentDuration;
        private float currentIntensity;

        private void Start()
        {
            originalLocalPos = transform.localPosition;
        }

        private void OnEnable()
        {
            GameEvents.OnMemberHit += HandleMemberHit;
        }

        private void OnDisable()
        {
            GameEvents.OnMemberHit -= HandleMemberHit;
        }

        private void LateUpdate()
        {
            if (shakeTimer <= 0f) return;

            shakeTimer -= Time.deltaTime;
            float progress = Mathf.Clamp01(shakeTimer / currentDuration);
            float damped = currentIntensity * progress;

            Vector3 offset = new Vector3(
                Random.Range(-damped, damped),
                Random.Range(-damped, damped),
                0f
            );

            transform.localPosition = originalLocalPos + offset;

            if (shakeTimer <= 0f)
            {
                transform.localPosition = originalLocalPos;
            }
        }

        private void HandleMemberHit(string member, Transform hitPoint)
        {
            float mult = member switch
            {
                "pied" => 1.0f,
                "epaule" => 0.7f,
                "tete" => 0.4f,
                _ => 0.5f
            };

            Shake(baseIntensity * mult, baseDuration);
        }

        public void Shake(float intensity, float duration)
        {
            if (shakeTimer <= 0f)
                originalLocalPos = transform.localPosition;

            currentIntensity = Mathf.Max(currentIntensity, intensity);
            currentDuration = duration;
            shakeTimer = duration;
        }
    }
}
