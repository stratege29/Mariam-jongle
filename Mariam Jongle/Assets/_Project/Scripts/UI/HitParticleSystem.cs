using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using MariamJongle.Core;

namespace MariamJongle.UI
{
    /// <summary>
    /// Lightweight UI particle system using pooled Image + DOTween.
    /// No Unity ParticleSystem — keeps mobile perf clean.
    /// Call Burst() from GameButtonUI on each hit.
    /// </summary>
    public class HitParticleSystem : MonoBehaviour
    {
        [Header("Pool")]
        [SerializeField] private RectTransform particleContainer;
        [SerializeField] private int poolSize = 40;

        [Header("Particle Sprites")]
        [SerializeField] private Sprite circleSprite;   // 8x8 white circle
        [SerializeField] private Sprite starSprite;     // 16x16 star

        [Header("Perfect Hit")]
        [SerializeField] private int perfectCount = 12;
        [SerializeField] private float perfectSpeed = 350f;
        [SerializeField] private float perfectSize = 14f;
        [SerializeField] private float perfectLifetime = 0.6f;
        [SerializeField] private Color perfectColor = new Color(1f, 0.84f, 0f); // gold

        [Header("Good Hit")]
        [SerializeField] private int goodCount = 7;
        [SerializeField] private float goodSpeed = 250f;
        [SerializeField] private float goodSize = 10f;
        [SerializeField] private float goodLifetime = 0.5f;
        [SerializeField] private Color goodColor = new Color(0f, 0.84f, 0.63f); // cyan-green

        [Header("Miss / Block")]
        [SerializeField] private int missCount = 5;
        [SerializeField] private float missSpeed = 200f;
        [SerializeField] private float missSize = 8f;
        [SerializeField] private float missLifetime = 0.3f;
        [SerializeField] private Color missColor = new Color(0.9f, 0.22f, 0.27f); // red

        [Header("Physics")]
        [SerializeField] private float gravity = -0.3f;
        [SerializeField] private float spreadAngle = 360f;

        private Image[] pool;
        private RectTransform[] poolTransforms;
        private int poolIndex;

        private void Awake()
        {
            CreatePool();
        }

        private void CreatePool()
        {
            pool = new Image[poolSize];
            poolTransforms = new RectTransform[poolSize];

            for (int i = 0; i < poolSize; i++)
            {
                var go = new GameObject($"Particle_{i}");
                go.transform.SetParent(particleContainer, false);

                var img = go.AddComponent<Image>();
                img.sprite = circleSprite;
                img.raycastTarget = false;

                var rt = go.GetComponent<RectTransform>();
                rt.sizeDelta = new Vector2(10, 10);
                go.SetActive(false);

                pool[i] = img;
                poolTransforms[i] = rt;
            }
        }

        /// <summary>
        /// Burst particles from an anchored position.
        /// </summary>
        /// <param name="anchoredPos">Position in the particleContainer's anchored space</param>
        /// <param name="quality">"perfect", "good", or "miss"</param>
        public void Burst(Vector2 anchoredPos, string quality)
        {
            int count;
            float speed, size, lifetime;
            Color color;
            Sprite sprite;

            switch (quality)
            {
                case "perfect":
                    count = perfectCount;
                    speed = perfectSpeed;
                    size = perfectSize;
                    lifetime = perfectLifetime;
                    color = perfectColor;
                    sprite = starSprite != null ? starSprite : circleSprite;
                    break;
                case "good":
                    count = goodCount;
                    speed = goodSpeed;
                    size = goodSize;
                    lifetime = goodLifetime;
                    color = goodColor;
                    sprite = circleSprite;
                    break;
                default: // miss, block
                    count = missCount;
                    speed = missSpeed;
                    size = missSize;
                    lifetime = missLifetime;
                    color = missColor;
                    sprite = circleSprite;
                    break;
            }

            for (int i = 0; i < count; i++)
            {
                SpawnParticle(anchoredPos, speed, size, lifetime, color, sprite);
            }
        }

        private void SpawnParticle(Vector2 origin, float speed, float size,
            float lifetime, Color color, Sprite sprite)
        {
            Image img = pool[poolIndex];
            RectTransform rt = poolTransforms[poolIndex];
            poolIndex = (poolIndex + 1) % poolSize;

            // Kill any running tweens on this recycled particle
            img.DOKill();
            rt.DOKill();

            img.gameObject.SetActive(true);
            img.sprite = sprite;
            img.color = color;
            rt.anchoredPosition = origin;
            rt.localScale = Vector3.one;
            rt.sizeDelta = new Vector2(size, size);
            rt.localRotation = Quaternion.Euler(0, 0, Random.Range(0f, 360f));

            // Random radial direction
            float angle = Random.Range(0f, spreadAngle) * Mathf.Deg2Rad;
            float speedVar = speed * Random.Range(0.6f, 1.2f);
            Vector2 dir = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
            Vector2 targetPos = origin + dir * speedVar * lifetime;

            // Apply gravity arc
            targetPos.y += gravity * speedVar * lifetime * lifetime;

            // Animate
            Sequence seq = DOTween.Sequence();
            seq.Append(rt.DOAnchorPos(targetPos, lifetime).SetEase(Ease.OutQuad));
            seq.Join(rt.DOScale(0.2f, lifetime).SetEase(Ease.InQuad));
            seq.Join(img.DOFade(0f, lifetime * 0.7f).SetDelay(lifetime * 0.3f));
            seq.Join(rt.DORotate(
                new Vector3(0, 0, Random.Range(-360f, 360f)),
                lifetime,
                RotateMode.FastBeyond360));
            seq.OnComplete(() => img.gameObject.SetActive(false));
        }

        private void OnDestroy()
        {
            // Kill all pool tweens on teardown
            if (pool == null) return;
            for (int i = 0; i < poolSize; i++)
            {
                if (pool[i] != null) pool[i].DOKill();
                if (poolTransforms[i] != null) poolTransforms[i].DOKill();
            }
        }
    }
}
