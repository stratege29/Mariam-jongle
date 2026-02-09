using UnityEngine;
using MariamJongle.Core;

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

        [Header("Haptic Feedback")]
        [SerializeField] private bool hapticEnabled = true;
        [SerializeField] private float hapticCooldown = 0.05f;

        private float lastHapticTime;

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
            #endif
        }

        // Called by UI Buttons (OnClick)
        public void OnPiedButtonPressed() => TriggerButton("pied");
        public void OnTeteButtonPressed() => TriggerButton("tete");
        public void OnEpauleButtonPressed() => TriggerButton("epaule");
        public void OnBonusButtonPressed() => TriggerButton("bonus");

        private void TriggerButton(string member)
        {
            GameEvents.FireButtonPressed(member);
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
