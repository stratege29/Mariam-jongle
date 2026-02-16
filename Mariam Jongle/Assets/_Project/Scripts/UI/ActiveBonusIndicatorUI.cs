using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using MariamJongle.Core;

namespace MariamJongle.UI
{
    /// <summary>
    /// HUD indicator showing currently active bonus effects with countdown timers.
    /// Displays in the top-right corner of the screen.
    /// </summary>
    public class ActiveBonusIndicatorUI : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private RectTransform container;
        [SerializeField] private GameObject indicatorPrefab;

        private readonly Dictionary<string, GameObject> activeIndicators = new Dictionary<string, GameObject>();
        private readonly Dictionary<string, Coroutine> timerCoroutines = new Dictionary<string, Coroutine>();

        private static readonly Dictionary<string, string> BonusDisplayNames = new Dictionary<string, string>
        {
            { "coupe", "COUPE!" },
            { "decale", "DECALE!" },
            { "atalaku", "ATALAKU!" },
            { "magie", "MAGIE!" },
            { "griot", "GRIOT!" },
            { "bouclier", "BOUCLIER" },
            { "freeze_drain", "COUPE!" },
        };

        private static readonly Dictionary<string, Color> BonusColors = new Dictionary<string, Color>
        {
            { "coupe", new Color(0.3f, 0.7f, 1f) },
            { "decale", new Color(0.6f, 0.3f, 0.9f) },
            { "atalaku", new Color(1f, 0.84f, 0f) },
            { "magie", new Color(0.2f, 1f, 0.6f) },
            { "griot", new Color(1f, 0.5f, 0.2f) },
            { "bouclier", new Color(1f, 1f, 0.4f) },
            { "freeze_drain", new Color(0.3f, 0.7f, 1f) },
        };

        private void OnEnable()
        {
            GameEvents.OnDjembeBonusEffectStarted += HandleEffectStarted;
            GameEvents.OnDjembeBonusEffectEnded += HandleEffectEnded;
        }

        private void OnDisable()
        {
            GameEvents.OnDjembeBonusEffectStarted -= HandleEffectStarted;
            GameEvents.OnDjembeBonusEffectEnded -= HandleEffectEnded;
        }

        private void HandleEffectStarted(string bonusId, float duration)
        {
            // Instant effects (duration 0) don't need an indicator
            if (duration <= 0f) return;

            ShowIndicator(bonusId, duration);
        }

        private void HandleEffectEnded(string bonusId)
        {
            HideIndicator(bonusId);
        }

        private void ShowIndicator(string bonusId, float duration)
        {
            // Remove existing if present
            HideIndicator(bonusId);

            if (container == null) return;

            // Create indicator (runtime-built if no prefab)
            GameObject indicator;
            if (indicatorPrefab != null)
            {
                indicator = Instantiate(indicatorPrefab, container);
            }
            else
            {
                indicator = CreateRuntimeIndicator(bonusId);
            }

            activeIndicators[bonusId] = indicator;

            // Set text
            string displayName = BonusDisplayNames.ContainsKey(bonusId) ? BonusDisplayNames[bonusId] : bonusId.ToUpper();
            Color color = BonusColors.ContainsKey(bonusId) ? BonusColors[bonusId] : Color.white;

            var label = indicator.GetComponentInChildren<TextMeshProUGUI>();
            if (label != null)
            {
                label.color = color;
            }

            // Start timer
            var coroutine = StartCoroutine(TimerCoroutine(bonusId, indicator, duration));
            timerCoroutines[bonusId] = coroutine;
        }

        private void HideIndicator(string bonusId)
        {
            if (timerCoroutines.TryGetValue(bonusId, out var coroutine))
            {
                if (coroutine != null) StopCoroutine(coroutine);
                timerCoroutines.Remove(bonusId);
            }

            if (activeIndicators.TryGetValue(bonusId, out var indicator))
            {
                if (indicator != null) Destroy(indicator);
                activeIndicators.Remove(bonusId);
            }
        }

        private IEnumerator TimerCoroutine(string bonusId, GameObject indicator, float duration)
        {
            var label = indicator.GetComponentInChildren<TextMeshProUGUI>();
            string displayName = BonusDisplayNames.ContainsKey(bonusId) ? BonusDisplayNames[bonusId] : bonusId.ToUpper();
            float remaining = duration;

            while (remaining > 0f)
            {
                if (label != null)
                    label.text = $"{displayName} {remaining:F1}s";

                remaining -= Time.deltaTime;
                yield return null;
            }

            // Fade out
            var cg = indicator.GetComponent<CanvasGroup>();
            if (cg == null) cg = indicator.AddComponent<CanvasGroup>();

            float elapsed = 0f;
            float fadeDuration = 0.3f;
            while (elapsed < fadeDuration)
            {
                elapsed += Time.deltaTime;
                cg.alpha = 1f - Mathf.Clamp01(elapsed / fadeDuration);
                yield return null;
            }

            HideIndicator(bonusId);
        }

        private GameObject CreateRuntimeIndicator(string bonusId)
        {
            var go = new GameObject($"BonusIndicator_{bonusId}");
            go.transform.SetParent(container, false);

            var rect = go.AddComponent<RectTransform>();
            rect.sizeDelta = new Vector2(200f, 30f);

            var text = go.AddComponent<TextMeshProUGUI>();
            text.fontSize = 16f;
            text.alignment = TextAlignmentOptions.Right;
            text.fontStyle = FontStyles.Bold;

            return go;
        }
    }
}
