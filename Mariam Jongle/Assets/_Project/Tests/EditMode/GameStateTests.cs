using NUnit.Framework;
using System;
using MariamJongle.Core;

namespace MariamJongle.Tests
{
    [TestFixture]
    public class GameStateTests
    {
        [Test]
        public void Test_GameState_HasMenu()
        {
            Assert.IsTrue(Enum.IsDefined(typeof(GameState), GameState.Menu));
        }

        [Test]
        public void Test_GameState_HasPlaying()
        {
            Assert.IsTrue(Enum.IsDefined(typeof(GameState), GameState.Playing));
        }

        [Test]
        public void Test_GameState_HasPaused()
        {
            Assert.IsTrue(Enum.IsDefined(typeof(GameState), GameState.Paused));
        }

        [Test]
        public void Test_GameState_HasGameOver()
        {
            Assert.IsTrue(Enum.IsDefined(typeof(GameState), GameState.GameOver));
        }

        [Test]
        public void Test_GameState_HasResult()
        {
            Assert.IsTrue(Enum.IsDefined(typeof(GameState), GameState.Result));
        }

        [Test]
        public void Test_GameState_HasLoading()
        {
            Assert.IsTrue(Enum.IsDefined(typeof(GameState), GameState.Loading));
        }

        [Test]
        public void Test_GameState_HasTutorial()
        {
            Assert.IsTrue(Enum.IsDefined(typeof(GameState), GameState.Tutorial));
        }

        [Test]
        public void Test_GameState_EnumCount_Is7()
        {
            var values = Enum.GetValues(typeof(GameState));
            Assert.AreEqual(7, values.Length, "GameState should have exactly 7 values");
        }
    }
}
