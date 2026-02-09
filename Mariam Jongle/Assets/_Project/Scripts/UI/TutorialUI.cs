using UnityEngine;
using TMPro;
using UnityEngine.UI;
using MariamJongle.Core;

namespace MariamJongle.UI
{
    public class TutorialUI : MonoBehaviour
    {
        [Header("Overlay")]
        [SerializeField] private GameObject overlayPanel;
        [SerializeField] private TextMeshProUGUI instructionText;
        [SerializeField] private TextMeshProUGUI stepCounterText;

        [Header("Visuals")]
        [SerializeField] private Image highlightMask;
        [SerializeField] private RectTransform handPointer;

        [Header("Buttons")]
        [SerializeField] private Button nextButton;
        [SerializeField] private Button skipButton;

        [Header("Highlight Targets")]
        [SerializeField] private RectTransform[] highlightTargets;

        [Header("Hand Animation")]
        [SerializeField] private float handBobSpeed = 3f;
        [SerializeField] private float handBobAmount = 10f;

        private Vector3 handBasePosition;
        private const int TOTAL_STEPS = 7;

        private void Start()
        {
            if (nextButton != null)
                nextButton.onClick.AddListener(OnNextClicked);

            if (skipButton != null)
                skipButton.onClick.AddListener(OnSkipClicked);

            if (overlayPanel != null)
                overlayPanel.SetActive(false);

            if (handPointer != null)
                handBasePosition = handPointer.localPosition;
        }

        private void OnEnable()
        {
            GameEvents.OnTutorialStepChanged += HandleStepChanged;
            GameEvents.OnTutorialComplete += HandleTutorialComplete;
            GameEvents.OnTutorialStart += HandleTutorialStart;
        }

        private void OnDisable()
        {
            GameEvents.OnTutorialStepChanged -= HandleStepChanged;
            GameEvents.OnTutorialComplete -= HandleTutorialComplete;
            GameEvents.OnTutorialStart -= HandleTutorialStart;
        }

        private void Update()
        {
            if (handPointer != null && handPointer.gameObject.activeSelf)
            {
                float offset = Mathf.Sin(Time.unscaledTime * handBobSpeed) * handBobAmount;
                handPointer.localPosition = handBasePosition + Vector3.up * offset;
            }
        }

        private void HandleTutorialStart()
        {
            if (overlayPanel != null)
                overlayPanel.SetActive(true);
        }

        private void HandleStepChanged(int step)
        {
            TutorialStep tutorialStep = (TutorialStep)step;
            int stepNumber = Mathf.Min(step + 1, TOTAL_STEPS);
            if (stepCounterText != null)
                stepCounterText.text = $"{stepNumber}/{TOTAL_STEPS}";

            if (instructionText != null)
                instructionText.text = GetStepText(tutorialStep);

            UpdateHighlight(step);
            UpdateHandPointer(tutorialStep);
            UpdateNextButton(tutorialStep);
        }

        private string GetStepText(TutorialStep step)
        {
            return step switch
            {
                TutorialStep.Welcome => "Bienvenue dans Mariam Jongle !\nTouche l'ecran pour continuer.",
                TutorialStep.ExplainBars => "Voici les barres d'energie.\nQuand une barre se vide, c'est perdu !",
                TutorialStep.TeachPied => "Appuie sur le bouton PIED\npour jongler avec le pied !",
                TutorialStep.TeachTete => "Maintenant appuie sur TETE\npour un coup de tete !",
                TutorialStep.TeachEpaule => "Super ! Appuie sur EPAULE\npour jongler avec l'epaule !",
                TutorialStep.ExplainStars => "Collecte les etoiles pour\naugmenter ton combo !",
                TutorialStep.FreePractice => "A toi de jouer !\nEntraine-toi librement.",
                TutorialStep.Complete => "Bravo ! Tu es pret(e) !",
                _ => ""
            };
        }

        private void UpdateHighlight(int step)
        {
            if (highlightTargets == null) return;

            for (int i = 0; i < highlightTargets.Length; i++)
            {
                if (highlightTargets[i] != null)
                    highlightTargets[i].gameObject.SetActive(i == step);
            }
        }

        private void UpdateHandPointer(TutorialStep step)
        {
            if (handPointer == null) return;

            bool showHand = step == TutorialStep.TeachPied ||
                            step == TutorialStep.TeachTete ||
                            step == TutorialStep.TeachEpaule;

            handPointer.gameObject.SetActive(showHand);

            if (showHand)
                handBasePosition = handPointer.localPosition;
        }

        private void UpdateNextButton(TutorialStep step)
        {
            if (nextButton == null) return;

            bool showNext = step == TutorialStep.Welcome ||
                            step == TutorialStep.ExplainBars ||
                            step == TutorialStep.ExplainStars;

            nextButton.gameObject.SetActive(showNext);
        }

        private void OnNextClicked()
        {
            if (TutorialManager.Instance != null)
                TutorialManager.Instance.AdvanceStep();
        }

        private void OnSkipClicked()
        {
            if (TutorialManager.Instance != null)
                TutorialManager.Instance.SkipTutorial();
        }

        private void HandleTutorialComplete()
        {
            if (overlayPanel != null)
                overlayPanel.SetActive(false);
        }

        private void OnDestroy()
        {
            if (nextButton != null)
                nextButton.onClick.RemoveListener(OnNextClicked);

            if (skipButton != null)
                skipButton.onClick.RemoveListener(OnSkipClicked);
        }
    }
}
