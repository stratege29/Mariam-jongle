using UnityEngine;
using TMPro;
using MariamJongle.Core;

namespace MariamJongle.UI
{
    /// <summary>
    /// Displays combo counter with milestone animations and popups.
    /// </summary>
    public class ComboUI : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private TextMeshProUGUI comboText;
        [SerializeField] private RectTransform comboRect;
        [SerializeField] private GameObject comboContainer;

        [Header("Milestone Popup")]
        [SerializeField] private TextMeshProUGUI milestoneText;
        [SerializeField] private RectTransform milestoneRect;
        [SerializeField] private float milestoneDuration = 1.5f;

        [Header("Animation")]
        [SerializeField] private float punchScale = 1.5f;
        [SerializeField] private float punchDuration = 0.2f;

        [Header("Colors")]
        [SerializeField] private Color normalComboColor = Color.white;
        [SerializeField] private Color highComboColor = new Color(1f, 0.84f, 0f); // Gold
        [SerializeField] private Color maxComboColor = new Color(0.48f, 0.17f, 0.75f); // Purple
        [SerializeField] private int highComboThreshold = 10;
        [SerializeField] private int maxComboThreshold = 20;

        private float animTimer;
        private bool isAnimating;
        private float milestoneTimer;
        private Vector3 normalScale;

        private void Awake()
        {
            if (comboRect != null)
                normalScale = comboRect.localScale;
        }

        private void OnEnable()
        {
            GameEvents.OnComboChanged += HandleComboChanged;
            GameEvents.OnComboMilestone += HandleMilestone;
            GameEvents.OnComboLost += HandleComboLost;
        }

        private void OnDisable()
        {
            GameEvents.OnComboChanged -= HandleComboChanged;
            GameEvents.OnComboMilestone -= HandleMilestone;
            GameEvents.OnComboLost -= HandleComboLost;
        }

        private void Update()
        {
            // Combo punch animation
            if (isAnimating)
            {
                animTimer += Time.deltaTime;
                float t = animTimer / punchDuration;

                if (t >= 1f)
                {
                    if (comboRect != null) comboRect.localScale = normalScale;
                    isAnimating = false;
                }
                else
                {
                    float scale = Mathf.Lerp(punchScale, 1f, t);
                    if (comboRect != null)
                        comboRect.localScale = normalScale * scale;
                }
            }

            // Milestone popup fade
            if (milestoneTimer > 0f)
            {
                milestoneTimer -= Time.deltaTime;

                if (milestoneRect != null)
                {
                    // Float upward
                    milestoneRect.anchoredPosition += Vector2.up * 30f * Time.deltaTime;

                    // Fade out in last 0.5s
                    if (milestoneTimer < 0.5f && milestoneText != null)
                    {
                        Color c = milestoneText.color;
                        c.a = milestoneTimer / 0.5f;
                        milestoneText.color = c;
                    }
                }

                if (milestoneTimer <= 0f && milestoneText != null)
                {
                    milestoneText.gameObject.SetActive(false);
                }
            }
        }

        private void HandleComboChanged(int combo)
        {
            if (comboContainer != null)
                comboContainer.SetActive(combo > 0);

            if (comboText != null)
            {
                comboText.text = $"COMBO: x{combo}";
                comboText.color = GetComboColor(combo);
            }

            if (combo > 0)
            {
                animTimer = 0f;
                isAnimating = true;
            }
        }

        private void HandleMilestone(int threshold)
        {
            if (milestoneText == null) return;

            string message = threshold switch
            {
                5 => "PLUIE DE CAURIS!",
                10 => "BARRES PLEINES!",
                15 => "RALENTISSEMENT!",
                20 => "MODE FIEVRE!",
                30 => "MODE GRIOT!",
                _ => $"x{threshold}!"
            };

            milestoneText.text = message;
            milestoneText.gameObject.SetActive(true);

            Color c = milestoneText.color;
            c.a = 1f;
            milestoneText.color = c;

            if (milestoneRect != null)
                milestoneRect.anchoredPosition = Vector2.zero;

            milestoneTimer = milestoneDuration;
        }

        private void HandleComboLost()
        {
            if (comboContainer != null)
                comboContainer.SetActive(false);
        }

        private Color GetComboColor(int combo)
        {
            if (combo >= maxComboThreshold) return maxComboColor;
            if (combo >= highComboThreshold) return highComboColor;
            return normalComboColor;
        }
    }
}
