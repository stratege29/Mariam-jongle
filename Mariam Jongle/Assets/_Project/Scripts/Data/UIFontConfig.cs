using UnityEngine;
using TMPro;

namespace MariamJongle.Data
{
    /// <summary>
    /// Centralized typography configuration for all UI elements.
    /// Create via Assets > Create > MariamJongle > UI Font Config.
    /// Assign Inter Bold/SemiBold/Regular TMP Font Assets.
    /// </summary>
    [CreateAssetMenu(fileName = "UIFontConfig", menuName = "MariamJongle/UI Font Config")]
    public class UIFontConfig : ScriptableObject
    {
        [Header("Font Assets (TMP)")]
        [SerializeField] private TMP_FontAsset primaryFont;     // Inter Bold
        [SerializeField] private TMP_FontAsset secondaryFont;   // Inter SemiBold
        [SerializeField] private TMP_FontAsset bodyFont;        // Inter Regular

        [Header("Score Display")]
        public float scoreFontSize = 64f;
        public float scoreOutlineWidth = 0.2f;
        public Color32 scoreOutlineColor = new Color32(0, 0, 0, 128);

        [Header("Combo Display")]
        public float comboFontSize = 48f;
        public float comboOutlineWidth = 0.25f;
        public Color32 comboOutlineColor = new Color32(0, 0, 0, 180);

        [Header("Objective HUD")]
        public float objectiveFontSize = 32f;
        public float objectiveOutlineWidth = 0.15f;

        [Header("Popups / Judgment")]
        public float popupBaseFontSize = 40f;
        public float popupOutlineWidth = 0.25f;
        public Color32 popupOutlineColor = new Color32(0, 0, 0, 200);

        [Header("Labels")]
        public float labelFontSize = 24f;

        [Header("Buttons")]
        public float buttonFontSize = 28f;

        [Header("Small Text")]
        public float smallFontSize = 18f;

        [Header("Shadow / Underlay")]
        public Vector2 shadowOffset = new Vector2(1f, -1f);
        public float shadowDilate = 0.1f;
        public float shadowSoftness = 0.3f;
        public Color32 shadowColor = new Color32(0, 0, 0, 80);

        public TMP_FontAsset PrimaryFont => primaryFont;
        public TMP_FontAsset SecondaryFont => secondaryFont;
        public TMP_FontAsset BodyFont => bodyFont;

        public void ApplyScoreStyle(TMP_Text text)
        {
            if (text == null) return;
            if (primaryFont != null) text.font = primaryFont;
            text.fontSize = scoreFontSize;
            text.outlineWidth = scoreOutlineWidth;
            text.outlineColor = scoreOutlineColor;
            ApplyShadow(text);
        }

        public void ApplyComboStyle(TMP_Text text)
        {
            if (text == null) return;
            if (primaryFont != null) text.font = primaryFont;
            text.fontSize = comboFontSize;
            text.outlineWidth = comboOutlineWidth;
            text.outlineColor = comboOutlineColor;
            ApplyShadow(text);
        }

        public void ApplyPopupStyle(TMP_Text text)
        {
            if (text == null) return;
            if (primaryFont != null) text.font = primaryFont;
            text.outlineWidth = popupOutlineWidth;
            text.outlineColor = popupOutlineColor;
            ApplyShadow(text);
        }

        public void ApplyObjectiveStyle(TMP_Text text)
        {
            if (text == null) return;
            if (secondaryFont != null) text.font = secondaryFont;
            text.fontSize = objectiveFontSize;
            text.outlineWidth = objectiveOutlineWidth;
            text.outlineColor = scoreOutlineColor;
        }

        public void ApplyLabelStyle(TMP_Text text)
        {
            if (text == null) return;
            if (secondaryFont != null) text.font = secondaryFont;
            text.fontSize = labelFontSize;
        }

        public void ApplyButtonStyle(TMP_Text text)
        {
            if (text == null) return;
            if (secondaryFont != null) text.font = secondaryFont;
            text.fontSize = buttonFontSize;
        }

        private void ApplyShadow(TMP_Text text)
        {
            Material mat = text.fontMaterial;
            if (mat == null) return;
            mat.EnableKeyword("UNDERLAY_ON");
            mat.SetColor("_UnderlayColor", (Color)shadowColor);
            mat.SetFloat("_UnderlayOffsetX", shadowOffset.x);
            mat.SetFloat("_UnderlayOffsetY", shadowOffset.y);
            mat.SetFloat("_UnderlayDilate", shadowDilate);
            mat.SetFloat("_UnderlaySoftness", shadowSoftness);
        }
    }
}
