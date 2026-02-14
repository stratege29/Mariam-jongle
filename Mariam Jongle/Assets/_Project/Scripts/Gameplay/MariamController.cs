using UnityEngine;
using MariamJongle.Core;

namespace MariamJongle.Gameplay
{
    /// <summary>
    /// Controls Mariam's animations in response to button presses.
    /// Provides hit point transforms where the ball should bounce.
    /// Beat-synced idle: Mariam sways/bobs more as groove tier increases.
    /// </summary>
    public class MariamController : MonoBehaviour
    {
        [Header("Components")]
        [SerializeField] private Animator animator;

        [Header("Hit Points - Positions where ball bounces")]
        [SerializeField] private Transform piedHitPoint;   // (0.3, 0.2, 0.3)
        [SerializeField] private Transform teteHitPoint;   // (0, 1.7, 0.2)
        [SerializeField] private Transform epauleHitPoint; // (0.5, 1.3, 0.1)

        [Header("Beat Sync")]
        [SerializeField] private float headBobAmount = 0.02f;
        [SerializeField] private float bodySwayAmount = 0.05f;

        // Animator parameter hashes (cached for performance)
        private static readonly int HitPiedHash = Animator.StringToHash("HitPied");
        private static readonly int HitTeteHash = Animator.StringToHash("HitTete");
        private static readonly int HitEpauleHash = Animator.StringToHash("HitEpaule");
        private static readonly int FailHash = Animator.StringToHash("Fail");
        private static readonly int CelebrateHash = Animator.StringToHash("Celebrate");
        private static readonly int IsPlayingHash = Animator.StringToHash("IsPlaying");
        private static readonly int GrooveTierParam = Animator.StringToHash("GrooveTier");

        // Public accessors
        public Transform PiedHitPoint => piedHitPoint;
        public Transform TeteHitPoint => teteHitPoint;
        public Transform EpauleHitPoint => epauleHitPoint;

        private bool HasController => animator != null && animator.runtimeAnimatorController != null;

        // Beat sync state
        private int currentGrooveTier;
        private Vector3 baseLocalPosition;
        private Quaternion baseLocalRotation;
        private float beatPhase;
        private bool basePositionCaptured;

        private void OnEnable()
        {
            GameEvents.OnButtonPressed += HandleButtonPressed;
            GameEvents.OnGrooveTierChanged += HandleGrooveTierChange;
            GameEvents.OnBeatPhase += HandleBeatPhase;
            GameEvents.OnBeat += HandleBeat;
        }

        private void OnDisable()
        {
            GameEvents.OnButtonPressed -= HandleButtonPressed;
            GameEvents.OnGrooveTierChanged -= HandleGrooveTierChange;
            GameEvents.OnBeatPhase -= HandleBeatPhase;
            GameEvents.OnBeat -= HandleBeat;

            // Restore base transform when disabled
            RestoreBaseTransform();
        }

        private void Start()
        {
            CaptureBaseTransform();
        }

        public void ResetState()
        {
            currentGrooveTier = 0;
            beatPhase = 0f;

            RestoreBaseTransform();

            if (HasController)
            {
                animator.SetBool(IsPlayingHash, true);
                animator.ResetTrigger(FailHash);
                animator.ResetTrigger(CelebrateHash);
                animator.ResetTrigger(HitPiedHash);
                animator.ResetTrigger(HitTeteHash);
                animator.ResetTrigger(HitEpauleHash);
                animator.SetInteger(GrooveTierParam, 0);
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

        private void HandleGrooveTierChange(int tier)
        {
            currentGrooveTier = tier;

            if (HasController)
            {
                animator.SetInteger(GrooveTierParam, tier);
            }
        }

        private void HandleBeatPhase(float phase)
        {
            beatPhase = phase;
            ApplyBeatSync();
        }

        private void HandleBeat()
        {
            // Head bob impulse on beat (handled by phase sync mostly,
            // but a discrete beat event can trigger an animator parameter)
        }

        /// <summary>
        /// Applies continuous transform-based sway synchronized to the beat phase.
        /// Used when no Animator blend trees are available.
        /// </summary>
        private void ApplyBeatSync()
        {
            if (currentGrooveTier == 0) return;
            if (GameManager.Instance == null) return;
            if (GameManager.Instance.CurrentState != GameState.Playing) return;
            if (!basePositionCaptured) return;

            float sway = Mathf.Sin(beatPhase * Mathf.PI * 2f);

            Vector3 posOffset = Vector3.zero;
            float rotZ = 0f;

            switch (currentGrooveTier)
            {
                case 1: // Cadence: subtle head bob (Y offset)
                    posOffset.y = sway * headBobAmount;
                    break;
                case 2: // Rythme: body sway (X + subtle rotation)
                    posOffset.x = sway * bodySwayAmount * 0.5f;
                    posOffset.y = Mathf.Abs(sway) * headBobAmount;
                    rotZ = sway * 1.5f; // degrees
                    break;
                case 3: // Transe: amplified dance moves
                    posOffset.x = sway * bodySwayAmount;
                    posOffset.y = Mathf.Abs(sway) * headBobAmount * 1.5f;
                    rotZ = sway * 3f;
                    break;
                case 4: // Flow State: full Coupe-Decale dance
                    posOffset.x = sway * bodySwayAmount * 1.5f;
                    posOffset.y = Mathf.Abs(sway) * headBobAmount * 2f;
                    rotZ = sway * 5f;
                    break;
            }

            transform.localPosition = baseLocalPosition + posOffset;
            transform.localRotation = baseLocalRotation * Quaternion.Euler(0f, 0f, rotZ);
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
            RestoreBaseTransform();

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

        private void CaptureBaseTransform()
        {
            baseLocalPosition = transform.localPosition;
            baseLocalRotation = transform.localRotation;
            basePositionCaptured = true;
        }

        private void RestoreBaseTransform()
        {
            if (!basePositionCaptured) return;
            transform.localPosition = baseLocalPosition;
            transform.localRotation = baseLocalRotation;
        }
    }
}
