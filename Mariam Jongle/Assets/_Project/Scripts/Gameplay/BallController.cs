using UnityEngine;
using System.Collections;
using MariamJongle.Core;
using MariamJongle.Utils;

namespace MariamJongle.Gameplay
{
    /// <summary>
    /// Controls ball physics, bouncing between hit points, squash/stretch, and trail.
    /// Uses custom physics while playing, switches to Rigidbody on game over (fall).
    /// Ball height is broadcast each frame so gauges can sync to it.
    /// </summary>
    public class BallController : MonoBehaviour
    {
        [Header("Components")]
        [SerializeField] private Rigidbody rb;
        [SerializeField] private TrailRenderer trail;

        [Header("Physics")]
        [SerializeField] private float bounceForce = 8f;
        [SerializeField] private float gravity = 15f;
        [SerializeField] private float horizontalDamping = 0.95f;

        [Header("Height Detection")]
        [SerializeField] private float groundY = 0f;
        [SerializeField] private float peakY = 3.5f;

        [Header("Squash & Stretch")]
        [SerializeField] private float squashAmount = 0.7f;
        [SerializeField] private float stretchAmount = 1.3f;
        [SerializeField] private float squashDuration = 0.1f;

        [Header("References")]
        [SerializeField] private MariamController mariam;

        [Header("VFX")]
        [SerializeField] private ObjectPool hitEffectPool;

        [Header("Start Grace")]
        [SerializeField] private float startGraceDuration = 2f;

        private Vector3 originalScale;
        private Vector3 velocity;
        private bool isActive;
        private float graceTimer;
        private Coroutine squashCoroutine;
        private string lastHitMember;

        /// <summary>Last body part that hit the ball ("pied", "tete", "epaule").</summary>
        public string LastHitMember => lastHitMember;

        private void Awake()
        {
            originalScale = transform.localScale;
        }

        private void OnEnable()
        {
            GameEvents.OnMemberHit += HandleMemberHit;
        }

        private void OnDisable()
        {
            GameEvents.OnMemberHit -= HandleMemberHit;
        }

        private void Update()
        {
            if (!isActive) return;

            // Grace period: ball hovers gently at start, giving player time to react
            if (graceTimer > 0f)
            {
                graceTimer -= Time.deltaTime;

                // During grace: gentle float with reduced gravity
                velocity.y -= (gravity * 0.15f) * Time.deltaTime;
                // Bounce softly if getting too low during grace
                if (transform.position.y < 1.2f && velocity.y < 0f)
                {
                    velocity.y = bounceForce * 0.3f;
                }

                transform.position += velocity * Time.deltaTime;

                float nh = Mathf.InverseLerp(groundY, peakY, transform.position.y);
                GameEvents.FireBallHeightChanged(Mathf.Clamp01(nh));
                return;
            }

            // Custom physics: apply gravity
            velocity.y -= gravity * Time.deltaTime;

            // Horizontal damping
            velocity.x *= horizontalDamping;
            velocity.z *= horizontalDamping;

            // Move ball
            transform.position += velocity * Time.deltaTime;

            // Rotate based on movement
            if (velocity.sqrMagnitude > 0.01f)
            {
                transform.Rotate(
                    velocity.x * 50f * Time.deltaTime,
                    0f,
                    -velocity.z * 50f * Time.deltaTime
                );
            }

            // Broadcast normalized height (0 = ground, 1 = peak)
            float normalizedHeight = Mathf.InverseLerp(groundY, peakY, transform.position.y);
            normalizedHeight = Mathf.Clamp01(normalizedHeight);
            GameEvents.FireBallHeightChanged(normalizedHeight);

            // Detect ball hitting the ground
            if (transform.position.y <= groundY)
            {
                GameEvents.FireBallDropped();
                isActive = false;
            }
        }

