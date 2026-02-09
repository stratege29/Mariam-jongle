namespace MariamJongle.Utils
{
    /// <summary>
    /// Game-wide constants: scene names, member names, tags.
    /// </summary>
    public static class Constants
    {
        // --- Scene Names ---
        public const string SCENE_PRELOAD = "_Preload";
        public const string SCENE_MAIN_MENU = "MainMenu";
        public const string SCENE_WORLD_MAP = "WorldMap";
        public const string SCENE_GAMEPLAY = "Gameplay";
        public const string SCENE_LOADING = "Loading";

        // --- Member Names ---
        public const string MEMBER_PIED = "pied";
        public const string MEMBER_TETE = "tete";
        public const string MEMBER_EPAULE = "epaule";
        public const string MEMBER_BONUS = "bonus";

        // --- Tags ---
        public const string TAG_BALL = "Ball";
        public const string TAG_GROUND = "Ground";
        public const string TAG_MARIAM = "Mariam";

        // --- Layers ---
        public const string LAYER_UI = "UI";
        public const string LAYER_GAMEPLAY = "Gameplay";

        // --- Animation Parameters ---
        public const string ANIM_HIT_PIED = "HitPied";
        public const string ANIM_HIT_TETE = "HitTete";
        public const string ANIM_HIT_EPAULE = "HitEpaule";
        public const string ANIM_FAIL = "Fail";
        public const string ANIM_CELEBRATE = "Celebrate";
        public const string ANIM_IS_PLAYING = "IsPlaying";

        // --- PlayerPrefs Keys ---
        public const string PREF_HIGH_SCORE = "HighScore";
        public const string PREF_CAURIS = "Cauris";
        public const string PREF_LIVES = "Lives";
        public const string PREF_MUSIC_VOLUME = "MusicVolume";
        public const string PREF_SFX_VOLUME = "SFXVolume";
        public const string PREF_CURRENT_LEVEL = "CurrentLevel";
        public const string PREF_NO_ADS = "NoAds";

        // --- World Data ---
        public const int WORLDS_COUNT = 6;
        public const int LEVELS_PER_WORLD = 16;
        public const int STARS_PER_LEVEL = 3;
    }
}
