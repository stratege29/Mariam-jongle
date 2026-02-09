using UnityEngine;
using MariamJongle.Core;

namespace MariamJongle.Gameplay
{
    /// <summary>
    /// Controls Mariam's animations in response to button presses.
    /// Provides hit point transforms where the ball should bounce.
    /// </summary>
    public class MariamController : MonoBehaviour
    {
        [Header("Components")]
        [SerializeField] private Animator animator;

        [Header("Hit Points - Positions where ball bounces")]
        [SerializeField] private Transform piedHitPoint;   // (0.3, 0.2, 0.3)
        [SerializeField] private Transform teteHitPoint;   // (0, 1.7, 0.2)
        [SerializeField] private Transform epauleHitPoint; // (0.5, 1.3, 0.1)

        // Animator parameter hashes (cached for performance)
        private static readonly int HitPiedHash = Animator.StringToHash("HitPied");
        private static readonly int HitTeteHash = Animator.StringToHash("HitTete");
        private static readonly int HitEpauleHash = Animator.StringToHash("HitEpaule");
        private static readonly int FailHash = Animator.StringToHash("Fail");
        private static readonly int CelebrateHash = Animator.StringToHash("Celebrate");
        private static readonly int IsPlayingHash = Animator.StringToHash("IsPlaying");

        // Public accessors
        public Transform PiedHitPoint => piedHitPoint;
        public Transform TeteHitPoint => teteHitPoint;
        public Transform EpauleHitPoint => epauleHitPoint;

        private bool HasController => animator != null && animator.runtimeAnimatorController != null;

        private void OnEnable()
        {
            GameEvents.OnButtonPressed += HandleButtonPressed;
        }

        private void OnDisable()
        {
            GameEvents.OnButtonPressed -= HandleButtonPressed;
        }

        public void ResetState()
        {
            if (HasController)
            {
                animator.SetBool(IsPlayingHash, true);
                animator.ResetTrigger(FailHash);
                animator.ResetTrigger(CelebrateHash);
                animator.ResetTrigger(HitPiedHash);
                animator.ResetTrigger(HitTeteHash);
                animator.ResetTrigger(HitEpauleHash);
            }
        }

        private void HandleButtonPressed(string member)
        {
            if (GameManager.Instance == null) return;
            if (GameManager.Instance.CurrentState != GameState.Playing) return;

            switch (member)
            {
                case "pied":
                    PlayHitPied();
                    break;
                case "tete":
                    PlayHitTete();
                    break;
                case "epaule":
                    PlayHitEpaule();
                    break;
            }
        }

        public void PlayHitPied()
        {
            if (HasController) animator.SetTrigger(HitPiedHash);
            GameEvents.FireMemberHit("pied", piedHitPoint);
        }

        public void PlayHitTete()
        {
            if (HasController) animator.SetTrigger(HitTeteHash);
            GameEvents.FireMemberHit("tete", teteHitPoint);
        }

        public void PlayHitEpaule()
        {
            if (HasController) animator.SetTrigger(HitEpauleHash);
            GameEvents.FireMemberHit("epaule", epauleHitPoint);
        }

        public void PlayFailAnimation()
        {
            if (HasController)
            {
                animator.SetBool(IsPlayingHash, false);
                animator.SetTrigger(FailHash);
            }
        }

        public void PlayCelebrateAnimation()
        {
            if (HasController) animator.SetTrigger(CelebrateHash);
        }

        public Transform GetHitPoint(string member)
        {
            return member switch
            {
                "pied" => piedHitPoint,
                "tete" => teteHitPoint,
                "epaule" => epauleHitPoint,
                _ => transform
            };
        }
    }
}
