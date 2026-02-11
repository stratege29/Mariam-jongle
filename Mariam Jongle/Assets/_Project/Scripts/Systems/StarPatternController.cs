using UnityEngine;
using UnityEngine.Events;
using System.Collections;
using MariamJongle.Data;
using MariamJongle.Core;

namespace MariamJongle.Systems
{
    /// <summary>
    /// Controls star spawning based on the current StarPatternData.
    /// Supports Random and Sequence patterns for levels 1-5.
    /// </summary>
    public class StarPatternController : Singleton<StarPatternController>
    {
        [Header("Current Pattern")]
        [SerializeField] private StarPatternData currentPattern;

        [Header("Configuration")]
        [SerializeField] private float spawnInterval = 3f;
        [SerializeField] private float speedMultiplier = 1f;

        [Header("Events")]
        public UnityEvent<MemberType> OnStarSpawn;
        public UnityEvent<MemberType[]> OnMultiStarSpawn;

        private int sequenceIndex = 0;
        private bool isSpawning = false;
        private Coroutine spawnCoroutine;
        private bool inSilence = false;
        private bool inBurst = false;
        private int burstRemaining = 0;

        /// <summary>
        /// Sets the star pattern to use.
        /// </summary>
        public void SetPattern(StarPatternData pattern)
        {
            currentPattern = pattern;
            sequenceIndex = 0;
            if (pattern != null)
            {
                spawnInterval = pattern.baseInterval;
            }
        }

        /// <summary>
        /// Sets the base spawn interval.
        /// </summary>
        public void SetSpawnInterval(float interval)
        {
            spawnInterval = interval;
        }

        /// <summary>
        /// Sets the speed multiplier (higher = shorter delays between stars).
        /// </summary>
        public void SetSpeedMultiplier(float multiplier)
        {
            speedMultiplier = multiplier;
        }

        /// <summary>
        /// Starts the star spawning loop.
        /// </summary>
        public void StartSpawning()
        {
            if (isSpawning) return;
            isSpawning = true;
            spawnCoroutine = StartCoroutine(SpawnLoop());
        }

        /// <summary>
        /// Stops the star spawning loop.
        /// </summary>
        public void StopSpawning()
        {
            isSpawning = false;
            if (spawnCoroutine != null)
            {
                StopCoroutine(spawnCoroutine);
                spawnCoroutine = null;
            }
        }

        private IEnumerator SpawnLoop()
        {
            // Initial delay before first star
            yield return new WaitForSeconds(1.5f);

            while (isSpawning)
            {
                SpawnStar();
                float delay = GetNextDelay();
                yield return new WaitForSeconds(delay);
            }
        }

        private void SpawnStar()
        {
            if (currentPattern == null)
            {
                SpawnRandomStar();
                return;
            }

            switch (currentPattern.patternType)
            {
                case PatternType.Random:
                    SpawnRandomStar();
                    break;
                case PatternType.Sequence:
                    SpawnSequenceStar();
                    break;
                case PatternType.Double:
                    SpawnDoubleStar();
                    break;
                case PatternType.Triple:
                    SpawnTripleStar();
                    break;
                case PatternType.Burst:
                    SpawnBurstStar();
                    break;
                case PatternType.Silence:
                    SpawnSilenceStar();
                    break;
                case PatternType.PingPong:
                    SpawnPingPongStar();
                    break;
                case PatternType.Stairs:
                    SpawnStairsStar();
                    break;
                default:
                    SpawnRandomStar();
                    break;
            }
        }

        private void SpawnRandomStar()
        {
            MemberType[] members = { MemberType.Pied, MemberType.Tete, MemberType.Epaule };
            MemberType selected = members[Random.Range(0, members.Length)];
            OnStarSpawn?.Invoke(selected);

            string memberName = selected.ToString().ToLower();
            GameEvents.FireStarSpawned(memberName);
        }

