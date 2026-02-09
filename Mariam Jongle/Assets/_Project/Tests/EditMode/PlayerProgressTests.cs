using NUnit.Framework;
using UnityEngine;
using MariamJongle.Data;

namespace MariamJongle.Tests
{
    [TestFixture]
    public class PlayerProgressTests
    {
        [SetUp]
        public void SetUp()
        {
            PlayerPrefs.DeleteAll();
        }

        [TearDown]
        public void TearDown()
        {
            PlayerPrefs.DeleteAll();
        }

        [Test]
        public void Test_AddCauris_IncreasesBalance()
        {
            Assert.AreEqual(0, PlayerProgress.GetCauris());

            PlayerProgress.AddCauris(100);
            Assert.AreEqual(100, PlayerProgress.GetCauris());

            PlayerProgress.AddCauris(250);
            Assert.AreEqual(350, PlayerProgress.GetCauris());
        }

        [Test]
        public void Test_SpendCauris_DecreasesBalance()
        {
            PlayerProgress.AddCauris(500);

            bool result = PlayerProgress.SpendCauris(200);
            Assert.IsTrue(result);
            Assert.AreEqual(300, PlayerProgress.GetCauris());
        }

        [Test]
        public void Test_SpendCauris_ReturnsFalse_WhenInsufficient()
        {
            PlayerProgress.AddCauris(100);

            bool result = PlayerProgress.SpendCauris(200);
            Assert.IsFalse(result);
            Assert.AreEqual(100, PlayerProgress.GetCauris(), "Balance should remain unchanged");
        }

        [Test]
        public void Test_LevelStars_SavesCorrectly()
        {
            Assert.AreEqual(0, PlayerProgress.GetLevelStars("1-1"));

            PlayerProgress.SetLevelStars("1-1", 2);
            Assert.AreEqual(2, PlayerProgress.GetLevelStars("1-1"));
        }

        [Test]
        public void Test_LevelStars_OnlyUpdates_WhenHigher()
        {
            PlayerProgress.SetLevelStars("1-1", 3);
            Assert.AreEqual(3, PlayerProgress.GetLevelStars("1-1"));

            // Attempt to set lower stars - should not downgrade
            PlayerProgress.SetLevelStars("1-1", 1);
            Assert.AreEqual(3, PlayerProgress.GetLevelStars("1-1"), "Stars should not decrease");
        }

        [Test]
        public void Test_GetWorldStars_SumsAllLevels()
        {
            PlayerProgress.SetLevelStars("1-1", 3);
            PlayerProgress.SetLevelStars("1-2", 2);
            PlayerProgress.SetLevelStars("1-3", 1);

            Assert.AreEqual(6, PlayerProgress.GetWorldStars(1));
        }

        [Test]
        public void Test_GetTotalStars_SumsAllWorlds()
        {
            PlayerProgress.SetLevelStars("1-1", 3);
            PlayerProgress.SetLevelStars("2-1", 2);
            PlayerProgress.SetLevelStars("3-5", 1);

            Assert.AreEqual(6, PlayerProgress.GetTotalStars());
        }

        [Test]
        public void Test_InfiniteLives_FirstTenLevels()
        {
            Assert.IsTrue(PlayerProgress.HasInfiniteLives("1-1"));
            Assert.IsTrue(PlayerProgress.HasInfiniteLives("1-5"));
            Assert.IsTrue(PlayerProgress.HasInfiniteLives("1-10"));
        }

        [Test]
        public void Test_InfiniteLives_FalseAfterLevel10()
        {
            Assert.IsFalse(PlayerProgress.HasInfiniteLives("1-11"));
            Assert.IsFalse(PlayerProgress.HasInfiniteLives("2-1"));
            Assert.IsFalse(PlayerProgress.HasInfiniteLives("3-5"));
        }

        [Test]
        public void Test_HighScore_OnlyUpdatesWhenHigher()
        {
            PlayerProgress.SetHighScore(1000);
            Assert.AreEqual(1000, PlayerProgress.GetHighScore());

            PlayerProgress.SetHighScore(500);
            Assert.AreEqual(1000, PlayerProgress.GetHighScore(), "High score should not decrease");

            PlayerProgress.SetHighScore(2000);
            Assert.AreEqual(2000, PlayerProgress.GetHighScore());
        }

        [Test]
        public void Test_IsFirstPlay_TrueInitially()
        {
            Assert.IsTrue(PlayerProgress.IsFirstPlay());

            PlayerProgress.IncrementTotalGames();
            Assert.IsFalse(PlayerProgress.IsFirstPlay());
        }

        [Test]
        public void Test_Equipment_OwnAndEquip()
        {
            Assert.IsFalse(PlayerProgress.IsEquipmentOwned("ball_fire"));

            PlayerProgress.UnlockEquipment("ball_fire");
            Assert.IsTrue(PlayerProgress.IsEquipmentOwned("ball_fire"));

            PlayerProgress.SetEquippedItem(EquipmentType.Ball, "ball_fire");
            Assert.AreEqual("ball_fire", PlayerProgress.GetEquippedItem(EquipmentType.Ball));
        }

        [Test]
        public void Test_NoAds_DefaultFalse()
        {
            Assert.IsFalse(PlayerProgress.HasNoAds());

            PlayerProgress.PurchaseNoAds();
            Assert.IsTrue(PlayerProgress.HasNoAds());
        }
    }
}
