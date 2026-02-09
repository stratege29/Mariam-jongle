using UnityEngine;
using UnityEngine.UI;
using MariamJongle.Core;

namespace MariamJongle.UI
{
    /// <summary>
    /// Visual representation of a member bar.
    /// Updates equalizer segments and star indicator based on BarController events.
    /// </summary>
    public class BarUI : MonoBehaviour
    {
        [Header("Configuration")]
        [SerializeField] private string memberName;

        [Header("UI References")]
        [SerializeField] private Image[] segments; // 10 equalizer bars (index 0 = bottom)
        [SerializeField] private Image frameImage;
        [SerializeField] private Image starIcon;
        [SerializeField] private RectTransform starPulseRect;

        [Header("Star Pulse")]
        [SerializeField] private float pulseSpeed = 3f;
        [SerializeField] private float pulseMinScale = 0.8f;
        [SerializeField] private float pulseMaxScale = 1.2f;

        private bool starVisible;

        private void OnEnable()
        {
            GameEvents.OnBarValueChanged += HandleBarValueChanged;
            GameEvents.OnStarSpawned += HandleStarSpawned;
            GameEvents.OnStarCollected += HandleStarRemoved;
            GameEvents.OnStarMissed += HandleStarRemoved;
        }

        private void OnDisable()
        {
            GameEvents.OnBarValueChanged -= HandleBarValueChanged;
            GameEvents.OnStarSpawned -= HandleStarSpawned;
            GameEvents.OnStarCollected -= HandleStarRemoved;
            GameEvents.OnStarMissed -= HandleStarRemoved;
        }

        private void Update()
        {
            if (starVisible && starPulseRect != null)
            {
                float scale = Mathf.Lerp(pulseMinScale, pulseMaxScale,
                    (Mathf.Sin(Time.time * pulseSpeed) + 1f) * 0.5f);
                starPulseRect.localScale = Vector3.one * scale;
            }
        }

        private void HandleBarValueChanged(string member, float value)
        {
            if (member != memberName) return;

            // Show/hide segments: each segment = 10%
            if (segments != null)
            {
                int visibleCount = Mathf.CeilToInt(value / 10f);
                for (int i = 0; i < segments.Length; i++)
                {
                    if (segments[i] != null)
                        segments[i].gameObject.SetActive(i < visibleCount);
                }
            }
        }

        private void HandleStarSpawned(string member)
        {
            if (member != memberName) return;
            starVisible = true;
            if (starIcon != null) starIcon.gameObject.SetActive(true);
        }

        private void HandleStarRemoved(string member)
        {
            if (member != memberName) return;
            starVisible = false;
            if (starIcon != null) starIcon.gameObject.SetActive(false);
            if (starPulseRect != null) starPulseRect.localScale = Vector3.one;
        }
    }
}
