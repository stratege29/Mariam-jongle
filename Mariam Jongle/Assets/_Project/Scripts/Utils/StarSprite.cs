using UnityEngine;

namespace MariamJongle.Utils
{
    /// <summary>
    /// Generates a 5-pointed star sprite procedurally at runtime.
    /// Cached as a static singleton so only one texture is created.
    /// </summary>
    public static class StarSprite
    {
        private static Sprite _cached;

        public static Sprite Get()
        {
            if (_cached != null) return _cached;
            _cached = CreateStarSprite(64, Color.white);
            return _cached;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            _cached = null;
        }

        private static Sprite CreateStarSprite(int size, Color color)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Bilinear;

            float cx = size * 0.5f;
            float cy = size * 0.5f;
            float outerRadius = size * 0.48f;
            float innerRadius = outerRadius * 0.38f;

            // Precompute star polygon vertices (5 outer + 5 inner = 10 points)
            int points = 5;
            var verts = new Vector2[points * 2];
            float startAngle = Mathf.PI * 0.5f; // top point

            for (int i = 0; i < points * 2; i++)
            {
                float angle = startAngle + i * Mathf.PI / points;
                float r = (i % 2 == 0) ? outerRadius : innerRadius;
                verts[i] = new Vector2(
                    cx + Mathf.Cos(angle) * r,
                    cy + Mathf.Sin(angle) * r
                );
            }

            // Fill pixels
            var pixels = new Color32[size * size];
            var transparent = new Color32(0, 0, 0, 0);
            var white = new Color32(255, 255, 255, 255);

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    bool inside = PointInStarPolygon(x + 0.5f, y + 0.5f, verts);
                    pixels[y * size + x] = inside ? white : transparent;
                }
            }

            // Soften edges with a simple 1px anti-alias pass
            var smoothed = new Color32[size * size];
            System.Array.Copy(pixels, smoothed, pixels.Length);

            for (int y = 1; y < size - 1; y++)
            {
                for (int x = 1; x < size - 1; x++)
                {
                    int idx = y * size + x;
                    if (pixels[idx].a == 0)
                    {
                        // Check if any neighbor is filled
                        bool hasFilledNeighbor =
                            pixels[idx - 1].a > 0 ||
                            pixels[idx + 1].a > 0 ||
                            pixels[idx - size].a > 0 ||
                            pixels[idx + size].a > 0;

                        if (hasFilledNeighbor)
                        {
                            smoothed[idx] = new Color32(255, 255, 255, 80);
                        }
                    }
                }
            }

            tex.SetPixels32(smoothed);
            tex.Apply(false, true);

            return Sprite.Create(
                tex,
                new Rect(0, 0, size, size),
                new Vector2(0.5f, 0.5f),
                size
            );
        }

        /// <summary>
        /// Ray-casting point-in-polygon test for the star shape.
        /// </summary>
        private static bool PointInStarPolygon(float px, float py, Vector2[] verts)
        {
            bool inside = false;
            int n = verts.Length;

            for (int i = 0, j = n - 1; i < n; j = i++)
            {
                if (((verts[i].y > py) != (verts[j].y > py)) &&
                    (px < (verts[j].x - verts[i].x) * (py - verts[i].y) / (verts[j].y - verts[i].y) + verts[i].x))
                {
                    inside = !inside;
                }
            }

            return inside;
        }
    }
}
