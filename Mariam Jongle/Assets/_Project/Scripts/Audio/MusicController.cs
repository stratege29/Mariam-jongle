using UnityEngine;
using System.Collections;

namespace MariamJongle.Audio
{
    /// <summary>
    /// Optional: Handles smooth crossfade transitions between music tracks.
    /// Attach to the same GameObject as AudioManager for music upgrade transitions.
    /// </summary>
    public class MusicController : MonoBehaviour
    {
        [Header("Audio Sources (for crossfade)")]
        [SerializeField] private AudioSource sourceA;
        [SerializeField] private AudioSource sourceB;

        [Header("Crossfade")]
        [SerializeField] private float crossfadeDuration = 1.5f;

        private AudioSource activeSource;
        private AudioSource inactiveSource;
        private Coroutine crossfadeCoroutine;

        private void Awake()
        {
            activeSource = sourceA;
            inactiveSource = sourceB;
        }

        /// <summary>
        /// Crossfade from current track to new track.
        /// </summary>
        public void CrossfadeTo(AudioClip newClip, float volume = 0.7f)
        {
            if (newClip == null) return;
            if (activeSource != null && activeSource.clip == newClip && activeSource.isPlaying)
                return;

            if (crossfadeCoroutine != null)
                StopCoroutine(crossfadeCoroutine);

            crossfadeCoroutine = StartCoroutine(CrossfadeCoroutine(newClip, volume));
        }

        private IEnumerator CrossfadeCoroutine(AudioClip newClip, float targetVolume)
        {
            // Setup inactive source with new clip
            inactiveSource.clip = newClip;
            inactiveSource.loop = true;
            inactiveSource.volume = 0f;

            // Sync playback position for BPM transitions (optional)
            if (activeSource.isPlaying && activeSource.clip != null)
            {
                float normalizedTime = activeSource.time / activeSource.clip.length;
                if (newClip.length > 0)
                {
                    inactiveSource.time = normalizedTime * newClip.length;
                }
            }

            inactiveSource.Play();

            float elapsed = 0f;
            float startVolume = activeSource.volume;

            while (elapsed < crossfadeDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = elapsed / crossfadeDuration;

                activeSource.volume = Mathf.Lerp(startVolume, 0f, t);
                inactiveSource.volume = Mathf.Lerp(0f, targetVolume, t);

                yield return null;
            }

            activeSource.Stop();
            activeSource.volume = 0f;
            inactiveSource.volume = targetVolume;

            // Swap sources
            (activeSource, inactiveSource) = (inactiveSource, activeSource);

            crossfadeCoroutine = null;
        }

        public void StopAll()
        {
            if (crossfadeCoroutine != null)
            {
                StopCoroutine(crossfadeCoroutine);
                crossfadeCoroutine = null;
            }

            if (sourceA != null) sourceA.Stop();
            if (sourceB != null) sourceB.Stop();
        }

        public void Pause()
        {
            if (activeSource != null && activeSource.isPlaying)
                activeSource.Pause();
        }

        public void Resume()
        {
            if (activeSource != null && !activeSource.isPlaying)
                activeSource.UnPause();
        }

        // --- Crossfade with track name ---

        /// <summary>
        /// Crossfade to a new track with explicit duration and track name for deduplication.
        /// </summary>
        public void CrossfadeToTrack(AudioClip clip, string trackName, float duration)
        {
            if (clip == null) return;
            if (activeSource != null && activeSource.clip == clip && activeSource.isPlaying)
                return;

            if (crossfadeCoroutine != null)
                StopCoroutine(crossfadeCoroutine);

            crossfadeDuration = duration;
            crossfadeCoroutine = StartCoroutine(CrossfadeCoroutine(clip, 0.7f));
        }

        // --- Volume Ducking ---

        private Coroutine duckCoroutine;
        private float preDuckVolume = 1f;

        /// <summary>
        /// Smoothly duck the music volume to a target multiplier over duration.
        /// Useful for special modes (Fever, Griot) where SFX need to be more prominent.
        /// </summary>
        public void VolumeDuck(float targetMultiplier, float duration)
        {
            if (activeSource == null) return;

            if (duckCoroutine != null)
                StopCoroutine(duckCoroutine);

            preDuckVolume = activeSource.volume;
            duckCoroutine = StartCoroutine(FadeVolume(activeSource.volume * targetMultiplier, duration));
        }

        /// <summary>
        /// Restore volume to pre-duck level.
        /// </summary>
        public void RestoreVolume(float duration)
        {
            if (activeSource == null) return;

            if (duckCoroutine != null)
                StopCoroutine(duckCoroutine);

            duckCoroutine = StartCoroutine(FadeVolume(preDuckVolume, duration));
        }

        private IEnumerator FadeVolume(float targetVolume, float duration)
        {
            if (activeSource == null) yield break;

            float startVolume = activeSource.volume;
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                activeSource.volume = Mathf.Lerp(startVolume, targetVolume, t);
                yield return null;
            }

            activeSource.volume = targetVolume;
            duckCoroutine = null;
        }
    }
}
