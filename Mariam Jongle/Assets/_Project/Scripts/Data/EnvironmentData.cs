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

        /// <summary>
        /// Returns sky/ambient/light settings for a given time of day.
        /// </summary>
        public static TimeOfDaySettings GetTimeOfDaySettings(TimeOfDay tod)
        {
            return tod switch
            {
                TimeOfDay.Morning => new TimeOfDaySettings
                {
                    skyColor = new Color(0.55f, 0.8f, 1f),
                    ambientColor = new Color(0.9f, 0.85f, 0.75f),
                    lightIntensity = 1.0f,
                    lightColor = new Color(1f, 0.95f, 0.85f),
                    fogDensity = 0f,
                    fogColor = Color.white
                },
                TimeOfDay.Afternoon => new TimeOfDaySettings
                {
                    skyColor = new Color(0.95f, 0.65f, 0.3f),
                    ambientColor = new Color(1f, 0.8f, 0.5f),
                    lightIntensity = 1.2f,
                    lightColor = new Color(1f, 0.85f, 0.6f),
                    fogDensity = 0.01f,
                    fogColor = new Color(1f, 0.9f, 0.7f)
                },
                TimeOfDay.Sunset => new TimeOfDaySettings
                {
                    skyColor = new Color(0.6f, 0.2f, 0.4f),
                    ambientColor = new Color(0.8f, 0.4f, 0.35f),
                    lightIntensity = 0.8f,
                    lightColor = new Color(1f, 0.5f, 0.3f),
                    fogDensity = 0.02f,
                    fogColor = new Color(0.6f, 0.3f, 0.3f)
                },
                TimeOfDay.Night => new TimeOfDaySettings
                {
                    skyColor = new Color(0.05f, 0.05f, 0.15f),
                    ambientColor = new Color(0.15f, 0.15f, 0.3f),
                    lightIntensity = 0.5f,
                    lightColor = new Color(0.4f, 0.4f, 0.7f),
                    fogDensity = 0.03f,
                    fogColor = new Color(0.1f, 0.1f, 0.2f)
                },
                TimeOfDay.Storm => new TimeOfDaySettings
                {
                    skyColor = new Color(0.08f, 0.08f, 0.12f),
                    ambientColor = new Color(0.2f, 0.2f, 0.25f),
                    lightIntensity = 0.4f,
                    lightColor = new Color(0.5f, 0.5f, 0.6f),
                    fogDensity = 0.05f,
                    fogColor = new Color(0.15f, 0.15f, 0.2f)
                },
                _ => new TimeOfDaySettings
                {
                    skyColor = Color.cyan,
                    ambientColor = Color.white,
                    lightIntensity = 1f,
                    lightColor = Color.white,
                    fogDensity = 0f,
                    fogColor = Color.white
                }
            };
        }
    }

    [System.Serializable]
    public struct TimeOfDaySettings
    {
        public Color skyColor;
        public Color ambientColor;
        public float lightIntensity;
        public Color lightColor;
        public float fogDensity;
        public Color fogColor;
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
