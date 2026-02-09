using UnityEngine;
using UnityEngine.SceneManagement;
using System;
using System.Collections;

namespace MariamJongle.Core
{
    /// <summary>
    /// Handles scene loading with optional loading screen support.
    /// </summary>
    public class SceneLoader : PersistentSingleton<SceneLoader>
    {
        public static event Action<float> OnLoadProgress;
        public static event Action<string> OnSceneLoaded;

        private bool isLoading;

        public static void LoadScene(string sceneName)
        {
            Debug.Log($"[SceneLoader] LoadScene('{sceneName}') - Instance={(Instance != null ? "OK" : "NULL")}");
            if (Instance != null)
            {
                Instance.LoadSceneAsync(sceneName);
            }
            else
            {
                // Fallback: direct load
                Debug.Log($"[SceneLoader] Fallback: SceneManager.LoadScene('{sceneName}')");
                SceneManager.LoadScene(sceneName);
            }
        }

        public static void LoadGameplay()
        {
            LoadScene("Gameplay");
        }

        public static void LoadMainMenu()
        {
            LoadScene("MainMenu");
        }

        public static void LoadWorldMap()
        {
            LoadScene("WorldMap");
        }

        private void LoadSceneAsync(string sceneName)
        {
            if (isLoading)
            {
                Debug.LogWarning($"[SceneLoader] Already loading, ignoring request for '{sceneName}'");
                return;
            }
            Debug.Log($"[SceneLoader] Starting async load of '{sceneName}'");
            StartCoroutine(LoadSceneCoroutine(sceneName));
        }

        private IEnumerator LoadSceneCoroutine(string sceneName)
        {
            isLoading = true;

            AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneName);
            asyncLoad.allowSceneActivation = false;

            while (asyncLoad.progress < 0.9f)
            {
                OnLoadProgress?.Invoke(asyncLoad.progress / 0.9f);
                yield return null;
            }

            OnLoadProgress?.Invoke(1f);

            // Small delay to show 100%
            yield return new WaitForSecondsRealtime(0.2f);

            asyncLoad.allowSceneActivation = true;

            yield return null;

            isLoading = false;
            OnSceneLoaded?.Invoke(sceneName);
        }
    }
}
