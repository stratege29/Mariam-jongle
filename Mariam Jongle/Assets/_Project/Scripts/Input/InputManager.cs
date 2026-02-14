using UnityEngine;
using MariamJongle.Core;
using MariamJongle.Gameplay;

namespace MariamJongle.Input
{
    /// <summary>
    /// Handles all input: keyboard (Editor testing) and UI button callbacks.
    /// Fires events via GameEvents for decoupled communication.
    /// </summary>
    public class InputManager : Singleton<InputManager>
    {
        [Header("Keyboard Mapping (Editor Testing)")]
        [SerializeField] private KeyCode piedKey = KeyCode.A;
        [SerializeField] private KeyCode teteKey = KeyCode.S;
        [SerializeField] private KeyCode epauleKey = KeyCode.D;
        [SerializeField] private KeyCode bonusKey = KeyCode.Space;
        [SerializeField] private KeyCode djembeKey = KeyCode.F;

        [Header("Haptic Feedback")]
        [SerializeField] private bool hapticEnabled = true;
        [SerializeField] private float hapticCooldown = 0.05f;

        private float lastHapticTime;

        private void OnEnable()
        {
            GameEvents.OnButtonPressed += HandleButtonAccepted;
        }

        private void OnDisable()
        {
            GameEvents.OnButtonPressed -= HandleButtonAccepted;
        }

        private void HandleButtonAccepted(string member)
        {
            TriggerHaptic();
        }

        private void Update()
        {
            if (GameManager.Instance == null) return;
            if (GameManager.Instance.CurrentState != GameState.Playing) return;

            #if UNITY_EDITOR || UNITY_STANDALONE
            if (UnityEngine.Input.GetKeyDown(piedKey))
                TriggerButton("pied");
            if (UnityEngine.Input.GetKeyDown(teteKey))
                TriggerButton("tete");
            if (UnityEngine.Input.GetKeyDown(epauleKey))
                TriggerButton("epaule");
            if (UnityEngine.Input.GetKeyDown(bonusKey))
                TriggerButton("bonus");
            if (UnityEngine.Input.GetKeyDown(djembeKey))
                TriggerDjembe();
            #endif
        }

        // Called by UI Buttons (OnClick)
        public void OnPiedButtonPressed() => TriggerButton("pied");
        public void OnTeteButtonPressed() => TriggerButton("tete");
        public void OnEpauleButtonPressed() => TriggerButton("epaule");
        public void OnBonusButtonPressed() => TriggerButton("bonus");
        public void OnDjembeButtonPressed() => TriggerDjembe();

        private void TriggerButton(string member)
        {
            // If FatigueSystem exists, it gates the input and fires FireButtonPressed if allowed.
            // If not in scene, fall back to direct FireButtonPressed for backwards compatibility.
            if (FatigueSystem.Instance != null)
            {
                GameEvents.FireButtonAttempted(member);
            }
            else
            {
                GameEvents.FireButtonPressed(member);
                TriggerHaptic();
            }
        }

        private void TriggerDjembe()
        {
            // Djembe bypasses FatigueSystem — it's not a member button.
            // GrooveSystem handles its own penalties (off-beat = -5%).
            if (GrooveSystem.Instance != null)
            {
                GrooveSystem.Instance.HandleDjembeTap();
            }
            TriggerHaptic();
        }

        private void TriggerHaptic()
        {
            if (!hapticEnabled) return;
            if (Time.time - lastHapticTime < hapticCooldown) return;

            lastHapticTime = Time.time;

            #if UNITY_ANDROID
            TriggerAndroidHaptic();
            #elif UNITY_IOS
            TriggerIOSHaptic();
            #endif
        }

        #if UNITY_ANDROID
        private void TriggerAndroidHaptic()
        {
            try
            {
                using var unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
                using var currentActivity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity");
                using var vibrator = currentActivity.Call<AndroidJavaObject>("getSystemService", "vibrator");

                if (vibrator != null)
                {
                    // Short 15ms vibration for button feedback
                    vibrator.Call("vibrate", 15L);
                }
            }
            catch (System.Exception)
            {
                // Silently fail if vibration not available
            }
        }
        #endif

        #if UNITY_IOS
        private void TriggerIOSHaptic()
        {
            // Uses Unity's built-in iOS haptic (light impact)
            Handheld.Vibrate();
        }
        #endif
    }
}
