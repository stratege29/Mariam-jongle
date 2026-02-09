using UnityEngine;
using UnityEngine.UI;
using TMPro;
using MariamJongle.Core;

namespace MariamJongle.UI
{
    /// <summary>
    /// Loading screen: progress bar, percentage text, rotating icon, random gameplay tips.
    /// </summary>
    public class LoadingUI : MonoBehaviour
    {
        [Header("Progress")]
        [SerializeField] private Image progressBar;
        [SerializeField] private TextMeshProUGUI progressText;

        [Header("Tips")]
        [SerializeField] private TextMeshProUGUI tipText;

        [Header("Loading Icon")]
        [SerializeField] private RectTransform loadingIcon;
        [SerializeField] private float rotateSpeed = 200f;

        private readonly string[] tips =
        {
            "Appuie au dernier moment pour un score CLUTCH!",
            "Les etoiles augmentent ton combo - ne les rate pas!",
            "Enchaine les combos pour declencher le Mode Fievre!",
            "Le Mode Griot te rend invincible - vise le x30!",
            "Change de rythme avec la musique qui accelere!",
            "Chaque monde a son propre style musical!",
            "Depense tes cauris au shop pour personnaliser Mariam!",
            "Les barres se vident plus vite au fil du temps - reste concentre!",
            "Un combo x5 fait pleuvoir les cauris!",
            "Rejoue les niveaux pour obtenir 3 etoiles!"
        };

        private void OnEnable()
        {
            SceneLoader.OnLoadProgress += HandleLoadProgress;
            SceneLoader.OnSceneLoaded += HandleSceneLoaded;
        }

        private void OnDisable()
        {
            SceneLoader.OnLoadProgress -= HandleLoadProgress;
            SceneLoader.OnSceneLoaded -= HandleSceneLoaded;
        }

        private void Start()
        {
            ShowRandomTip();

            if (progressBar != null)
                progressBar.fillAmount = 0f;

            if (progressText != null)
                progressText.text = "0%";
        }

        private void Update()
        {
            if (loadingIcon != null)
                loadingIcon.Rotate(0f, 0f, -rotateSpeed * Time.unscaledDeltaTime);
        }

        private void HandleLoadProgress(float progress)
        {
            if (progressBar != null)
                progressBar.fillAmount = progress;

            if (progressText != null)
                progressText.text = $"{Mathf.RoundToInt(progress * 100)}%";
        }

        private void HandleSceneLoaded(string sceneName)
        {
            gameObject.SetActive(false);
        }

        private void ShowRandomTip()
        {
            if (tipText != null && tips.Length > 0)
                tipText.text = tips[Random.Range(0, tips.Length)];
        }
    }
}
