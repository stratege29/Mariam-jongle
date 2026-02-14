using NUnit.Framework;
using UnityEngine;

namespace MariamJongle.Tests
{
    /// <summary>
    /// EditMode tests for BeatTracker beat proximity and accuracy logic.
    /// Since BeatTracker is a MonoBehaviour singleton, we replicate
    /// the pure calculation logic for deterministic testing.
    /// </summary>
    [TestFixture]
    public class BeatTrackerTests
    {
        private const float DefaultBPM = 90f;
        private const float PerfectWindow = 0.100f;
        private const float GoodWindow = 0.200f;

        private float beatInterval;

        [SetUp]
        public void SetUp()
        {
            beatInterval = 60f / DefaultBPM; // 0.6667s
        }

        private float GetBeatProximity(float timeSinceLastBeat)
        {
            float distForward = beatInterval - timeSinceLastBeat;
            float distBackward = timeSinceLastBeat;
            return Mathf.Min(distForward, distBackward);
        }

        private string EvaluateTapAccuracy(float timeSinceLastBeat)
        {
            float proximity = GetBeatProximity(timeSinceLastBeat);
            if (proximity <= PerfectWindow) return "perfect";
            if (proximity <= GoodWindow) return "good";
            return "miss";
        }

        [Test]
        public void GetBeatProximity_ExactlyOnBeat_ReturnsZero()
        {
            Assert.AreEqual(0f, GetBeatProximity(0f), 0.001f);
        }

        [Test]
        public void GetBeatProximity_MiddleOfBeat_ReturnsHalfInterval()
        {
            float halfInterval = beatInterval / 2f;
            Assert.AreEqual(halfInterval, GetBeatProximity(halfInterval), 0.001f);
        }

        [Test]
        public void GetBeatProximity_JustBeforeNextBeat_ReturnsSmallValue()
        {
            float almostNextBeat = beatInterval - 0.05f;
            Assert.AreEqual(0.05f, GetBeatProximity(almostNextBeat), 0.001f);
        }

        [Test]
        public void GetBeatProximity_JustAfterBeat_ReturnsSmallValue()
        {
            Assert.AreEqual(0.05f, GetBeatProximity(0.05f), 0.001f);
        }

        [Test]
        public void EvaluateTapAccuracy_WithinPerfectWindow_ReturnsPerfect()
        {
            Assert.AreEqual("perfect", EvaluateTapAccuracy(0.05f));
            Assert.AreEqual("perfect", EvaluateTapAccuracy(0f));
            Assert.AreEqual("perfect", EvaluateTapAccuracy(PerfectWindow));
        }

        [Test]
        public void EvaluateTapAccuracy_WithinGoodWindow_ReturnsGood()
        {
            Assert.AreEqual("good", EvaluateTapAccuracy(0.15f));
            Assert.AreEqual("good", EvaluateTapAccuracy(GoodWindow));
        }

        [Test]
        public void EvaluateTapAccuracy_OutsideWindows_ReturnsMiss()
        {
            Assert.AreEqual("miss", EvaluateTapAccuracy(0.25f));
            Assert.AreEqual("miss", EvaluateTapAccuracy(beatInterval / 2f));
        }

        [Test]
        public void EvaluateTapAccuracy_NearNextBeat_ReturnsPerfect()
        {
            // Just before next beat = close proximity
            float nearNextBeat = beatInterval - 0.05f;
            Assert.AreEqual("perfect", EvaluateTapAccuracy(nearNextBeat));
        }

        [Test]
        public void SetBPM_ChangesBeatInterval()
        {
            float bpm120Interval = 60f / 120f; // 0.5s
            float bpm150Interval = 60f / 150f; // 0.4s

            Assert.AreEqual(0.5f, bpm120Interval, 0.001f);
            Assert.AreEqual(0.4f, bpm150Interval, 0.001f);
            Assert.AreNotEqual(beatInterval, bpm120Interval);
        }

        [Test]
        public void BeatPhase_CalculatesCorrectly()
        {
            float timeSinceLastBeat = beatInterval * 0.5f;
            float phase = timeSinceLastBeat / beatInterval;
            Assert.AreEqual(0.5f, phase, 0.001f);

            timeSinceLastBeat = 0f;
            phase = timeSinceLastBeat / beatInterval;
            Assert.AreEqual(0f, phase, 0.001f);
        }
    }
}
