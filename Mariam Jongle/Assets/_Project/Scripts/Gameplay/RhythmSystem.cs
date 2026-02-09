using UnityEngine;
using MariamJongle.Core;

namespace MariamJongle.Gameplay
{
    /// <summary>
    /// Optional rhythm sync: tracks the beat of the music
    /// and awards bonus points for taps that align with the beat.
    /// </summary>
    public class RhythmSystem : MonoBehaviour
    {
        [Header("BPM Settings")]
        [SerializeField] private float currentBPM = 90f;
        [SerializeField] private float beatTolerance = 0.15f; // seconds tolerance for "on beat"

        [Header("Rhythm Bonus")]
        [SerializeField] private int rhythmBonusPoints = 20;

        private float beatInterval;
        private float timeSinceLastBeat;
        private int beatCount;

        public float CurrentBPM => currentBPM;
        public int BeatCount => beatCount;

        private void OnEnable()
        {
            GameEvents.OnMusicBPMChanged += HandleBPMChanged;
            GameEvents.OnButtonPressed += HandleButtonPressed;
        }

        private void OnDisable()
        {
            GameEvents.OnMusicBPMChanged -= HandleBPMChanged;
            GameEvents.OnButtonPressed -= HandleButtonPressed;
        }

        private void Start()
        {
            UpdateBeatInterval();
        }

        private void Update()
        {
            if (GameManager.Instance == null) return;
            if (GameManager.Instance.CurrentState != GameState.Playing) return;

            timeSinceLastBeat += Time.deltaTime;

            if (timeSinceLastBeat >= beatInterval)
            {
                timeSinceLastBeat -= beatInterval;
                beatCount++;
            }
        }

        public void SetBPM(float bpm)
        {
            currentBPM = bpm;
            UpdateBeatInterval();
        }

        private void HandleBPMChanged(string trackName)
        {
            // Extract BPM from track name
            if (trackName.Contains("90"))
                SetBPM(90f);
            else if (trackName.Contains("120"))
                SetBPM(120f);
            else if (trackName.Contains("150"))
                SetBPM(150f);
        }

        private void HandleButtonPressed(string member)
        {
            if (member == "bonus") return;

            // Check if the tap is close to a beat
            float distanceToBeat = Mathf.Min(
                timeSinceLastBeat,
                beatInterval - timeSinceLastBeat
            );

            if (distanceToBeat <= beatTolerance)
            {
                // On-beat bonus
                if (ScoreSystem.Instance != null)
                {
                    ScoreSystem.Instance.AddScore(rhythmBonusPoints, "RYTHME!");
                }
            }
        }

        private void UpdateBeatInterval()
        {
            beatInterval = 60f / currentBPM;
        }

        public void ResetState()
        {
            timeSinceLastBeat = 0f;
            beatCount = 0;
            SetBPM(90f);
        }
    }
}
