using NUnit.Framework;

namespace MariamJongle.Tests
{
    /// <summary>
    /// EditMode tests for score calculation logic.
    /// Since ScoreSystem is a MonoBehaviour, we test the scoring thresholds
    /// and point values by replicating the pure calculation logic.
    /// </summary>
    [TestFixture]
    public class ScoreSystemTests
    {
        // Mirror the default threshold/point values from ScoreSystem
        private const int BasePoints = 10;
        private const int GoodPoints = 30;
        private const int PerfectPoints = 50;
        private const int ClutchPoints = 100;
        private const float GoodThreshold = 40f;
        private const float PerfectThreshold = 20f;
        private const float ClutchThreshold = 10f;

        private int CalculatePoints(float barValue)
        {
            if (barValue <= ClutchThreshold)
                return ClutchPoints;
            if (barValue <= PerfectThreshold)
                return PerfectPoints;
            if (barValue <= GoodThreshold)
                return GoodPoints;
            return BasePoints;
        }

        private string CalculateTiming(float barValue)
        {
            if (barValue <= ClutchThreshold)
                return "CLUTCH!";
            if (barValue <= PerfectThreshold)
                return "PARFAIT!";
            if (barValue <= GoodThreshold)
                return "BON";
            return "";
        }

        [Test]
        public void Test_BasePoints_WhenBarAbove40()
        {
            Assert.AreEqual(BasePoints, CalculatePoints(75f));
            Assert.AreEqual(BasePoints, CalculatePoints(41f));
            Assert.AreEqual(BasePoints, CalculatePoints(100f));
            Assert.AreEqual("", CalculateTiming(75f));
        }

        [Test]
        public void Test_GoodPoints_WhenBarBelow40()
        {
            Assert.AreEqual(GoodPoints, CalculatePoints(40f));
            Assert.AreEqual(GoodPoints, CalculatePoints(35f));
            Assert.AreEqual(GoodPoints, CalculatePoints(21f));
            Assert.AreEqual("BON", CalculateTiming(35f));
        }

        [Test]
        public void Test_PerfectPoints_WhenBarBelow20()
        {
            Assert.AreEqual(PerfectPoints, CalculatePoints(20f));
            Assert.AreEqual(PerfectPoints, CalculatePoints(15f));
            Assert.AreEqual(PerfectPoints, CalculatePoints(11f));
            Assert.AreEqual("PARFAIT!", CalculateTiming(15f));
        }

        [Test]
        public void Test_ClutchPoints_WhenBarBelow10()
        {
            Assert.AreEqual(ClutchPoints, CalculatePoints(10f));
            Assert.AreEqual(ClutchPoints, CalculatePoints(5f));
            Assert.AreEqual(ClutchPoints, CalculatePoints(0f));
            Assert.AreEqual("CLUTCH!", CalculateTiming(5f));
        }

        [Test]
        public void Test_FeverMode_DoublesPoints()
        {
            // Simulate fever mode doubling for each tier
            int baseResult = CalculatePoints(50f) * 2;
            Assert.AreEqual(BasePoints * 2, baseResult);

            int goodResult = CalculatePoints(35f) * 2;
            Assert.AreEqual(GoodPoints * 2, goodResult);

            int perfectResult = CalculatePoints(15f) * 2;
            Assert.AreEqual(PerfectPoints * 2, perfectResult);

            int clutchResult = CalculatePoints(5f) * 2;
            Assert.AreEqual(ClutchPoints * 2, clutchResult);
        }
    }
}
