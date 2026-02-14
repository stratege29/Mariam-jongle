using UnityEngine;
using System.Collections.Generic;
using MariamJongle.Core;

namespace MariamJongle.Audio
{
    /// <summary>
    /// Central audio manager. Handles music playback, SFX, and adaptive BPM transitions.
    /// Persists across scenes via PersistentSingleton.
    /// </summary>
    public class AudioManager : PersistentSingleton<AudioManager>
    {
        [Header("Audio Sources")]
        [SerializeField] private AudioSource musicSource;
        [SerializeField] private int sfxPoolSize = 8;

        [Header("Music Tracks")]
        [SerializeField] private AudioClip menuMusic;
        [SerializeField] private AudioClip gameplayMusic90;
        [SerializeField] private AudioClip gameplayMusic120;
        [SerializeField] private AudioClip gameplayMusic150;
        [SerializeField] private AudioClip gameOverSting;
        [SerializeField] private AudioClip victorySting;

        [Header("SFX Clips")]
        [SerializeField] private AudioClip hitPied;
        [SerializeField] private AudioClip hitTete;
        [SerializeField] private AudioClip hitEpaule;
        [SerializeField] private AudioClip starCollect;
        [SerializeField] private AudioClip starMiss;
        [SerializeField] private AudioClip combo5;
        [SerializeField] private AudioClip combo10;
        [SerializeField] private AudioClip comboBreak;
        [SerializeField] private AudioClip gameOver;
        [SerializeField] private AudioClip uiClick;

        [Header("Volume")]
        [SerializeField] [Range(0f, 1f)] private float musicVolume = 0.7f;
        [SerializeField] [Range(0f, 1f)] private float sfxVolume = 1f;

        [Header("Music Transition")]
        [SerializeField] private float crossfadeDuration = 1f;

        // SFX pool
        private AudioSource[] sfxSources;
        private int currentSfxIndex;

        // SFX lookup
        private Dictionary<string, AudioClip> sfxDictionary;

        // Current music track name for dedup
        private string currentMusicTrack;

        protected override void Awake()
        {
            base.Awake();
            if (Instance != this) return;

            EnsureMusicSource();
            InitializeSFXPool();
            InitializeSFXDictionary();
            LoadVolumeSettings();
        }

        /// <summary>
        /// Auto-find or create musicSource if not assigned in Inspector.
        /// </summary>
        private void EnsureMusicSource()
        {
            if (musicSource != null) return;

            musicSource = GetComponent<AudioSource>();
            if (musicSource == null)
            {
                musicSource = gameObject.AddComponent<AudioSource>();
            }
            musicSource.playOnAwake = false;
            musicSource.loop = true;
            musicSource.volume = musicVolume;
        }

        private void OnEnable()
        {
            GameEvents.OnButtonPressed += HandleButtonPressed;
            GameEvents.OnGameStateChanged += HandleGameStateChanged;
            GameEvents.OnMusicBPMChanged += HandleMusicBPMChanged;
            GameEvents.OnStarCollected += HandleStarCollected;
            GameEvents.OnStarMissed += HandleStarMissed;
            GameEvents.OnComboMilestone += HandleComboMilestone;
            GameEvents.OnComboLost += HandleComboLost;
        }

        private void OnDisable()
        {
            GameEvents.OnButtonPressed -= HandleButtonPressed;
            GameEvents.OnGameStateChanged -= HandleGameStateChanged;
            GameEvents.OnMusicBPMChanged -= HandleMusicBPMChanged;
            GameEvents.OnStarCollected -= HandleStarCollected;
            GameEvents.OnStarMissed -= HandleStarMissed;
            GameEvents.OnComboMilestone -= HandleComboMilestone;
            GameEvents.OnComboLost -= HandleComboLost;
        }

        // --- Initialization ---

        private void InitializeSFXPool()
        {
            sfxSources = new AudioSource[sfxPoolSize];
            for (int i = 0; i < sfxPoolSize; i++)
            {
                GameObject sfxObj = new GameObject($"SFX_{i}");
                sfxObj.transform.SetParent(transform);
                sfxSources[i] = sfxObj.AddComponent<AudioSource>();
                sfxSources[i].playOnAwake = false;
            }
        }

        private void InitializeSFXDictionary()
        {
            sfxDictionary = new Dictionary<string, AudioClip>
            {
                { "Hit_Pied", hitPied },
                { "Hit_Tete", hitTete },
                { "Hit_Epaule", hitEpaule },
                { "Star_Collect", starCollect },
                { "Star_Miss", starMiss },
                { "Combo_5", combo5 },
                { "Combo_10", combo10 },
                { "Combo_Break", comboBreak },
                { "GameOver", gameOver },
                { "UI_Click", uiClick }
            };
        }

