using UnityEngine;
using TMPro;
using DG.Tweening;
using MariamJongle.Core;
using MariamJongle.Data;

namespace MariamJongle.UI
{
    /// <summary>
    /// Displays judgment text ("PARFAIT!", "BON", "CLUTCH!", etc.) at center screen.
    /// Uses a pool of 3 TMP_Text instances for rapid-fire overlaps.
    /// Anti-spam cooldown prevents visual clutter.
    /// </summary>
    public class JudgmentUI : MonoBehaviour
    {
        [Header("Pool (assign 3 TMP_Text children in scene)")]
        [SerializeField] private TMP_Text[] judgmentTexts;

        [Header("Font Config")]
        [SerializeField] private UIFontConfig fontConfig;

        [Header("Sizes")]
        [SerializeField] private float sizePerfect = 56f;
        [SerializeField] private float sizeGood = 44f;
        [SerializeField] private float sizeRhythm = 44f;
        [SerializeField] private float sizeClutch = 56f;
        [SerializeField] private float sizeMiss = 36f;

        [Header("Colors")]
        [SerializeField] private Color colorPerfect = new Color(1f, 0.84f, 0f);
        [SerializeField] private Color colorGood = new Color(0f, 0.84f, 0.63f);
        [SerializeField] private Color colorRhythm = new Color(0f, 0.47f, 0.71f);
        [SerializeField] private Color colorClutch = new Color(0.9f, 0.22f, 0.27f);
        [SerializeField] private Color colorMiss = new Color(0.4f, 0.4f, 0.4f);

        [Header("Animation")]
        [SerializeField] private float scaleInDuration = 0.12f;
        [SerializeField] private float holdDuration = 0.15f;
        [SerializeField] private float fadeOutDuration = 0.25f;
        [SerializeField] private float scaleInValue = 1.1f;
        [SerializeField] private float scaleOutValue = 0.9f;
        [SerializeField] private float floatUpDistance = 20f;

        [Header("Anti-Spam")]
        [SerializeField] private float cooldown = 0.15f;

        private int poolIndex;
        private float lastShowTime = -1f;

        private void Start()
        {
            if (fontConfig != null && judgmentTexts != null)
            {
                foreach (var text in judgmentTexts)
                    fontConfig.ApplyPopupStyle(text);
            }
        }

        private void OnEnable()
        {
            GameEvents.OnScorePopup += HandleScorePopup;
            GameEvents.OnDjembeTap += HandleDjembeTap;

            // Start all instances invisible
            if (judgmentTexts != null)
            {
                foreach (var text in judgmentTexts)
                {
                    if (text == null) continue;
                    text.alpha = 0f;
                    text.gameObject.SetActive(true);
                }
            }
        }

        private void OnDisable()
        {
            GameEvents.OnScorePopup -= HandleScorePopup;
            GameEvents.OnDjembeTap -= HandleDjembeTap;

            // Kill tweens
            if (judgmentTexts != null)
            {
                foreach (var text in judgmentTexts)
                {
                    if (text == null) continue;
                    text.DOKill();
                    text.rectTransform.DOKill();
                }
            }
        }

        private void HandleScorePopup(int points, string type)
        {
            ShowJudgment(type);
        }

        private void HandleDjembeTap(string accuracy)
        {
            string display = accuracy switch
            {
                "perfect" => "PARFAIT!",
                "good" => "BON",
                _ => null
            };
            if (display != null) ShowJudgment(display);
        }

        public void ShowJudgment(string type)
        {
            if (judgmentTexts == null || judgmentTexts.Length == 0) return;

            // Anti-spam
            if (Time.time - lastShowTime < cooldown) return;
            lastShowTime = Time.time;

            // Round-robin pool
            TMP_Text text = judgmentTexts[poolIndex];
            if (text == null) return;
            poolIndex = (poolIndex + 1) % judgmentTexts.Length;

            // Kill previous tweens on this instance
            text.DOKill();
            text.rectTransform.DOKill();

            // Setup appearance
            text.text = type;
            text.fontSize = GetSize(type);
            text.color = GetColor(type);
            text.alpha = 1f;

            // Outline
            text.outlineWidth = (type == "PARFAIT!" || type == "CLUTCH!") ? 0.3f : 0.2f;
            text.outlineColor = new Color32(0, 0, 0, 200);

            // Position: center screen with slight random Y offset
            RectTransform rt = text.rectTransform;
            rt.anchoredPosition = new Vector2(0, Random.Range(50f, 80f));
            rt.localScale = Vector3.one * 0.5f;

            // Animation sequence
            Sequence seq = DOTween.Sequence();

            // 1. Scale in with overshoot
            seq.Append(rt.DOScale(scaleInValue, scaleInDuration).SetEase(Ease.OutBack));

            // 2. Hold
            seq.AppendInterval(holdDuration);

            // 3. Fade out + scale down + float up
            seq.Append(text.DOFade(0f, fadeOutDuration).SetEase(Ease.OutQuad));
            seq.Join(rt.DOScale(scaleOutValue, fadeOutDuration).SetEase(Ease.InQuad));
            seq.Join(rt.DOAnchorPosY(rt.anchoredPosition.y + floatUpDistance, fadeOutDuration));

            // CLUTCH! gets a shake on spawn
            if (type == "CLUTCH!")
            {
                rt.DOShakeAnchorPos(0.1f, 5f, 15, 90f, false, true);
            }
        }

        private float GetSize(string type) => type switch
        {
            "PARFAIT!" => sizePerfect,
            "BON" => sizeGood,
            "RYTHME!" => sizeRhythm,
            "CLUTCH!" => sizeClutch,
            "MISS" => sizeMiss,
            _ => sizeGood
        };

        private Color GetColor(string type) => type switch
        {
            "PARFAIT!" => colorPerfect,
            "BON" => colorGood,
            "RYTHME!" => colorRhythm,
            "CLUTCH!" => colorClutch,
            "MISS" => colorMiss,
            _ => colorGood
        };
    }
}
