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

        [Header("Lighting")]
        [Range(0.5f, 2f)]
        public float lightIntensity = 1f;
        public Color lightColor = Color.white;

        [Header("Audio")]
        public AudioClip ambientLoop;
        [Range(0f, 1f)]
        public float ambientVolume = 0.3f;
        public AudioClip[] musicTracks;

        [Header("Weather Effects")]
        public bool hasWind = false;
        public bool hasRain = false;
        public bool hasTide = false;

        [Header("Difficulty")]
        [Range(0.8f, 1.5f)]
        public float difficultyModifier = 1f;
    }
}
