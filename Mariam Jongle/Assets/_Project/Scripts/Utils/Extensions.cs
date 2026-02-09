using UnityEngine;
using UnityEngine.UI;

namespace MariamJongle.Utils
{
    /// <summary>
    /// Extension methods for common Unity operations.
    /// </summary>
    public static class Extensions
    {
        // --- Transform ---

        /// <summary>
        /// Reset local position, rotation, and scale.
        /// </summary>
        public static void ResetLocal(this Transform t)
        {
            t.localPosition = Vector3.zero;
            t.localRotation = Quaternion.identity;
            t.localScale = Vector3.one;
        }

        /// <summary>
        /// Set only the X position.
        /// </summary>
        public static void SetPositionX(this Transform t, float x)
        {
            Vector3 pos = t.position;
            pos.x = x;
            t.position = pos;
        }

        /// <summary>
        /// Set only the Y position.
        /// </summary>
        public static void SetPositionY(this Transform t, float y)
        {
            Vector3 pos = t.position;
            pos.y = y;
            t.position = pos;
        }

        // --- RectTransform ---

        /// <summary>
        /// Set anchored position X only.
        /// </summary>
        public static void SetAnchoredX(this RectTransform rect, float x)
        {
            Vector2 pos = rect.anchoredPosition;
            pos.x = x;
            rect.anchoredPosition = pos;
        }

        /// <summary>
        /// Set anchored position Y only.
        /// </summary>
        public static void SetAnchoredY(this RectTransform rect, float y)
        {
            Vector2 pos = rect.anchoredPosition;
            pos.y = y;
            rect.anchoredPosition = pos;
        }

        // --- Image ---

        /// <summary>
        /// Set alpha without changing RGB.
        /// </summary>
        public static void SetAlpha(this Image image, float alpha)
        {
            Color c = image.color;
            c.a = alpha;
            image.color = c;
        }

        // --- Color ---

        /// <summary>
        /// Return the color with a different alpha.
        /// </summary>
        public static Color WithAlpha(this Color color, float alpha)
        {
            return new Color(color.r, color.g, color.b, alpha);
        }

        // --- Float ---

        /// <summary>
        /// Remap a value from one range to another.
        /// </summary>
        public static float Remap(this float value, float fromMin, float fromMax, float toMin, float toMax)
        {
            float t = Mathf.InverseLerp(fromMin, fromMax, value);
            return Mathf.Lerp(toMin, toMax, t);
        }

        // --- String ---

        /// <summary>
        /// Format number with thousand separators (e.g., 12450 -> "12,450").
        /// </summary>
        public static string FormatScore(this int score)
        {
            return score.ToString("N0");
        }

        /// <summary>
        /// Format seconds to MM:SS.
        /// </summary>
        public static string FormatTime(this float seconds)
        {
            int minutes = Mathf.FloorToInt(seconds / 60f);
            int secs = Mathf.FloorToInt(seconds % 60f);
            return $"{minutes:00}:{secs:00}";
        }
    }
}
