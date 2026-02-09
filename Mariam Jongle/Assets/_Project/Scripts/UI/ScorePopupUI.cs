using UnityEngine;
using TMPro;
using MariamJongle.Core;
using MariamJongle.Utils;

namespace MariamJongle.UI
{
    /// <summary>
    /// Spawns floating score popups (+100 CLUTCH!, +30 BON, etc.)
    /// Uses object pooling for performance.
    /// </summary>
    public class ScorePopupUI : MonoBehaviour
    {
        [Header("Popup Prefab")]
        [SerializeField] private ObjectPool popupPool;
        [SerializeField] private RectTransform spawnArea;

        [Header("Animation")]
        [SerializeField] private float floatSpeed = 80f;
        [SerializeField] private float lifetime = 1f;

        private void OnEnable()
        {
            GameEvents.OnScorePopup += HandleScorePopup;
        }

        private void OnDisable()
        {
            GameEvents.OnScorePopup -= HandleScorePopup;
        }

        private void HandleScorePopup(int points, string type)
        {
            if (popupPool == null) return;

            GameObject popup = popupPool.Get();
            if (popup == null) return;

            // Position at center of spawn area with random offset
            RectTransform rect = popup.GetComponent<RectTransform>();
            if (rect != null && spawnArea != null)
            {
                rect.SetParent(spawnArea, false);
                rect.anchoredPosition = new Vector2(
                    Random.Range(-50f, 50f),
                    Random.Range(-20f, 20f)
                );
            }

            // Set text
            TextMeshProUGUI text = popup.GetComponentInChildren<TextMeshProUGUI>();
            if (text != null)
            {
                text.text = $"+{points} {type}";
                text.color = GetPopupColor(type);
            }

            // Animate
            StartCoroutine(AnimatePopup(popup, rect, text));
        }

        private System.Collections.IEnumerator AnimatePopup(GameObject popup, RectTransform rect, TextMeshProUGUI text)
        {
            float elapsed = 0f;

            while (elapsed < lifetime)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / lifetime;

                // Float up
                if (rect != null)
                {
                    rect.anchoredPosition += Vector2.up * floatSpeed * Time.deltaTime;
                }

                // Scale: punch then shrink
                float scale = t < 0.2f
                    ? Mathf.Lerp(0f, 1.2f, t / 0.2f)
                    : Mathf.Lerp(1.2f, 0f, (t - 0.2f) / 0.8f);

                if (rect != null)
                    rect.localScale = Vector3.one * Mathf.Max(scale, 0f);

                // Fade out
                if (text != null && t > 0.5f)
                {
                    Color c = text.color;
                    c.a = 1f - ((t - 0.5f) / 0.5f);
                    text.color = c;
                }

                yield return null;
            }

            if (popupPool != null)
            {
                popupPool.Return(popup);
            }
            else
            {
                popup.SetActive(false);
            }
        }

        private Color GetPopupColor(string type)
        {
            return type switch
            {
                "CLUTCH!" => new Color(0.9f, 0.22f, 0.27f),    // Red
                "PARFAIT!" => new Color(1f, 0.84f, 0f),          // Gold
                "BON" => new Color(0.02f, 0.84f, 0.63f),         // Green
                "RYTHME!" => new Color(0f, 0.47f, 0.71f),        // Blue
                _ => Color.white
            };
        }
    }
}