        private void SpawnSequenceStar()
        {
            if (currentPattern.sequence == null || currentPattern.sequence.Length == 0)
            {
                SpawnRandomStar();
                return;
            }

            MemberType selected = currentPattern.sequence[sequenceIndex];
            sequenceIndex = (sequenceIndex + 1) % currentPattern.sequence.Length;
            OnStarSpawn?.Invoke(selected);

            string memberName = selected.ToString().ToLower();
            GameEvents.FireStarSpawned(memberName);
        }

        private void SpawnDoubleStar()
        {
            MemberType[] all = { MemberType.Pied, MemberType.Tete, MemberType.Epaule };
            int first = Random.Range(0, all.Length);
            int second = (first + 1 + Random.Range(0, all.Length - 1)) % all.Length;

            OnStarSpawn?.Invoke(all[first]);
            GameEvents.FireStarSpawned(all[first].ToString().ToLower());
            OnStarSpawn?.Invoke(all[second]);
            GameEvents.FireStarSpawned(all[second].ToString().ToLower());
            OnMultiStarSpawn?.Invoke(new[] { all[first], all[second] });
        }

        private void SpawnTripleStar()
        {
            MemberType[] triple = { MemberType.Pied, MemberType.Tete, MemberType.Epaule };
            foreach (var member in triple)
            {
                OnStarSpawn?.Invoke(member);
                GameEvents.FireStarSpawned(member.ToString().ToLower());
            }
            OnMultiStarSpawn?.Invoke(triple);
        }

        private void SpawnBurstStar()
        {
            if (!inBurst && currentPattern != null)
            {
                inBurst = true;
                burstRemaining = currentPattern.burstCount;
            }

            SpawnRandomStar();

            burstRemaining--;
            if (burstRemaining <= 0)
            {
                inBurst = false;
            }
        }

        private void SpawnSilenceStar()
        {
            if (!inSilence && Random.value < 0.2f)
            {
                inSilence = true;
                return;
            }

            if (inSilence)
            {
                inSilence = false;
                int count = currentPattern != null ? currentPattern.starsAfterSilence : 4;
                for (int i = 0; i < count; i++)
                {
                    SpawnRandomStar();
                }
                return;
            }

            SpawnRandomStar();
        }

        private void SpawnPingPongStar()
        {
            MemberType[] pingPong = { MemberType.Pied, MemberType.Epaule };
            MemberType selected = pingPong[sequenceIndex % 2];
            sequenceIndex++;

            OnStarSpawn?.Invoke(selected);
            GameEvents.FireStarSpawned(selected.ToString().ToLower());
        }

        private void SpawnStairsStar()
        {
            MemberType[] stairs = {
                MemberType.Pied, MemberType.Tete, MemberType.Epaule,
                MemberType.Tete, MemberType.Pied
            };
            MemberType selected = stairs[sequenceIndex % stairs.Length];
            sequenceIndex++;

            OnStarSpawn?.Invoke(selected);
            GameEvents.FireStarSpawned(selected.ToString().ToLower());
        }

        private float GetNextDelay()
        {
            float baseDelay = spawnInterval;
            if (currentPattern != null)
            {
                if (inBurst && currentPattern.isBurst)
                {
                    baseDelay = currentPattern.burstInterval;
                }
                else if (inSilence && currentPattern.hasSilence)
                {
                    baseDelay = currentPattern.silenceDuration;
                }
                else
                {
                    baseDelay = currentPattern.GetNextDelay();
                }
            }
            return baseDelay / Mathf.Max(0.1f, speedMultiplier);
        }

        /// <summary>
        /// Forces a star spawn on a specific member.
        /// </summary>
        public void ForceSpawnStar(MemberType member)
        {
            OnStarSpawn?.Invoke(member);
            string memberName = member.ToString().ToLower();
            GameEvents.FireStarSpawned(memberName);
        }

        /// <summary>
        /// Resets the sequence index to the beginning.
        /// </summary>
        public void ResetSequence()
        {
            sequenceIndex = 0;
            inBurst = false;
            inSilence = false;
            burstRemaining = 0;
        }
    }
}
