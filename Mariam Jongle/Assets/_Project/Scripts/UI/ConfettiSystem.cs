using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

namespace MariamJongle.UI
{
    /// <summary>
    /// Lightweight confetti celebration system using pooled UI Images + DOTween.
    /// No ParticleSystem, no GC allocations at runtime.
    /// </summary>
    public class ConfettiSystem : MonoBehaviour
    {
        [Header("Pool")]
        [SerializeField] private RectTransform container;
        [SerializeField] private int poolSize = 60;
        [SerializeField] private Sprite confettiSprite;

        [Header("Colors")]
        [SerializeField] private Color[] palette = new Color[]
        {
            new Color(1f, 0.84f, 0f),        // gold
            new Color(0.48f, 0.17f, 0.78f),   // violet
            new Color(0f, 0.84f, 0.63f),      // cyan
            new Color(1f, 0.55f, 0f),          // orange
            Color.white
        };

        [Header("Big Burst (3 stars)")]
        [SerializeField] private int bigBurstCount = 40;
        [SerializeField] private float bigBurstDuration = 3f;

        [Header("Small Burst (objective complete)")]
        [SerializeField] private int smallBurstCount = 18;
        [SerializeField] private float smallBurstDuration = 2f;

        [Header("Physics")]
        [SerializeField] private float gravityMin = 200f;
        [SerializeField] private float gravityMax = 400f;
        [SerializeField] private float wobbleAmplitude = 40f;
        [SerializeField] private float spinSpeedMin = 180f;
        [SerializeField] private float spinSpeedMax = 540f;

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
                GameObject go = new GameObject($"Confetti_{i}");
                go.transform.SetParent(container, false);

                Image img = go.AddComponent<Image>();
                img.sprite = confettiSprite;
                img.raycastTarget = false;

                RectTransform rt = go.GetComponent<RectTransform>();
                float w = Random.Range(6f, 12f);
                float h = Random.Range(12f, 22f);
                rt.sizeDelta = new Vector2(w, h);

                go.SetActive(false);
                pool[i] = img;
                poolTransforms[i] = rt;
            }
        }

        /// <summary>
        /// Big celebration: 3 stars, end of world, etc.
        /// </summary>
        public void BigBurst()
        {
            SpawnBurst(bigBurstCount, bigBurstDuration);
        }

        /// <summary>
        /// Small celebration: objective complete, star unlock, etc.
        /// </summary>
        public void SmallBurst()
        {
            SpawnBurst(smallBurstCount, smallBurstDuration);
        }

        private void SpawnBurst(int count, float duration)
        {
            for (int i = 0; i < count; i++)
            {
                SpawnConfetti(duration, i * 0.02f);
            }
        }

        private void SpawnConfetti(float duration, float delay)
        {
            Image img = pool[poolIndex];
            RectTransform rt = poolTransforms[poolIndex];
            poolIndex = (poolIndex + 1) % poolSize;

            img.DOKill();
            rt.DOKill();
            img.gameObject.SetActive(true);

            // Random color from palette
            img.color = palette[Random.Range(0, palette.Length)];

            // Start position: top of screen, horizontal spread
            float screenWidth = container.rect.width;
            float startX = Random.Range(-screenWidth * 0.4f, screenWidth * 0.4f);
            float startY = container.rect.height * 0.5f + 50f;
            rt.anchoredPosition = new Vector2(startX, startY);
            rt.localScale = Vector3.one;
            rt.localRotation = Quaternion.Euler(0, 0, Random.Range(0f, 360f));

            // Destination: falls down with gravity
            float targetY = -container.rect.height * 0.5f - 100f;

            // Horizontal wobble (sine wave)
            float wobbleDir = Random.value > 0.5f ? 1f : -1f;
            float targetX = startX + wobbleDir * Random.Range(wobbleAmplitude * 0.5f, wobbleAmplitude);

            // Spin
            float spin = Random.Range(spinSpeedMin, spinSpeedMax) * (Random.value > 0.5f ? 1f : -1f);

            Sequence seq = DOTween.Sequence();
            seq.SetDelay(delay);
            seq.SetUpdate(true);

            // Vertical fall (ease in = gravity acceleration)
            seq.Append(rt.DOAnchorPosY(targetY, duration).SetEase(Ease.InQuad));

            // Horizontal wobble
            seq.Join(rt.DOAnchorPosX(targetX, duration).SetEase(Ease.InOutSine));

            // Continuous rotation
            seq.Join(rt.DORotate(
                new Vector3(0, 0, spin * duration),
                duration, RotateMode.FastBeyond360
            ).SetEase(Ease.Linear));

            // Fade in last 30%
            seq.Insert(duration * 0.7f, img.DOFade(0f, duration * 0.3f));

            // Scale down at end
            seq.Insert(duration * 0.8f, rt.DOScale(0.3f, duration * 0.2f));

            seq.OnComplete(() => img.gameObject.SetActive(false));
        }

        /// <summary>
        /// Stop all active confetti immediately.
        /// </summary>
        public void StopAll()
        {
            for (int i = 0; i < poolSize; i++)
            {
                pool[i].DOKill();
                poolTransforms[i].DOKill();
                pool[i].gameObject.SetActive(false);
            }
        }
    }
}
