using UnityEngine;
using System;
using System.Collections.Generic;

namespace MariamJongle.Core
{
    /// <summary>
    /// Manages localization for French and English.
    /// Provides static shorthand T() for quick string lookup.
    /// </summary>
    public class LocalizationManager : PersistentSingleton<LocalizationManager>
    {
        private string currentLanguage = "fr";
        private Dictionary<string, Dictionary<string, string>> strings;

        public static event Action<string> OnLanguageChanged;

        public string CurrentLanguage => currentLanguage;

        protected override void Awake()
        {
            base.Awake();
            if (Instance == this)
            {
                LoadStrings();
                LoadSavedLanguage();
            }
        }

        private void LoadSavedLanguage()
        {
            string saved = PlayerPrefs.GetString("Language", "");
            if (!string.IsNullOrEmpty(saved) && strings.ContainsKey(saved))
            {
                currentLanguage = saved;
            }
            else
            {
                currentLanguage = DetectSystemLanguage();
            }
        }

        public void SetLanguage(string langCode)
        {
            if (!strings.ContainsKey(langCode))
            {
                Debug.LogWarning($"[LocalizationManager] Language '{langCode}' not available. Falling back to French.");
                langCode = "fr";
            }

            currentLanguage = langCode;
            PlayerPrefs.SetString("Language", langCode);
            PlayerPrefs.Save();
            OnLanguageChanged?.Invoke(langCode);
        }

        public string GetString(string key)
        {
            if (strings.TryGetValue(currentLanguage, out var langDict))
            {
                if (langDict.TryGetValue(key, out string value))
                {
                    return value;
                }
            }

            // Fallback to French
            if (currentLanguage != "fr" && strings.TryGetValue("fr", out var frDict))
            {
                if (frDict.TryGetValue(key, out string value))
                {
                    return value;
                }
            }

            // Return the key itself as last resort
            return key;
        }

        public static string T(string key)
        {
            if (Instance == null) return key;
            return Instance.GetString(key);
        }

        public string DetectSystemLanguage()
        {
            SystemLanguage sysLang = Application.systemLanguage;
            switch (sysLang)
            {
                case SystemLanguage.English:
                    return "en";
                case SystemLanguage.French:
                default:
                    return "fr";
            }
        }

