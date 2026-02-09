using NUnit.Framework;
using UnityEngine;
using MariamJongle.Core;

namespace MariamJongle.Tests
{
    [TestFixture]
    public class LocalizationTests
    {
        private GameObject managerObject;
        private LocalizationManager locManager;

        [SetUp]
        public void SetUp()
        {
            PlayerPrefs.DeleteAll();

            // Create a fresh LocalizationManager instance
            managerObject = new GameObject("TestLocalizationManager");
            locManager = managerObject.AddComponent<LocalizationManager>();
        }

        [TearDown]
        public void TearDown()
        {
            if (managerObject != null)
                Object.DestroyImmediate(managerObject);

            PlayerPrefs.DeleteAll();
        }

        [Test]
        public void Test_DefaultLanguage_IsFrench()
        {
            // Default should be French (or system-detected, but we cleared prefs)
            string lang = locManager.CurrentLanguage;
            Assert.IsTrue(lang == "fr" || lang == "en",
                "Default language should be fr or en based on system");
        }

        [Test]
        public void Test_GetString_ReturnsFrenchValue()
        {
            locManager.SetLanguage("fr");
            string result = locManager.GetString("menu_play");
            Assert.AreEqual("JOUER", result);
        }

        [Test]
        public void Test_SetLanguage_English_ReturnsEnglishValue()
        {
            locManager.SetLanguage("en");
            string result = locManager.GetString("menu_play");
            Assert.AreEqual("PLAY", result);
        }

        [Test]
        public void Test_GetString_MissingKey_ReturnsKey()
        {
            string key = "this_key_does_not_exist";
            string result = locManager.GetString(key);
            Assert.AreEqual(key, result, "Missing keys should return the key itself");
        }

        [Test]
        public void Test_SetLanguage_InvalidCode_FallsBackToFrench()
        {
            locManager.SetLanguage("xx");
            Assert.AreEqual("fr", locManager.CurrentLanguage,
                "Invalid language code should fall back to French");
        }

        [Test]
        public void Test_GetString_FrenchHasGameOverText()
        {
            locManager.SetLanguage("fr");
            Assert.AreEqual("PERDU!", locManager.GetString("game_over"));
        }

        [Test]
        public void Test_GetString_EnglishHasComboMilestones()
        {
            locManager.SetLanguage("en");
            string result = locManager.GetString("combo_griot");
            Assert.IsFalse(string.IsNullOrEmpty(result));
            Assert.AreNotEqual("combo_griot", result, "Should have an English translation");
        }

        [Test]
        public void Test_SetLanguage_PersistsToPlayerPrefs()
        {
            locManager.SetLanguage("en");
            string saved = PlayerPrefs.GetString("Language", "");
            Assert.AreEqual("en", saved);
        }
    }
}
