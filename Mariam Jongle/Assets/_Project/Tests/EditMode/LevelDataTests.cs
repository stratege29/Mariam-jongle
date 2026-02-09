using NUnit.Framework;
using UnityEngine;
using MariamJongle.Data;

namespace MariamJongle.Tests
{
    [TestFixture]
    public class LevelDataTests
    {
        private LevelData levelData;

        [SetUp]
        public void SetUp()
        {
            levelData = ScriptableObject.CreateInstance<LevelData>();
            levelData.star1Threshold = 1000;
            levelData.star2Threshold = 2500;
            levelData.star3Threshold = 5000;
            levelData.targetScore = 2000;
            levelData.targetTime = 60f;
            levelData.targetStars = 10;
            levelData.levelType = LevelType.Score;
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(levelData);
        }

        [Test]
        public void Test_GetStarsForScore_ZeroStars_BelowThreshold()
        {
            Assert.AreEqual(0, levelData.GetStarsForScore(500));
            Assert.AreEqual(0, levelData.GetStarsForScore(0));
            Assert.AreEqual(0, levelData.GetStarsForScore(999));
        }

        [Test]
        public void Test_GetStarsForScore_OneStar()
        {
            Assert.AreEqual(1, levelData.GetStarsForScore(1000));
            Assert.AreEqual(1, levelData.GetStarsForScore(1500));
            Assert.AreEqual(1, levelData.GetStarsForScore(2499));
        }

        [Test]
        public void Test_GetStarsForScore_TwoStars()
        {
            Assert.AreEqual(2, levelData.GetStarsForScore(2500));
            Assert.AreEqual(2, levelData.GetStarsForScore(3000));
            Assert.AreEqual(2, levelData.GetStarsForScore(4999));
        }

        [Test]
        public void Test_GetStarsForScore_ThreeStars()
        {
            Assert.AreEqual(3, levelData.GetStarsForScore(5000));
            Assert.AreEqual(3, levelData.GetStarsForScore(10000));
        }

        [Test]
        public void Test_GetStarsForScore_ExactThresholds()
        {
            Assert.AreEqual(1, levelData.GetStarsForScore(1000));
            Assert.AreEqual(2, levelData.GetStarsForScore(2500));
            Assert.AreEqual(3, levelData.GetStarsForScore(5000));
        }

        [Test]
        public void Test_IsObjectiveComplete_ScoreType_True()
        {
            levelData.levelType = LevelType.Score;
            levelData.targetScore = 2000;

            Assert.IsTrue(levelData.IsObjectiveComplete(2000, 0f, 0, 0));
            Assert.IsTrue(levelData.IsObjectiveComplete(3000, 0f, 0, 0));
        }

        [Test]
        public void Test_IsObjectiveComplete_ScoreType_False()
        {
            levelData.levelType = LevelType.Score;
            levelData.targetScore = 2000;

            Assert.IsFalse(levelData.IsObjectiveComplete(1999, 0f, 0, 0));
            Assert.IsFalse(levelData.IsObjectiveComplete(0, 0f, 0, 0));
        }

        [Test]
        public void Test_IsObjectiveComplete_SurvivalType()
        {
            levelData.levelType = LevelType.Survival;
            levelData.targetTime = 60f;

            Assert.IsFalse(levelData.IsObjectiveComplete(0, 59f, 0, 0));
            Assert.IsTrue(levelData.IsObjectiveComplete(0, 60f, 0, 0));
            Assert.IsTrue(levelData.IsObjectiveComplete(0, 120f, 0, 0));
        }

        [Test]
        public void Test_IsObjectiveComplete_ComboType()
        {
            levelData.levelType = LevelType.Combo;
            levelData.targetStars = 10;

            Assert.IsFalse(levelData.IsObjectiveComplete(0, 0f, 9, 0));
            Assert.IsTrue(levelData.IsObjectiveComplete(0, 0f, 10, 0));
            Assert.IsTrue(levelData.IsObjectiveComplete(0, 0f, 15, 0));
        }

        [Test]
        public void Test_IsObjectiveComplete_MemberType()
        {
            levelData.levelType = LevelType.Member;
            levelData.targetScore = 50; // reused for member hit count

            Assert.IsFalse(levelData.IsObjectiveComplete(0, 0f, 0, 49));
            Assert.IsTrue(levelData.IsObjectiveComplete(0, 0f, 0, 50));
        }
    }
}
