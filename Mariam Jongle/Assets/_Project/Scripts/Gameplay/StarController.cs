using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using MariamJongle.Core;

namespace MariamJongle.Gameplay
{
    /// <summary>
    /// Spawns stars on random bars at intervals.
    /// Stars must be collected by pressing the corresponding button before they expire.
    /// Missing a star breaks the combo.
    /// </summary>
    public class StarController : Singleton<StarController>
    {
        [Header("Spawn Settings")]
        [SerializeField] private float baseSpawnInterval = 3f;
        [SerializeField] private float minSpawnInterval = 1f;
        [SerializeField] private float starDuration = 4f;
        [SerializeField] private float initialDelay = 2f;

        [Header("References")]
        [SerializeField] private BarController[] bars;

        private Coroutine spawnCoroutine;
        private List<Coroutine> removalCoroutines = new List<Coroutine>();

        public void SetSpawnInterval(float interval)
        {
            baseSpawnInterval = interval;
        }

        private void OnEnable()
        {
            GameEvents.OnGameStart += StartSpawning;
            GameEvents.OnGameOver += StopSpawning;
            GameEvents.OnGamePause += PauseSpawning;
            GameEvents.OnGameResume += ResumeSpawning;
        }

        private void OnDisable()
        {
            GameEvents.OnGameStart -= StartSpawning;
            GameEvents.OnGameOver -= StopSpawning;
            GameEvents.OnGamePause -= PauseSpawning;
            GameEvents.OnGameResume -= ResumeSpawning;
        }

        public void ResetState()
        {
            StopSpawning();

            // Remove all active stars
            if (bars != null)
            {
                foreach (var bar in bars)
                {
                    bar.RemoveStar();
                }
            }
        }

        private void StartSpawning()
        {
            StopSpawning();
            spawnCoroutine = StartCoroutine(SpawnLoop());
        }

        private void StopSpawning()
        {
            if (spawnCoroutine != null)
            {
                StopCoroutine(spawnCoroutine);
                spawnCoroutine = null;
            }

            foreach (var c in removalCoroutines)
            {
                if (c != null) StopCoroutine(c);
            }
            removalCoroutines.Clear();
        }

        private void PauseSpawning()
        {
            // Coroutines auto-pause with Time.timeScale = 0
        }

        private void ResumeSpawning()
        {
            // Coroutines auto-resume with Time.timeScale = 1
        }

        private IEnumerator SpawnLoop()
        {
            yield return new WaitForSeconds(initialDelay);

            while (true)
            {
                SpawnStar();

                // Calculate next spawn time based on difficulty
                float speedMult = GameManager.Instance != null
                    ? GameManager.Instance.CurrentSpeedMultiplier
                    : 1f;

                float interval = baseSpawnInterval / speedMult;
                interval = Mathf.Max(interval, minSpawnInterval);

                // Add randomness
                interval += Random.Range(-0.5f, 1f);
                interval = Mathf.Max(interval, 0.5f);

                yield return new WaitForSeconds(interval);
            }
        }

        private void SpawnStar()
        {
            if (bars == null || bars.Length == 0) return;

            // Find available bars (without stars)
            var availableBars = new List<BarController>();
            foreach (var bar in bars)
            {
                if (!bar.HasStar && bar.IsActive)
                {
                    availableBars.Add(bar);
                }
            }

            if (availableBars.Count == 0) return;

            // Pick random bar
            int index = Random.Range(0, availableBars.Count);
            BarController selectedBar = availableBars[index];

            // Show star
            selectedBar.ShowStar();

            // Schedule star removal if not collected
            var removalCoroutine = StartCoroutine(RemoveStarAfterDelay(selectedBar));
            removalCoroutines.Add(removalCoroutine);
        }

        private IEnumerator RemoveStarAfterDelay(BarController bar)
        {
            float speedMult = GameManager.Instance != null
                ? GameManager.Instance.CurrentSpeedMultiplier
                : 1f;

            float duration = starDuration / speedMult;
            duration = Mathf.Max(duration, 1f);

            yield return new WaitForSeconds(duration);

            if (bar.HasStar)
            {
                bar.RemoveStar();
                GameEvents.FireStarMissed(bar.MemberName);
            }
        }
    }
}
