using UnityEngine;
using MariamJongle.Core;

namespace MariamJongle.Gameplay
{
    /// <summary>
    /// Rhythm scoring for member taps. Delegates beat tracking to BeatTracker
    /// and awards bonus points when member taps land on the beat.
    /// </summary>
    public class RhythmSystem : MonoBehaviour
    {
        [Header("Rhythm Bonus")]
        [SerializeField] private int rhythmBonusPoints = 20;

        public float CurrentBPM => BeatTracker.Instance != null ? BeatTracker.Instance.CurrentBPM : 90f;
        public int BeatCount => BeatTracker.Instance != null ? BeatTracker.Instance.BeatCount : 0;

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

        private void HandleBPMChanged(string trackName)
        {
            if (BeatTracker.Instance == null) return;

            if (trackName.Contains("90"))
                BeatTracker.Instance.SetBPM(90f);
            else if (trackName.Contains("120"))
                BeatTracker.Instance.SetBPM(120f);
            else if (trackName.Contains("150"))
                BeatTracker.Instance.SetBPM(150f);
        }

        private void HandleButtonPressed(string member)
        {
            if (member == "bonus" || member == "djembe") return;
            if (BeatTracker.Instance == null) return;

            string accuracy = BeatTracker.Instance.EvaluateTapAccuracy();

            if (accuracy == "perfect")
            {
                if (ScoreSystem.Instance != null)
                {
                    ScoreSystem.Instance.AddScore(rhythmBonusPoints, "RYTHME!");
                }
                GameEvents.FireBeatAccuracy(member, rhythmBonusPoints);
            }
            else if (accuracy == "good")
            {
                int halfBonus = rhythmBonusPoints / 2;
                if (ScoreSystem.Instance != null)
                {
                    ScoreSystem.Instance.AddScore(halfBonus, "rythme");
                }
                GameEvents.FireBeatAccuracy(member, halfBonus);
            }
        }

        public void ResetState()
        {
            if (BeatTracker.Instance != null)
            {
                BeatTracker.Instance.ResetState();
            }
        }
    }
}
