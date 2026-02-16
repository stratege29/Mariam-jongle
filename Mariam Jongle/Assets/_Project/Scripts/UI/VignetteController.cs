using UnityEngine;
using UnityEngine.UI;
using MariamJongle.Core;
using MariamJongle.Data;

namespace MariamJongle.UI
{
    /// <summary>
    /// Controls a UI vignette overlay that intensifies with game speed and danger.
    /// Uses a full-screen Image with a radial gradient sprite.
    /// </summary>
    public class VignetteController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Image vignetteImage;

        [Header("Intensity")]
        [SerializeField] private float baseIntensity = 0f;
        [SerializeField] private float maxIntensity = 0.5f;
        [SerializeField] private float dangerIntensity = 0.7f;
        [SerializeField] private float smoothSpeed = 3f;

        [Header("Color")]
        [SerializeField] private Color normalVignetteColor = Color.black;
        [SerializeField] private Color dangerVignetteColor = new Color(0.5f, 0f, 0f);
        [SerializeField] private Color burstVignetteColor = new Color(0.8f, 0.2f, 0f);

        private float targetIntensity;
        private Color targetColor;
        private bool isDanger;
        private bool isBurst;

        private void OnEnable()
        {
            GameEvents.OnSpeedMultiplierChanged += HandleSpeedChanged;
            GameEvents.OnBarValueChanged += HandleBarValueChanged;
            GameEvents.OnSpeedBurstStarted += HandleBurstStarted;
            GameEvents.OnSpeedBurstEnded += HandleBurstEnded;
            GameEvents.OnLevelLoaded += HandleLevelLoaded;
        }

        private void OnDisable()
        {
            GameEvents.OnSpeedMultiplierChanged -= HandleSpeedChanged;
            GameEvents.OnBarValueChanged -= HandleBarValueChanged;
            GameEvents.OnSpeedBurstStarted -= HandleBurstStarted;
            GameEvents.OnSpeedBurstEnded -= HandleBurstEnded;
            GameEvents.OnLevelLoaded -= HandleLevelLoaded;
        }

        private void Update()
        {
            if (vignetteImage == null) return;

            Color current = vignetteImage.color;
            Color target = targetColor;
            target.a = targetIntensity;

            vignetteImage.color = Color.Lerp(current, target, Time.deltaTime * smoothSpeed);
        }

        private void HandleLevelLoaded(LevelData level)
        {
            baseIntensity = level.calculatedDifficulty * 0.15f;
            targetIntensity = baseIntensity;
            targetColor = normalVignetteColor;
        }

        private void HandleSpeedChanged(float speed)
        {
            if (!isDanger && !isBurst)
            {
                float t = Mathf.InverseLerp(1f, 2f, speed);
                targetIntensity = Mathf.Lerp(baseIntensity, maxIntensity, t);
                targetColor = normalVignetteColor;
            }
        }

        private void HandleBarValueChanged(string member, float value)
        {
            if (member == "bonus") return;

            if (value <= 20f && value > 0f)
            {
                isDanger = true;
                float dangerT = 1f - (value / 20f);
                targetIntensity = Mathf.Lerp(maxIntensity, dangerIntensity, dangerT);
                targetColor = Color.Lerp(normalVignetteColor, dangerVignetteColor, dangerT);
            }
            else if (isDanger && value > 20f)
            {
                isDanger = false;
            }
        }

        private void HandleBurstStarted()
        {
            isBurst = true;
            targetIntensity = maxIntensity + 0.1f;
            targetColor = burstVignetteColor;
        }

        private void HandleBurstEnded()
        {
            isBurst = false;
        }
    }
}