        // --- Event Handlers ---

        private void HandleButtonPressed(string member)
        {
            string sfxName = member switch
            {
                "pied" => "Hit_Pied",
                "tete" => "Hit_Tete",
                "epaule" => "Hit_Epaule",
                _ => null
            };

            if (sfxName != null)
                PlaySFX(sfxName);
        }

        private void HandleGameStateChanged(GameState state)
        {
            switch (state)
            {
                case GameState.Menu:
                    PlayMusic(menuMusic, "Menu");
                    break;
                case GameState.Playing:
                    PlayMusic(gameplayMusic90, "Gameplay_90BPM");
                    break;
                case GameState.GameOver:
                    StopMusic();
                    PlaySFX("GameOver");
                    break;
                case GameState.Paused:
                    if (musicSource != null)
                        musicSource.Pause();
                    break;
            }
        }

        private void HandleMusicBPMChanged(string trackName)
        {
            if (trackName == currentMusicTrack) return;

            AudioClip clip = trackName switch
            {
                "Gameplay_90BPM" => gameplayMusic90,
                "Gameplay_120BPM" => gameplayMusic120,
                "Gameplay_150BPM" => gameplayMusic150,
                _ => null
            };

            if (clip != null)
                PlayMusic(clip, trackName);
        }

        private void HandleStarCollected(string member) => PlaySFX("Star_Collect");
        private void HandleStarMissed(string member) => PlaySFX("Star_Miss");
        private void HandleComboLost() => PlaySFX("Combo_Break");

        private void HandleComboMilestone(int threshold)
        {
            if (threshold == 5) PlaySFX("Combo_5");
            else if (threshold >= 10) PlaySFX("Combo_10");
        }

        /// <summary>
        /// Rebuilds musicSource + SFX dictionary after clips are assigned at runtime (e.g. by RuntimeAudioLoader).
        /// Call this after setting clip fields via reflection.
        /// </summary>
        public void ReinitializeAudio()
        {
            EnsureMusicSource();
            InitializeSFXDictionary();
        }

        // --- Music ---

        public void PlayMusic(AudioClip clip, string trackName = "")
        {
            if (musicSource == null || clip == null) return;
            if (musicSource.clip == clip && musicSource.isPlaying) return;

            currentMusicTrack = trackName;
            musicSource.clip = clip;
            musicSource.loop = true;
            musicSource.volume = musicVolume;
            musicSource.Play();
        }

        public void StopMusic()
        {
            if (musicSource != null)
            {
                musicSource.Stop();
                currentMusicTrack = "";
            }
        }

        public void ResumeMusic()
        {
            if (musicSource != null && !musicSource.isPlaying)
                musicSource.UnPause();
        }

        // --- SFX ---

        public void PlaySFX(string name)
        {
            if (sfxDictionary == null) return;
            if (!sfxDictionary.TryGetValue(name, out AudioClip clip)) return;
            if (clip == null) return;

            PlaySFX(clip);
        }

        public void PlaySFX(AudioClip clip)
        {
            if (clip == null || sfxSources == null || sfxSources.Length == 0) return;

            AudioSource source = sfxSources[currentSfxIndex];
            source.clip = clip;
            source.volume = sfxVolume;
            source.Play();

            currentSfxIndex = (currentSfxIndex + 1) % sfxSources.Length;
        }

        public void PlayUIClick()
        {
            PlaySFX("UI_Click");
        }

        // --- Volume ---

        public void SetMusicVolume(float volume)
        {
            musicVolume = Mathf.Clamp01(volume);
            if (musicSource != null) musicSource.volume = musicVolume;
            PlayerPrefs.SetFloat("MusicVolume", musicVolume);
        }

        public void SetSFXVolume(float volume)
        {
            sfxVolume = Mathf.Clamp01(volume);
            PlayerPrefs.SetFloat("SFXVolume", sfxVolume);
        }

        private void LoadVolumeSettings()
        {
            musicVolume = PlayerPrefs.GetFloat("MusicVolume", 0.7f);
            sfxVolume = PlayerPrefs.GetFloat("SFXVolume", 1f);

            if (musicSource != null) musicSource.volume = musicVolume;
        }

        public float MusicVolume => musicVolume;
        public float SFXVolume => sfxVolume;
    }
}
