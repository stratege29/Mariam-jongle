using UnityEngine;

namespace MariamJongle.Audio
{
    public enum SFXPriority
    {
        Low = 0,
        Normal = 1,
        High = 2,
        Critical = 3
    }

    /// <summary>
    /// Optional helper: provides pitch variation, priority-based playback,
    /// and spatial SFX playback. Can be used for more advanced audio effects beyond AudioManager.
    /// </summary>
    public class SFXController : MonoBehaviour
    {
        [Header("Pitch Variation")]
        [SerializeField] private float minPitch = 0.9f;
        [SerializeField] private float maxPitch = 1.1f;

        [Header("Pool")]
        [SerializeField] private AudioSource[] sfxSources;
        private int currentIndex;

        // Track priority per source slot for preemption
        private SFXPriority[] sourcePriorities;

        private void Awake()
        {
            if (sfxSources != null)
            {
                sourcePriorities = new SFXPriority[sfxSources.Length];
            }
        }

        /// <summary>
        /// Plays a clip with random pitch variation for variety.
        /// </summary>
        public void PlayWithVariation(AudioClip clip, float volume = 1f)
        {
            if (clip == null || sfxSources == null || sfxSources.Length == 0) return;

            AudioSource source = sfxSources[currentIndex];
            source.pitch = Random.Range(minPitch, maxPitch);
            source.volume = volume;
            source.PlayOneShot(clip);

            if (sourcePriorities != null)
                sourcePriorities[currentIndex] = SFXPriority.Normal;

            currentIndex = (currentIndex + 1) % sfxSources.Length;
        }

        /// <summary>
        /// Plays a clip with a custom pitch range for variation.
        /// </summary>
        public void PlayWithPitchVariation(AudioClip clip, float pitchRange = 0.05f)
        {
            if (clip == null || sfxSources == null || sfxSources.Length == 0) return;

            AudioSource source = sfxSources[currentIndex];
            source.pitch = 1f + Random.Range(-pitchRange, pitchRange);
            source.volume = 1f;
            source.PlayOneShot(clip);

            if (sourcePriorities != null)
                sourcePriorities[currentIndex] = SFXPriority.Normal;

            currentIndex = (currentIndex + 1) % sfxSources.Length;
        }

        /// <summary>
        /// Plays a clip at a specific pitch (useful for combo escalation).
        /// </summary>
        public void PlayAtPitch(AudioClip clip, float pitch, float volume = 1f)
        {
            if (clip == null || sfxSources == null || sfxSources.Length == 0) return;

            AudioSource source = sfxSources[currentIndex];
            source.pitch = pitch;
            source.volume = volume;
            source.PlayOneShot(clip);

            if (sourcePriorities != null)
                sourcePriorities[currentIndex] = SFXPriority.Normal;

            currentIndex = (currentIndex + 1) % sfxSources.Length;
        }

        /// <summary>
        /// Plays a clip with priority-based preemption. When the pool is full,
        /// lower priority sounds are preempted by higher priority ones.
        /// </summary>
        public void PlayPrioritized(AudioClip clip, SFXPriority priority)
        {
            if (clip == null || sfxSources == null || sfxSources.Length == 0) return;

            // First pass: find an idle source
            for (int i = 0; i < sfxSources.Length; i++)
            {
                if (!sfxSources[i].isPlaying)
                {
                    PlayOnSource(i, clip, priority);
                    return;
                }
            }

            // Second pass: preempt lowest priority source that is lower than requested
            int lowestIdx = -1;
            SFXPriority lowestPri = priority;

            if (sourcePriorities != null)
            {
                for (int i = 0; i < sfxSources.Length; i++)
                {
                    if (sourcePriorities[i] < lowestPri)
                    {
                        lowestPri = sourcePriorities[i];
                        lowestIdx = i;
                    }
                }
            }

            if (lowestIdx >= 0)
            {
                sfxSources[lowestIdx].Stop();
                PlayOnSource(lowestIdx, clip, priority);
                return;
            }

            // All sources at same or higher priority: use round-robin for Critical
            if (priority == SFXPriority.Critical)
            {
                sfxSources[currentIndex].Stop();
                PlayOnSource(currentIndex, clip, priority);
            }
        }

        private void PlayOnSource(int index, AudioClip clip, SFXPriority priority)
        {
            AudioSource source = sfxSources[index];
            source.pitch = 1f;
            source.volume = 1f;
            source.clip = clip;
            source.Play();

            if (sourcePriorities != null)
                sourcePriorities[index] = priority;

            currentIndex = (index + 1) % sfxSources.Length;
        }

        /// <summary>
        /// Plays escalating pitch for combo sounds.
        /// Higher combo = higher pitch.
        /// </summary>
        public void PlayComboSound(AudioClip clip, int comboCount, float volume = 1f)
        {
            float pitch = Mathf.Lerp(0.8f, 1.5f, Mathf.Clamp01(comboCount / 30f));
            PlayAtPitch(clip, pitch, volume);
        }
    }
}
