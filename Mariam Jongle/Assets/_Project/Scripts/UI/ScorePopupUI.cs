using UnityEngine;
using TMPro;
using DG.Tweening;
using MariamJongle.Core;
using MariamJongle.Data;
using MariamJongle.Utils;

namespace MariamJongle.UI
{
    /// <summary>
    /// Spawns floating score popups (+100 CLUTCH!, +30 BON, etc.)
    /// Uses object pooling + DOTween sequences for juice.
    /// Variable font size, TMP outline, sine drift X, CLUTCH shake.
    /// </summary>
    public class ScorePopupUI : MonoBehaviour
    {
        [Header("Popup Pool")]
        [SerializeField] private ObjectPool popupPool;
        [SerializeField] private RectTransform spawnArea;

        [Header("Font Sizes")]
        [SerializeField] private float sizeDefault = 32f;
        [SerializeField] private float sizeRhythm = 40f;
        [SerializeField] private float sizePerfect = 48f;
        [SerializeField] private float sizeClutch = 56f;

        [Header("Animation")]
        [SerializeField] private float floatSpeed = 100f;
        [SerializeField] private float lifetime = 0.85f;
        [SerializeField] private float punchDuration = 0.15f;
        [SerializeField] private float punchScale = 1.2f;
        [SerializeField] private float driftAmplitude = 30f;

        [Header("Outline")]
        [SerializeField] private float outlineWidthNormal = 0.2f;
        [SerializeField] private float outlineWidthStrong = 0.3f;

        [Header("Font Config")]
        [SerializeField] private UIFontConfig fontConfig;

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

            RectTransform rt = popup.GetComponent<RectTransform>();
            if (rt == null) return;

            if (spawnArea != null)
                rt.SetParent(spawnArea, false);

            // Spawn position with random offset
            Vector2 startPos = new Vector2(
                Random.Range(-50f, 50f),
                Random.Range(-20f, 20f)
            );
            rt.anchoredPosition = startPos;
            rt.localScale = Vector3.zero;

            // Configure text
            TextMeshProUGUI text = popup.GetComponentInChildren<TextMeshProUGUI>();
            if (text != null)
            {
                if (fontConfig != null)
                    fontConfig.ApplyPopupStyle(text);

                text.text = $"+{points}";
                text.fontSize = GetFontSize(type);
                text.color = GetPopupColor(type);
                text.alpha = 1f;

                // TMP outline
                bool isStrong = type == "PARFAIT!" || type == "CLUTCH!";
                text.outlineWidth = isStrong ? outlineWidthStrong : outlineWidthNormal;
                text.outlineColor = new Color32(0, 0, 0, 180);
            }

            // Build DOTween sequence
            Sequence seq = DOTween.Sequence();

            // 1. Scale in with punch
            seq.Append(rt.DOScale(punchScale, punchDuration).SetEase(Ease.OutBack));
            seq.Append(rt.DOScale(1f, 0.08f));

            // 2. Float up
            float targetY = startPos.y + floatSpeed * lifetime;
            seq.Join(rt.DOAnchorPosY(targetY, lifetime).SetEase(Ease.OutQuad));

            // 3. Drift X sinusoidal
            float driftDir = Random.value > 0.5f ? 1f : -1f;
            seq.Join(rt.DOAnchorPosX(
                startPos.x + driftAmplitude * driftDir,
                lifetime
            ).SetEase(Ease.InOutSine));

            // 4. Fade out in last 40%
            if (text != null)
            {
                seq.Insert(lifetime * 0.6f, text.DOFade(0f, lifetime * 0.4f));
            }

            // 5. Scale down at end
            seq.Insert(lifetime * 0.7f, rt.DOScale(0.5f, lifetime * 0.3f).SetEase(Ease.InQuad));

            // Cleanup
            seq.OnComplete(() => ReturnToPool(popup));
            seq.SetUpdate(true);

            // CLUTCH shake at spawn
            if (type == "CLUTCH!")
            {
                rt.DOShakeAnchorPos(0.1f, 5f, 15, 90f, false, true).SetUpdate(true);
            }
        }

        private void ReturnToPool(GameObject popup)
        {
            if (popupPool != null)
                popupPool.Return(popup);
            else
                popup.SetActive(false);
        }

        private float GetFontSize(string type)
        {
            return type switch
            {
                "CLUTCH!" => sizeClutch,
                "PARFAIT!" => sizePerfect,
                "RYTHME!" => sizeRhythm,
                _ => sizeDefault
            };
        }

        private Color GetPopupColor(string type)
        {
            return type switch
            {
                "CLUTCH!" => new Color(0.9f, 0.22f, 0.27f),
                "PARFAIT!" => new Color(1f, 0.84f, 0f),
                "BON" => new Color(0.02f, 0.84f, 0.63f),
                "RYTHME!" => new Color(0f, 0.47f, 0.71f),
                _ => Color.white
            };
        }
    }
}
