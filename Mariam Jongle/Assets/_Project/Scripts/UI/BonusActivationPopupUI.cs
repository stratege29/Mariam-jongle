using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using TMPro;
using MariamJongle.Core;

namespace MariamJongle.UI
{
    /// <summary>
    /// Center-screen popup displayed on successful bonus activation.
    /// Shows bonus name, quality rating, and a scale-up + fade-out animation.
    /// </summary>
    public class BonusActivationPopupUI : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private TextMeshProUGUI bonusNameLabel;
        [SerializeField] private TextMeshProUGUI qualityLabel;
        [SerializeField] private RectTransform popupRect;

        [Header("Animation")]
        [SerializeField] private float displayDuration = 0.8f;
        [SerializeField] private float fadeOutDuration = 0.3f;
        [SerializeField] private float scaleFrom = 0.5f;
        [SerializeField] private float scaleTo = 1.2f;

        private Coroutine popupCoroutine;

        private static readonly System.Collections.Generic.Dictionary<string, string> BonusDisplayNames =
            new System.Collections.Generic.Dictionary<string, string>
        {
            { "coupe", "COUPE!" },
            { "decale", "DECALE!" },
            { "atalaku", "ATALAKU!" },
            { "magie", "MAGIE!" },
            { "griot", "GRIOT!" },
            { "bouclier", "BOUCLIER!" },
        };

        private static readonly System.Collections.Generic.Dictionary<string, Color> BonusColors =
            new System.Collections.Generic.Dictionary<string, Color>
        {
            { "coupe", new Color(0.3f, 0.7f, 1f) },
            { "decale", new Color(0.6f, 0.3f, 0.9f) },
            { "atalaku", new Color(1f, 0.84f, 0f) },
            { "magie", new Color(0.2f, 1f, 0.6f) },
            { "griot", new Color(1f, 0.5f, 0.2f) },
            { "bouclier", new Color(1f, 1f, 0.4f) },
        };

        private void Awake()
        {
            if (canvasGroup != null)
                canvasGroup.alpha = 0f;
        }

        private void OnEnable()
        {
            GameEvents.OnDjembeBonusActivated += ShowPopup;
        }

        private void OnDisable()
        {
            GameEvents.OnDjembeBonusActivated -= ShowPopup;
        }

        private void ShowPopup(string bonusId, float quality)
        {
            if (!gameObject.activeInHierarchy) return;

            if (popupCoroutine != null)
                StopCoroutine(popupCoroutine);

            popupCoroutine = StartCoroutine(PopupCoroutine(bonusId, quality));
        }

        private IEnumerator PopupCoroutine(string bonusId, float quality)
        {
            // Set content
            string displayName = BonusDisplayNames.ContainsKey(bonusId) ? BonusDisplayNames[bonusId] : bonusId.ToUpper();
            Color color = BonusColors.ContainsKey(bonusId) ? BonusColors[bonusId] : Color.white;

            if (bonusNameLabel != null)
            {
                bonusNameLabel.text = displayName;
                bonusNameLabel.color = color;
            }

            if (qualityLabel != null)
            {
                if (quality >= 0.95f)
                {
                    qualityLabel.text = "PERFECT!";
                    qualityLabel.color = new Color(0.1f, 0.9f, 0.3f);
                }
                else if (quality >= 0.7f)
                {
                    qualityLabel.text = "GOOD!";
                    qualityLabel.color = new Color(1f, 0.85f, 0f);
                }
                else
                {
                    qualityLabel.text = "";
                }
            }

            // Phase 1: Scale in + fade in
            float elapsed = 0f;
            float scaleInDuration = 0.15f;

            while (elapsed < scaleInDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / scaleInDuration);
                float eased = 1f - (1f - t) * (1f - t);

                if (canvasGroup != null) canvasGroup.alpha = eased;
                if (popupRect != null) popupRect.localScale = Vector3.one * Mathf.Lerp(scaleFrom, 1f, eased);

                yield return null;
            }

            if (canvasGroup != null) canvasGroup.alpha = 1f;
            if (popupRect != null) popupRect.localScale = Vector3.one;

            // Phase 2: Hold
            yield return new WaitForSeconds(displayDuration);

            // Phase 3: Scale up + fade out
            elapsed = 0f;
            while (elapsed < fadeOutDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / fadeOutDuration);

                if (canvasGroup != null) canvasGroup.alpha = 1f - t;
                if (popupRect != null) popupRect.localScale = Vector3.one * Mathf.Lerp(1f, scaleTo, t);

                yield return null;
            }

            if (canvasGroup != null) canvasGroup.alpha = 0f;
            popupCoroutine = null;
        }
    }
}
