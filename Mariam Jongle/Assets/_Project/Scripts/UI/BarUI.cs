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
        private float targetValue = 100f;
        private float displayedValue = 100f;
        private Color segmentBaseColor;
        private bool colorCached;
        private const float SmoothSpeed = 12f;
        private const float EmptySegmentAlpha = 0.08f;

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
            // Star pulse animation
            if (starVisible && starPulseRect != null)
            {
                float scale = Mathf.Lerp(pulseMinScale, pulseMaxScale,
                    (Mathf.Sin(Time.time * pulseSpeed) + 1f) * 0.5f);
                starPulseRect.localScale = Vector3.one * scale;
            }

            // Smooth bar value transition
            if (Mathf.Abs(displayedValue - targetValue) > 0.05f)
            {
                displayedValue = Mathf.Lerp(displayedValue, targetValue, Time.deltaTime * SmoothSpeed);
                UpdateSegmentVisuals();
            }
            else if (displayedValue != targetValue)
            {
                displayedValue = targetValue;
                UpdateSegmentVisuals();
            }
        }

        private void HandleBarValueChanged(string member, float value)
        {
            if (member != memberName) return;
            targetValue = value;

            if (!colorCached)
            {
                if (segments != null && segments.Length > 0 && segments[0] != null)
                {
                    segmentBaseColor = new Color(segments[0].color.r, segments[0].color.g, segments[0].color.b, 1f);
                    colorCached = true;
                }
            }
        }

        private void UpdateSegmentVisuals()
        {
            if (segments == null || segments.Length == 0) return;

            int fullSegments = Mathf.FloorToInt(displayedValue / 10f);
            float partialFill = (displayedValue % 10f) / 10f;

            for (int i = 0; i < segments.Length; i++)
            {
                if (segments[i] == null) continue;

                segments[i].gameObject.SetActive(true);

                if (i < fullSegments)
                {
                    Color c = segmentBaseColor;
                    c.a = 1f;
                    segments[i].color = c;
                }
                else if (i == fullSegments && displayedValue > 0f)
                {
                    Color c = segmentBaseColor;
                    c.a = Mathf.Lerp(EmptySegmentAlpha, 1f, partialFill);
                    segments[i].color = c;
                }
                else
                {
                    Color c = segmentBaseColor;
                    c.a = EmptySegmentAlpha;
                    segments[i].color = c;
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
