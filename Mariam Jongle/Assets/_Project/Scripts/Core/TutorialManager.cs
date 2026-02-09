using UnityEngine;
using System.Collections;
using MariamJongle.Data;

namespace MariamJongle.Core
{
    public enum TutorialStep
    {
        Welcome,
        ExplainBars,
        TeachPied,
        TeachTete,
        TeachEpaule,
        ExplainStars,
        FreePractice,
        Complete
    }

    public class TutorialManager : Singleton<TutorialManager>
    {
        [SerializeField] private float stepDelay = 0.5f;
        [SerializeField] private float freePracticeDuration = 10f;

        private TutorialStep currentStep;
        private bool isTutorialActive;
        private bool tutorialCompleted;
        private Coroutine tutorialCoroutine;
        private bool waitingForButton;
        private string expectedButton;

        public TutorialStep CurrentStep => currentStep;
        public bool IsTutorialActive => isTutorialActive;

        private void Start()
        {
            tutorialCompleted = PlayerPrefs.GetInt("TutorialCompleted", 0) == 1;
        }

        private void OnEnable()
        {
            GameEvents.OnButtonPressed += HandleButtonPressed;
        }

        private void OnDisable()
        {
            GameEvents.OnButtonPressed -= HandleButtonPressed;
        }

        public void StartTutorial()
        {
            if (tutorialCompleted) return;

            isTutorialActive = true;

            if (GameManager.Instance != null)
            {
                GameManager.Instance.SetState(GameState.Tutorial);
            }

            GameEvents.FireTutorialStart();

            if (tutorialCoroutine != null)
                StopCoroutine(tutorialCoroutine);

            tutorialCoroutine = StartCoroutine(RunTutorial());
        }

        private IEnumerator RunTutorial()
        {
            // Welcome
            currentStep = TutorialStep.Welcome;
            GameEvents.FireTutorialStepChanged((int)currentStep);
            yield return WaitForTap();
            yield return new WaitForSecondsRealtime(stepDelay);

            // Explain Bars
            currentStep = TutorialStep.ExplainBars;
            GameEvents.FireTutorialStepChanged((int)currentStep);
            yield return WaitForTap();
            yield return new WaitForSecondsRealtime(stepDelay);

            // Teach Pied
            currentStep = TutorialStep.TeachPied;
            GameEvents.FireTutorialStepChanged((int)currentStep);
            yield return WaitForButtonPress("pied");
            yield return new WaitForSecondsRealtime(stepDelay);

            // Teach Tete
            currentStep = TutorialStep.TeachTete;
            GameEvents.FireTutorialStepChanged((int)currentStep);
            yield return WaitForButtonPress("tete");
            yield return new WaitForSecondsRealtime(stepDelay);

            // Teach Epaule
            currentStep = TutorialStep.TeachEpaule;
            GameEvents.FireTutorialStepChanged((int)currentStep);
            yield return WaitForButtonPress("epaule");
            yield return new WaitForSecondsRealtime(stepDelay);

            // Explain Stars
            currentStep = TutorialStep.ExplainStars;
            GameEvents.FireTutorialStepChanged((int)currentStep);
            yield return WaitForTap();
            yield return new WaitForSecondsRealtime(stepDelay);

            // Free Practice
            currentStep = TutorialStep.FreePractice;
            GameEvents.FireTutorialStepChanged((int)currentStep);
            yield return new WaitForSecondsRealtime(freePracticeDuration);

            // Complete
            CompleteTutorial();
        }

        private IEnumerator WaitForTap()
        {
            waitingForButton = true;
            expectedButton = null;
            yield return new WaitUntil(() => !waitingForButton);
        }

        private IEnumerator WaitForButtonPress(string member)
        {
            waitingForButton = true;
            expectedButton = member;
            yield return new WaitUntil(() => !waitingForButton);
        }

        private void HandleButtonPressed(string member)
        {
            if (!isTutorialActive || !waitingForButton) return;

            if (expectedButton == null || expectedButton == member)
            {
                waitingForButton = false;
            }
        }

        public void AdvanceStep()
        {
            if (!isTutorialActive || !waitingForButton) return;
            waitingForButton = false;
        }

        public void SkipTutorial()
        {
            if (tutorialCoroutine != null)
            {
                StopCoroutine(tutorialCoroutine);
                tutorialCoroutine = null;
            }

            CompleteTutorial();
        }

        public bool IsTutorialCompleted()
        {
            return tutorialCompleted;
        }

        private void CompleteTutorial()
        {
            currentStep = TutorialStep.Complete;
            isTutorialActive = false;
            tutorialCompleted = true;
            tutorialCoroutine = null;

            PlayerPrefs.SetInt("TutorialCompleted", 1);
            PlayerPrefs.Save();

            GameEvents.FireTutorialStepChanged((int)TutorialStep.Complete);
            GameEvents.FireTutorialComplete();

            if (GameManager.Instance != null)
            {
                GameManager.Instance.SetState(GameState.Playing);
            }
        }
    }
}