        private void LoadStrings()
        {
            strings = new Dictionary<string, Dictionary<string, string>>();

            // --- French ---
            var fr = new Dictionary<string, string>
            {
                // Menu
                { "menu_play", "JOUER" },
                { "menu_world_map", "CARTE" },
                { "menu_shop", "BOUTIQUE" },
                { "menu_settings", "PARAM\u00c8TRES" },

                // Gameplay
                { "game_score", "SCORE" },
                { "game_combo", "COMBO" },
                { "game_pause", "PAUSE" },
                { "game_resume", "REPRENDRE" },
                { "game_restart", "RECOMMENCER" },
                { "game_menu", "MENU" },
                { "game_over", "PERDU!" },
                { "game_best", "MEILLEUR" },
                { "game_time", "TEMPS" },
                { "game_max_combo", "MAX COMBO" },

                // Results
                { "result_victory", "BRAVO!" },
                { "result_new_record", "NOUVEAU RECORD!" },
                { "result_next", "SUIVANT" },
                { "result_replay", "REJOUER" },

                // Combo
                { "combo_cauris", "PLUIE DE CAURIS!" },
                { "combo_refill", "BARRES PLEINES!" },
                { "combo_slowdown", "RALENTISSEMENT!" },
                { "combo_fever", "MODE FI\u00c8VRE!" },
                { "combo_griot", "MODE GRIOT!" },

                // Tutorial
                { "tutorial_welcome", "Bienvenue dans Mariam Jongle!" },
                { "tutorial_bars", "Les barres se vident - ne les laisse pas atteindre z\u00e9ro!" },
                { "tutorial_pied", "Appuie sur PIED pour remplir cette barre" },
                { "tutorial_tete", "Appuie sur T\u00caTE pour remplir cette barre" },
                { "tutorial_epaule", "Appuie sur \u00c9PAULE pour remplir cette barre" },
                { "tutorial_stars", "Attrape les \u00e9toiles pour faire des combos!" },
                { "tutorial_go", "C'est parti!" },

                // Shop
                { "shop_buy", "ACHETER" },
                { "shop_equip", "\u00c9QUIPER" },
                { "shop_equipped", "\u00c9QUIP\u00c9" },
                { "shop_owned", "POSS\u00c9D\u00c9" },

                // Settings
                { "settings_music", "Musique" },
                { "settings_sfx", "Effets sonores" },
                { "settings_language", "Langue" },
                { "settings_haptic", "Vibrations" },
                { "settings_restore", "Restaurer les achats" },
                { "settings_credits", "Cr\u00e9dits" },
                { "settings_reset", "R\u00e9initialiser la progression" },
                { "settings_reset_confirm", "Es-tu s\u00fbr? Cette action est irr\u00e9versible." },

                // Lives
                { "lives_refill", "Recharger" },
                { "lives_timer", "Prochaine vie dans {0}" },

                // Loading tips
                { "loading_tip_1", "Appuie au dernier moment pour un score CLUTCH!" },
                { "loading_tip_2", "Les \u00e9toiles augmentent ton combo" },
                { "loading_tip_3", "Le combo x30 active le Mode Griot!" },
                { "loading_tip_4", "Chaque ville a son propre style musical" },
                { "loading_tip_5", "Les barres se vident plus vite avec le temps" }
            };

            // --- English ---
            var en = new Dictionary<string, string>
            {
                // Menu
                { "menu_play", "PLAY" },
                { "menu_world_map", "MAP" },
                { "menu_shop", "SHOP" },
                { "menu_settings", "SETTINGS" },

                // Gameplay
                { "game_score", "SCORE" },
                { "game_combo", "COMBO" },
                { "game_pause", "PAUSE" },
                { "game_resume", "RESUME" },
                { "game_restart", "RESTART" },
                { "game_menu", "MENU" },
                { "game_over", "GAME OVER!" },
                { "game_best", "BEST" },
                { "game_time", "TIME" },
                { "game_max_combo", "MAX COMBO" },

                // Results
                { "result_victory", "WELL DONE!" },
                { "result_new_record", "NEW RECORD!" },
                { "result_next", "NEXT" },
                { "result_replay", "REPLAY" },

                // Combo
                { "combo_cauris", "CAURIS RAIN!" },
                { "combo_refill", "BARS REFILLED!" },
                { "combo_slowdown", "SLOWDOWN!" },
                { "combo_fever", "FEVER MODE!" },
                { "combo_griot", "GRIOT MODE!" },

                // Tutorial
                { "tutorial_welcome", "Welcome to Mariam Jongle!" },
                { "tutorial_bars", "The bars are draining - don't let them reach zero!" },
                { "tutorial_pied", "Press FOOT to refill this bar" },
                { "tutorial_tete", "Press HEAD to refill this bar" },
                { "tutorial_epaule", "Press SHOULDER to refill this bar" },
                { "tutorial_stars", "Catch the stars to build combos!" },
                { "tutorial_go", "Let's go!" },

                // Shop
                { "shop_buy", "BUY" },
                { "shop_equip", "EQUIP" },
                { "shop_equipped", "EQUIPPED" },
                { "shop_owned", "OWNED" },

                // Settings
                { "settings_music", "Music" },
                { "settings_sfx", "Sound Effects" },
                { "settings_language", "Language" },
                { "settings_haptic", "Haptics" },
                { "settings_restore", "Restore Purchases" },
                { "settings_credits", "Credits" },
                { "settings_reset", "Reset Progress" },
                { "settings_reset_confirm", "Are you sure? This action cannot be undone." },

                // Lives
                { "lives_refill", "Refill" },
                { "lives_timer", "Next life in {0}" },

                // Loading tips
                { "loading_tip_1", "Press at the last moment for a CLUTCH score!" },
                { "loading_tip_2", "Stars increase your combo" },
                { "loading_tip_3", "Combo x30 activates Griot Mode!" },
                { "loading_tip_4", "Each city has its own music style" },
                { "loading_tip_5", "Bars drain faster over time" }
            };

            strings["fr"] = fr;
            strings["en"] = en;
        }
    }
}
