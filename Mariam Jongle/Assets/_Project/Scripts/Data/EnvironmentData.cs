using UnityEngine;

namespace MariamJongle.Data
{
    /// <summary>
    /// Defines a world's visual environment, weather effects, and difficulty modifier.
    /// </summary>
    [CreateAssetMenu(fileName = "Environment", menuName = "MariamJongle/Environments/Environment")]
    public class EnvironmentData : ScriptableObject
    {
        [Header("Identification")]
        public string environmentId;
        public string displayName;
        public string cityName;
        public int worldIndex;

        [Header("Visual")]
        public GameObject stagePrefab;
        public Sprite backgroundSprite;
        public Color ambientColor = Color.white;
        public Color skyColor = new Color(0.5f, 0.8f, 1f);
        public Material skyboxMaterial;
        public Color fogColor = Color.gray;
        [Range(0f, 0.1f)]
        public float fogDensity;

        [Header("Lighting")]
        [Range(0.5f, 2f)]
        public float lightIntensity = 1f;
        public Color lightColor = Color.white;
        public Vector3 lightDirection;

        [Header("Audio")]
        public AudioClip ambientLoop;
        [Range(0f, 1f)]
        public float ambientVolume = 0.3f;
        public AudioClip[] musicTracks;

        [Header("Weather")]
        public WeatherType primaryWeather;
        public WeatherType secondaryWeather;

        [Header("Wind")]
        public bool hasWind;
        [Range(-0.5f, 0.5f)]
        public float windStrengthMin;
        [Range(-0.5f, 0.5f)]
        public float windStrengthMax;
        public float windChangeInterval = 5f;

        [Header("Rain")]
        public bool hasRain;
        [Range(0f, 0.3f)]
        public float rainBarsSpeedBonus;
        public ParticleSystem rainParticlesPrefab;

        [Header("Tide")]
        public bool hasTide;
        public float tideCycleTime = 8f;
        [Range(0f, 0.3f)]
        public float tideAmplitude;

        [Header("Other Effects")]
        public bool hasNightMode;
        public bool hasHarmattan;
        [Range(0f, 1f)]
        public float harmattanVisibilityReduction;

        [Header("Difficulty")]
        [Range(0.8f, 1.5f)]
        public float difficultyModifier = 1f;
    }

    public enum WeatherType
    {
        Clear,
        Wind,
        Harmattan,
        Rain,
        Night,
        Tide,
        Fog
    }
}
