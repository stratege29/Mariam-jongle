using NUnit.Framework;
using System.Collections.Generic;

namespace MariamJongle.Tests
{
    /// <summary>
    /// EditMode tests for combo system logic.
    /// Tests the pure combo counting, milestone detection, and max tracking logic
    /// without requiring MonoBehaviour instantiation.
    /// </summary>
    [TestFixture]
    public class ComboSystemTests
    {
        // Lightweight combo simulator mirroring ComboSystem logic
        private int currentCombo;
        private int maxCombo;
        private int lastMilestoneReached;
        private List<int> firedMilestones;

        private const int CaurisThreshold = 5;
        private const int RefillThreshold = 10;
        private const int SlowdownThreshold = 15;
        private const int FeverThreshold = 20;
        private const int GriotThreshold = 30;

        [SetUp]
        public void SetUp()
        {
            currentCombo = 0;
            maxCombo = 0;
            lastMilestoneReached = 0;
            firedMilestones = new List<int>();
        }

        private void AddCombo()
        {
            currentCombo++;
            if (currentCombo > maxCombo)
                maxCombo = currentCombo;
            CheckMilestones();
        }

        private void LoseCombo()
        {
            if (currentCombo <= 0) return;
            currentCombo = 0;
        }

        private void CheckMilestones()
        {
            if (currentCombo <= lastMilestoneReached) return;

            if (currentCombo >= CaurisThreshold && lastMilestoneReached < CaurisThreshold)
                firedMilestones.Add(CaurisThreshold);

            if (currentCombo >= RefillThreshold && lastMilestoneReached < RefillThreshold)
                firedMilestones.Add(RefillThreshold);

            if (currentCombo >= SlowdownThreshold && lastMilestoneReached < SlowdownThreshold)
                firedMilestones.Add(SlowdownThreshold);

            if (currentCombo >= FeverThreshold && lastMilestoneReached < FeverThreshold)
                firedMilestones.Add(FeverThreshold);

            if (currentCombo >= GriotThreshold && lastMilestoneReached < GriotThreshold)
                firedMilestones.Add(GriotThreshold);

            lastMilestoneReached = currentCombo;
        }

        [Test]
        public void Test_ComboIncrements_OnStarCollected()
        {
            Assert.AreEqual(0, currentCombo);

            AddCombo();
            Assert.AreEqual(1, currentCombo);

            AddCombo();
            Assert.AreEqual(2, currentCombo);

            AddCombo();
            Assert.AreEqual(3, currentCombo);
        }

        [Test]
        public void Test_ComboResets_OnStarMissed()
        {
            AddCombo();
            AddCombo();
            AddCombo();
            Assert.AreEqual(3, currentCombo);

            LoseCombo();
            Assert.AreEqual(0, currentCombo);

            // Losing combo when already at 0 should be safe
            LoseCombo();
            Assert.AreEqual(0, currentCombo);
        }

        [Test]
        public void Test_Milestone_GreaterThanOrEqual_NotJustEqual()
        {
            // Increment to exactly threshold 5 - milestone should fire
            for (int i = 0; i < 5; i++)
                AddCombo();

            Assert.IsTrue(firedMilestones.Contains(CaurisThreshold),
                "Cauris milestone should fire at exact threshold");

            // Continue past refill threshold - should also fire
            for (int i = 0; i < 5; i++)
                AddCombo();

            Assert.IsTrue(firedMilestones.Contains(RefillThreshold),
                "Refill milestone should fire at exact threshold");
        }

        [Test]
        public void Test_MultipleMilestones_CanFire_WhenSkipped()
        {
            // Reset and add combo to 21 - should fire cauris(5), refill(10),
            // slowdown(15), and fever(20) milestones progressively
            for (int i = 0; i < 21; i++)
                AddCombo();

            Assert.IsTrue(firedMilestones.Contains(CaurisThreshold),
                "Cauris milestone should have fired");
            Assert.IsTrue(firedMilestones.Contains(RefillThreshold),
                "Refill milestone should have fired");
            Assert.IsTrue(firedMilestones.Contains(SlowdownThreshold),
                "Slowdown milestone should have fired");
            Assert.IsTrue(firedMilestones.Contains(FeverThreshold),
                "Fever milestone should have fired");
            Assert.IsFalse(firedMilestones.Contains(GriotThreshold),
                "Griot milestone should NOT have fired yet at combo 21");

            // Continue to 30 for griot
            for (int i = 0; i < 9; i++)
                AddCombo();

            Assert.IsTrue(firedMilestones.Contains(GriotThreshold),
                "Griot milestone should fire at combo 30");
        }

        [Test]
        public void Test_MaxCombo_TracksHighest()
        {
            for (int i = 0; i < 7; i++)
                AddCombo();
            Assert.AreEqual(7, maxCombo);

            LoseCombo();
            Assert.AreEqual(0, currentCombo);
            Assert.AreEqual(7, maxCombo, "MaxCombo should not decrease on combo loss");

            for (int i = 0; i < 3; i++)
                AddCombo();
            Assert.AreEqual(7, maxCombo, "MaxCombo should remain at previous high");

            for (int i = 0; i < 10; i++)
                AddCombo();
            Assert.AreEqual(13, maxCombo, "MaxCombo should update when surpassed");
        }
    }
}
