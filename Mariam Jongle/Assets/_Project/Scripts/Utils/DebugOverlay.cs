#if UNITY_EDITOR || DEVELOPMENT_BUILD
using UnityEngine;
using MariamJongle.Core;
using MariamJongle.Gameplay;
using MariamJongle.Data;

namespace MariamJongle.Utils
{
    public class DebugOverlay : MonoBehaviour
    {
        [SerializeField] private KeyCode toggleKey = KeyCode.BackQuote;

        private bool showOverlay;
        private float deltaTime;

        private GUIStyle boxStyle;
        private GUIStyle labelStyle;
        private GUIStyle buttonStyle;
        private bool stylesInitialized;

        private void Update()
        {
            deltaTime += (Time.unscaledDeltaTime - deltaTime) * 0.1f;

            if (UnityEngine.Input.GetKeyDown(toggleKey))
            {
                showOverlay = !showOverlay;
            }

            // Three-finger tap to toggle on mobile
            if (UnityEngine.Input.touchCount >= 3)
            {
                bool allBegan = true;
                for (int i = 0; i < UnityEngine.Input.touchCount; i++)
                {
                    if (UnityEngine.Input.GetTouch(i).phase != TouchPhase.Began)
                    {
                        allBegan = false;
                        break;
                    }
                }
                if (allBegan)
                    showOverlay = !showOverlay;
            }
        }

        private void InitStyles()
        {
            if (stylesInitialized) return;

            boxStyle = new GUIStyle(GUI.skin.box)
            {
                fontSize = 14
            };

            labelStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 14,
                fontStyle = FontStyle.Bold
            };
            labelStyle.normal.textColor = Color.white;

            buttonStyle = new GUIStyle(GUI.skin.button)
            {
                fontSize = 12
            };

            stylesInitialized = true;
        }

        private void OnGUI()
        {
            if (!showOverlay) return;

            InitStyles();

            float fps = 1f / deltaTime;
            float x = 10f;
            float y = 10f;
            float w = 260f;
            float lineH = 22f;

            // Background box
            GUI.Box(new Rect(x, y, w, 230f), "Debug Overlay", boxStyle);
            y += 24f;

            // FPS
            Color fpsColor = fps >= 55f ? Color.green : fps >= 30f ? Color.yellow : Color.red;
            GUI.color = fpsColor;
            GUI.Label(new Rect(x + 8, y, w, lineH), $"FPS: {fps:F1}", labelStyle);
            GUI.color = Color.white;
            y += lineH;

            // Game State
            string state = GameManager.Instance != null ? GameManager.Instance.CurrentState.ToString() : "N/A";
            GUI.Label(new Rect(x + 8, y, w, lineH), $"State: {state}", labelStyle);
            y += lineH;

            // Speed
            float speed = GameManager.Instance != null ? GameManager.Instance.CurrentSpeedMultiplier : 0f;
            GUI.Label(new Rect(x + 8, y, w, lineH), $"Speed: {speed:F2}x", labelStyle);
            y += lineH;

            // Combo
            int combo = ComboSystem.Instance != null ? ComboSystem.Instance.CurrentCombo : 0;
            GUI.Label(new Rect(x + 8, y, w, lineH), $"Combo: {combo}", labelStyle);
            y += lineH;

            // Score
            int score = ScoreSystem.Instance != null ? ScoreSystem.Instance.CurrentScore : 0;
            GUI.Label(new Rect(x + 8, y, w, lineH), $"Score: {score}", labelStyle);
            y += lineH;

            // Game Time
            float gameTime = GameManager.Instance != null ? GameManager.Instance.GameTime : 0f;
            GUI.Label(new Rect(x + 8, y, w, lineH), $"Time: {gameTime:F1}s", labelStyle);
            y += lineH;

            // Griot / Fever
            bool griot = GameManager.Instance != null && GameManager.Instance.IsGriotMode;
            bool fever = GameManager.Instance != null && GameManager.Instance.IsFeverMode;
            GUI.Label(new Rect(x + 8, y, w, lineH), $"Griot: {griot}  Fever: {fever}", labelStyle);
            y += lineH + 4f;

            // --- Buttons ---
            float btnW = 120f;
            float btnH = 28f;
            float btnX = x + 8f;
            float btnY = y;

            if (GUI.Button(new Rect(btnX, btnY, btnW, btnH), "+1000 Cauris", buttonStyle))
            {
                PlayerProgress.AddCauris(1000);
                Debug.Log("[DebugOverlay] Added 1000 cauris.");
            }

            if (GUI.Button(new Rect(btnX + btnW + 4, btnY, btnW, btnH), "+5 Lives", buttonStyle))
            {
                PlayerProgress.RefillLives();
                Debug.Log("[DebugOverlay] Lives refilled.");
            }

            btnY += btnH + 4;

            if (GUI.Button(new Rect(btnX, btnY, btnW, btnH), "Game Over", buttonStyle))
            {
                if (GameManager.Instance != null)
                {
                    GameManager.Instance.SetGriotMode(false);
                    GameManager.Instance.TriggerGameOver();
                }
            }

            if (GUI.Button(new Rect(btnX + btnW + 4, btnY, btnW, btnH), "Toggle Invincible", buttonStyle))
            {
                if (GameManager.Instance != null)
                    GameManager.Instance.SetGriotMode(!GameManager.Instance.IsGriotMode);
            }

            btnY += btnH + 4;

            // Combo buttons row
            float smallBtnW = 48f;
            int[] comboTargets = { 5, 10, 15, 20, 30 };
            for (int i = 0; i < comboTargets.Length; i++)
            {
                if (GUI.Button(new Rect(btnX + i * (smallBtnW + 2), btnY, smallBtnW, btnH), $"x{comboTargets[i]}", buttonStyle))
                {
                    if (ComboSystem.Instance != null)
                    {
                        int current = ComboSystem.Instance.CurrentCombo;
                        int toAdd = comboTargets[i] - current;
                        for (int j = 0; j < toAdd; j++)
                        {
                            ComboSystem.Instance.AddCombo();
                        }
                    }
                }
            }

            btnY += btnH + 4;

            if (GUI.Button(new Rect(btnX, btnY, btnW * 2 + 4, btnH), "Reset Progress", buttonStyle))
            {
                PlayerProgress.ResetAll();
                Debug.Log("[DebugOverlay] Progress reset.");
            }
        }
    }
}
#endif