        public void ResetState()
        {
            isActive = true;
            lastHitMember = null;
            graceTimer = startGraceDuration;
            transform.localScale = originalScale;

            // Ensure Rigidbody is kinematic during gameplay
            if (rb != null)
            {
                rb.isKinematic = true;
                rb.useGravity = false;
            }

            // Position ball above Mariam's head
            if (mariam != null && mariam.TeteHitPoint != null)
            {
                Vector3 startPos = mariam.TeteHitPoint.position + Vector3.up * 0.5f;
                transform.position = startPos;
            }
            else
            {
                // Fallback: position at a safe height even without references
                transform.position = new Vector3(0f, 2f, 0.3f);
            }

            velocity = new Vector3(0f, bounceForce * 0.5f, 0f); // Initial upward toss

            if (trail != null)
            {
                trail.Clear();
                trail.enabled = true;
            }

            // Cancel any running squash coroutine
            if (squashCoroutine != null)
            {
                StopCoroutine(squashCoroutine);
                squashCoroutine = null;
            }
        }

        private void HandleMemberHit(string member, Transform hitPoint)
        {
            if (!isActive) return;
            if (hitPoint == null) return;

            // End grace period on first player action
            graceTimer = 0f;

            lastHitMember = member;

            // Calculate bounce direction (quasi-vertical for realistic juggling)
            Vector3 direction = GetBounceDirection(member);

            // Variable force per body part
            float forceMult = GetForceMultiplier(member);
            velocity = direction * bounceForce * forceMult;

            // Move ball to hit point
            transform.position = hitPoint.position;

            // Squash and stretch effect
            if (squashCoroutine != null)
                StopCoroutine(squashCoroutine);
            squashCoroutine = StartCoroutine(SquashAndStretch());

            // Spawn hit VFX
            SpawnHitEffect(hitPoint.position);
        }

        private Vector3 GetBounceDirection(string member)
        {
            return member switch
            {
                // Foot: nearly vertical, tiny horizontal variance
                "pied" => new Vector3(
                    Random.Range(-0.05f, 0.05f),
                    1f,
                    Random.Range(-0.03f, 0.03f)
                ).normalized,

                // Head: very vertical
                "tete" => new Vector3(
                    Random.Range(-0.03f, 0.03f),
                    1f,
                    Random.Range(-0.02f, 0.02f)
                ).normalized,

                // Shoulder: slightly wider but still mostly vertical
                "epaule" => new Vector3(
                    Random.Range(-0.08f, 0.08f),
                    1f,
                    Random.Range(-0.05f, 0.05f)
                ).normalized,

                _ => Vector3.up
            };
        }

        private float GetForceMultiplier(string member)
        {
            return member switch
            {
                "pied"   => 1.0f,  // Full bounce (lowest hit point, needs most force)
                "tete"   => 0.6f,  // Short bounce (ball already high)
                "epaule" => 0.75f, // Medium bounce
                _        => 1.0f
            };
        }

        private IEnumerator SquashAndStretch()
        {
            // Squash
            Vector3 squashScale = new Vector3(
                originalScale.x * (1f / squashAmount),
                originalScale.y * squashAmount,
                originalScale.z * (1f / squashAmount)
            );
            transform.localScale = squashScale;

            yield return new WaitForSeconds(squashDuration);

            // Stretch
            Vector3 stretchScale = new Vector3(
                originalScale.x * (1f / stretchAmount),
                originalScale.y * stretchAmount,
                originalScale.z * (1f / stretchAmount)
            );
            transform.localScale = stretchScale;

            yield return new WaitForSeconds(squashDuration);

            // Return to normal
            transform.localScale = originalScale;
            squashCoroutine = null;
        }

        private void SpawnHitEffect(Vector3 position)
        {
            if (hitEffectPool != null)
            {
                GameObject fx = hitEffectPool.Get();
                if (fx != null)
                {
                    fx.transform.position = position;
                }
            }
        }

        /// <summary>
        /// Called on game over: let the ball fall using Rigidbody physics.
        /// </summary>
        public void Fall()
        {
            isActive = false;

            if (rb != null)
            {
                rb.isKinematic = false;
                rb.useGravity = true;
                rb.linearVelocity = velocity;
            }

            if (trail != null)
            {
                trail.enabled = false;
            }
        }
    }
}
