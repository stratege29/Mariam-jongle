using UnityEngine;
using UnityEngine.UI;
using TMPro;
using MariamJongle.Data;

namespace MariamJongle.UI
{
    /// <summary>
    /// Lives display: heart icons, regen timer, refill button.
    /// </summary>
    public class LivesUI : MonoBehaviour
    {
        [Header("Hearts")]
        [SerializeField] private Image[] heartIcons;
        [SerializeField] private Color fullHeartColor = Color.red;
        [SerializeField] private Color emptyHeartColor = new Color(0.3f, 0.3f, 0.3f, 0.5f);

        [Header("Timer")]
        [SerializeField] private TextMeshProUGUI timerText;

        [Header("Refill")]
        [SerializeField] private Button refillButton;

        private void Start()
        {
            if (refillButton != null)
                refillButton.onClick.AddListener(OnRefillClicked);

            Refresh();
        }

        private void Update()
        {
            RefreshTimer();
        }

        public void Refresh()
        {
            RefreshLivesDisplay();
            RefreshTimer();
        }

        private void RefreshLivesDisplay()
        {
            if (heartIcons == null) return;

            int lives = PlayerProgress.GetLives();

            for (int i = 0; i < heartIcons.Length; i++)
            {
                if (heartIcons[i] != null)
                    heartIcons[i].color = i < lives ? fullHeartColor : emptyHeartColor;
            }
        }

        private void RefreshTimer()
        {
            if (timerText == null) return;

            int minutes = PlayerProgress.GetMinutesUntilNextLife();

            if (minutes > 0)
            {
                timerText.gameObject.SetActive(true);
                timerText.text = $"{minutes} min";
            }
            else
            {
                timerText.gameObject.SetActive(false);
            }
        }

        private void OnRefillClicked()
        {
            // TODO: Connect to ad/IAP for refill
            PlayerProgress.RefillLives();
            Refresh();
        }

        private void OnDestroy()
        {
            if (refillButton != null)
                refillButton.onClick.RemoveListener(OnRefillClicked);
        }
    }
}
