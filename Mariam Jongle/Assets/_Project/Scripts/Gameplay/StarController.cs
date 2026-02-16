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
        private bool isFlowStateActive;
        private float temporarySpawnMultiplier = 1f;
        private Coroutine spawnMultiplierCoroutine;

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
            GameEvents.OnFlowStateActivated += HandleFlowState;
            GameEvents.OnFlowStateEnded += HandleFlowStateEnd;
        }

        private void OnDisable()
        {
            GameEvents.OnGameStart -= StartSpawning;
            GameEvents.OnGameOver -= StopSpawning;
            GameEvents.OnGamePause -= PauseSpawning;
            GameEvents.OnGameResume -= ResumeSpawning;
            GameEvents.OnFlowStateActivated -= HandleFlowState;
            GameEvents.OnFlowStateEnded -= HandleFlowStateEnd;
        }

        public void SetTemporarySpawnMultiplier(float multiplier, float duration)
        {
            if (spawnMultiplierCoroutine != null)
                StopCoroutine(spawnMultiplierCoroutine);

            temporarySpawnMultiplier = multiplier;
            spawnMultiplierCoroutine = StartCoroutine(SpawnMultiplierCoroutine(duration));
        }

        private IEnumerator SpawnMultiplierCoroutine(float duration)
        {
            yield return new WaitForSeconds(duration);
            temporarySpawnMultiplier = 1f;
            spawnMultiplierCoroutine = null;
        }

        public void ResetState()
        {
            StopSpawning();
            isFlowStateActive = false;
            temporarySpawnMultiplier = 1f;
            if (spawnMultiplierCoroutine != null)
            {
                StopCoroutine(spawnMultiplierCoroutine);
                spawnMultiplierCoroutine = null;
            }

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
                // Wait for the next beat before spawning
                yield return WaitForNextBeat();

                SpawnStar();

                // Calculate next spawn time based on difficulty
                float speedMult = GameManager.Instance != null
                    ? GameManager.Instance.CurrentSpeedMultiplier
                    : 1f;

                float interval = baseSpawnInterval / speedMult;
                interval = Mathf.Max(interval, minSpawnInterval);

                // Groove accelerates star spawns
                if (GrooveSystem.Instance != null)
                {
                    float grooveMult = GrooveSystem.Instance.GetStarSpawnMultiplier();
                    interval /= grooveMult;
                }

                // Apply temporary bonus multiplier (Griot bonus)
                if (temporarySpawnMultiplier > 1f)
                    interval /= temporarySpawnMultiplier;

                // Add randomness
                interval += Random.Range(-0.5f, 1f);
                interval = Mathf.Max(interval, 0.5f);

                yield return new WaitForSeconds(interval);
            }
        }

        /// <summary>
        /// Waits for the next OnBeat event. Guarantees star spawn is aligned to the beat.
        /// </summary>
        private IEnumerator WaitForNextBeat()
        {
            bool beatReceived = false;
            void OnBeat() { beatReceived = true; }
            GameEvents.OnBeat += OnBeat;

            while (!beatReceived)
                yield return null;

            GameEvents.OnBeat -= OnBeat;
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

            if (isFlowStateActive)
            {
                // Auto-collect after a mini delay so the player sees the star
                StartCoroutine(AutoCollectAfterDelay(selectedBar, 0.3f));
            }
            else
            {
                // Schedule star removal if not collected
                var removalCoroutine = StartCoroutine(RemoveStarAfterDelay(selectedBar));
                removalCoroutines.Add(removalCoroutine);
            }
        }

        private IEnumerator RemoveStarAfterDelay(BarController bar)
        {
            float speedMult = GameManager.Instance != null
                ? GameManager.Instance.CurrentSpeedMultiplier
                : 1f;

            float durationMultiplier = 1f;
            if (LevelManager.Instance?.CurrentLevel != null)
                durationMultiplier = LevelManager.Instance.CurrentLevel.starDurationMultiplier;

            float duration = (starDuration * durationMultiplier) / speedMult;
            duration = Mathf.Max(duration, 1f);

            yield return new WaitForSeconds(duration);

            // Wait for next beat to remove (quantized disappearance)
            yield return WaitForNextBeat();

            if (bar.HasStar)
            {
                bar.RemoveStar();
                GameEvents.FireStarMissed(bar.MemberName);
            }
        }

        // --- Flow State ---

        private void HandleFlowState()
        {
            isFlowStateActive = true;
            AutoCollectAllStars();
        }

        private void HandleFlowStateEnd()
        {
            isFlowStateActive = false;
        }

        private void AutoCollectAllStars()
        {
            if (bars == null) return;
            foreach (var bar in bars)
            {
                if (bar.HasStar)
                {
                    bar.RemoveStar();
                    GameEvents.FireStarCollected(bar.MemberName);
                }
            }
        }

        private IEnumerator AutoCollectAfterDelay(BarController bar, float delay)
        {
            yield return new WaitForSeconds(delay);
            if (bar.HasStar)
            {
                bar.RemoveStar();
                GameEvents.FireStarCollected(bar.MemberName);
            }
        }
    }
}
