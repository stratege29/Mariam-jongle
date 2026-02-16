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
        [SerializeField] private ParticleSystem bounceParticles;

        [Header("Start Grace")]
        [SerializeField] private float startGraceDuration = 2f;

        // Smooth bounce: ball lerps to hit point instead of teleporting
        private const float SnapRadius = 0.3f;
        private const float TransitDuration = 0.06f; // ~3-4 frames at 60fps

        private Vector3 originalScale;
        private Vector3 velocity;
        private bool isActive;
        private bool isInTransit; // true while lerping toward hit point
        private float graceTimer;
        private Coroutine squashCoroutine;
        private Coroutine transitCoroutine;
        private string lastHitMember;
        private Transform visualChild; // cached reference to the mesh child

        /// <summary>Last body part that hit the ball ("pied", "tete", "epaule").</summary>
        public string LastHitMember => lastHitMember;

        private void Awake()
        {
            originalScale = transform.localScale;

            // Cache visual child (BallModel or BallVisual) and ensure it's visible
            EnsureBallVisible();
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
            if (isInTransit) return; // physics suspended while lerping to hit point

            // Freeze ball physics when game is not in Playing state
            // Prevents ball from falling during Intro, Paused, GameOver, etc.
            if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameState.Playing)
            {
                if (GameManager.Instance.CurrentState == GameState.Intro)
                {
                    // Gentle hover during intro animation
                    float hover = Mathf.Sin(Time.time * 2f) * 0.1f;
                    Vector3 pos = transform.position;
                    pos.y = Mathf.Max(pos.y, 1.8f) + hover * Time.deltaTime;
                    transform.position = pos;
                }
                return;
            }

            // Grace period: ball hovers gently at start, giving player time to react
            if (graceTimer > 0f)
            {
                graceTimer -= Time.deltaTime;

                // During grace: gentle float with reduced gravity
                velocity.y -= (gravity * 0.15f) * Time.deltaTime;

                // Bounce softly if getting too low during grace
                if (transform.position.y < 1.5f && velocity.y < 0f)
                {
                    velocity.y = bounceForce * 0.4f;
                }

                // Cap upward velocity to prevent ball from flying too high during grace
                velocity.y = Mathf.Min(velocity.y, bounceForce * 0.5f);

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

            // Trail brightness scales with groove
            if (trail != null && GrooveSystem.Instance != null)
            {
                float grooveFactor = GrooveSystem.Instance.GrooveLevel / 100f;
                trail.widthMultiplier = Mathf.Lerp(0.5f, 1.5f, grooveFactor);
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
            isInTransit = false;
            lastHitMember = null;
            graceTimer = startGraceDuration;
            transform.localScale = originalScale;

            // Cancel any running transit coroutine
            if (transitCoroutine != null)
            {
                StopCoroutine(transitCoroutine);
                transitCoroutine = null;
            }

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
            if (!isActive || isInTransit) return;
            if (hitPoint == null) return;

            // End grace period on first player action
            graceTimer = 0f;
            lastHitMember = member;

            float distance = Vector3.Distance(transform.position, hitPoint.position);

            if (distance < SnapRadius)
            {
                // Ball is already close to the hit point — snap and bounce immediately
                ApplyBounce(member, hitPoint.position);
            }
            else
            {
                // Ball is far — fast lerp to hit point, then bounce
                if (transitCoroutine != null)
                    StopCoroutine(transitCoroutine);
                transitCoroutine = StartCoroutine(SmoothBounce(member, hitPoint.position));
            }
        }

        /// <summary>
        /// Smoothly moves the ball from its current position to the hit point
        /// over a few frames, then applies the bounce. The trail follows naturally,
        /// preserving the visual continuity of a single ball.
        /// </summary>
        private IEnumerator SmoothBounce(string member, Vector3 target)
        {
            isInTransit = true;
            velocity = Vector3.zero; // freeze current momentum during transit

            Vector3 startPos = transform.position;
            float elapsed = 0f;

            while (elapsed < TransitDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / TransitDuration);
                // SmoothStep: accelerate then decelerate for natural feel
                t = t * t * (3f - 2f * t);
                transform.position = Vector3.Lerp(startPos, target, t);
                yield return null;
            }

            transform.position = target;
            isInTransit = false;
            transitCoroutine = null;

            ApplyBounce(member, target);
        }

        /// <summary>
        /// Applies the bounce at a given position: sets velocity, plays VFX.
        /// Called either immediately (snap) or after SmoothBounce completes.
        /// </summary>
        private void ApplyBounce(string member, Vector3 position)
        {
            transform.position = position;

            // Calculate bounce direction and force
            Vector3 direction = GetBounceDirection(member);
            float forceMult = GetForceMultiplier(member);
            velocity = direction * bounceForce * forceMult;

            // Squash and stretch effect
            if (squashCoroutine != null)
                StopCoroutine(squashCoroutine);
            squashCoroutine = StartCoroutine(SquashAndStretch());

            // Bounce particle burst
            EmitBounceParticles(position);

            // Spawn hit VFX (pool-based)
            SpawnHitEffect(position);
        }

        private Vector3 GetBounceDirection(string member)
        {
            // Groove reduces horizontal variance — ball is more stable at high groove
            float grooveStability = 1f;
            if (GrooveSystem.Instance != null)
            {
                // tier 0 = 1.0 (normal), tier 4 = 0.3 (very stable)
                grooveStability = Mathf.Lerp(1f, 0.3f, GrooveSystem.Instance.GrooveTier / 4f);
            }

            return member switch
            {
                // Foot: nearly vertical, tiny horizontal variance
                "pied" => new Vector3(
                    Random.Range(-0.05f, 0.05f) * grooveStability,
                    1f,
                    Random.Range(-0.03f, 0.03f) * grooveStability
                ).normalized,

                // Head: very vertical
                "tete" => new Vector3(
                    Random.Range(-0.03f, 0.03f) * grooveStability,
                    1f,
                    Random.Range(-0.02f, 0.02f) * grooveStability
                ).normalized,

                // Shoulder: slightly wider but still mostly vertical
                "epaule" => new Vector3(
                    Random.Range(-0.08f, 0.08f) * grooveStability,
                    1f,
                    Random.Range(-0.05f, 0.05f) * grooveStability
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

        /// <summary>
        /// Ensures the ball has a visible mesh. If no Renderer is found in children,
        /// creates a runtime fallback sphere so the player always sees the ball.
        /// </summary>
        private void EnsureBallVisible()
        {
            var renderers = GetComponentsInChildren<Renderer>();
            // Filter out TrailRenderer (it's a Renderer subclass)
            bool hasMeshRenderer = false;
            foreach (var r in renderers)
            {
                if (r is MeshRenderer || r is SkinnedMeshRenderer)
                {
                    hasMeshRenderer = true;
                    visualChild = r.transform;
                    break;
                }
            }

            if (!hasMeshRenderer)
            {
                // No mesh found — create a runtime fallback sphere
                var fallback = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                fallback.name = "BallVisual_Runtime";
                fallback.transform.SetParent(transform, false);
                fallback.transform.localPosition = Vector3.zero;
                fallback.transform.localScale = Vector3.one * 0.3f;
                // Remove collider (we already have one on the parent)
                var col = fallback.GetComponent<Collider>();
                if (col != null) Destroy(col);
                // Bright yellow material
                var mr = fallback.GetComponent<MeshRenderer>();
                var litShader = Shader.Find("Universal Render Pipeline/Lit")
                    ?? Shader.Find("Universal Render Pipeline/Simple Lit")
                    ?? Shader.Find("Hidden/InternalErrorShader");
                var mat = new Material(litShader);
                mat.color = new Color(1f, 0.84f, 0f);
                mat.SetFloat("_Smoothness", 0.7f);
                mr.sharedMaterial = mat;
                visualChild = fallback.transform;
                Debug.LogWarning("[BallController] No ball mesh found — created runtime fallback sphere.");
            }

            // Create bounce particles if none assigned
            if (bounceParticles == null)
            {
                CreateBounceParticles();
            }
        }

        private void CreateBounceParticles()
        {
            var psObj = new GameObject("BounceParticles");
            psObj.transform.SetParent(transform, false);
            psObj.transform.localPosition = Vector3.zero;
            bounceParticles = psObj.AddComponent<ParticleSystem>();

            var main = bounceParticles.main;
            main.playOnAwake = false;
            main.startLifetime = 0.4f;
            main.startSpeed = 3f;
            main.startSize = 0.05f;
            main.startColor = new Color(1f, 0.9f, 0.3f, 0.8f);
            main.maxParticles = 30;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.gravityModifier = 1f;

            var emission = bounceParticles.emission;
            emission.enabled = false; // We burst manually

            var shape = bounceParticles.shape;
            shape.shapeType = ParticleSystemShapeType.Hemisphere;
            shape.radius = 0.1f;

            var colorOverLifetime = bounceParticles.colorOverLifetime;
            colorOverLifetime.enabled = true;
            var gradient = new Gradient();
            gradient.SetKeys(
                new GradientColorKey[] {
                    new GradientColorKey(new Color(1f, 0.9f, 0.3f), 0f),
                    new GradientColorKey(new Color(1f, 0.6f, 0.1f), 1f)
                },
                new GradientAlphaKey[] {
                    new GradientAlphaKey(0.8f, 0f),
                    new GradientAlphaKey(0f, 1f)
                }
            );
            colorOverLifetime.color = new ParticleSystem.MinMaxGradient(gradient);

            var sizeOverLifetime = bounceParticles.sizeOverLifetime;
            sizeOverLifetime.enabled = true;
            sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 1f, 1f, 0f));

            // Use URP particle material
            var psRenderer = psObj.GetComponent<ParticleSystemRenderer>();
            var shader = Shader.Find("Universal Render Pipeline/Particles/Unlit");
            if (shader == null)
                shader = Shader.Find("Universal Render Pipeline/Unlit");
            if (shader == null)
                shader = Shader.Find("Hidden/InternalErrorShader");
            psRenderer.material = new Material(shader);
        }

        private void EmitBounceParticles(Vector3 position)
        {
            if (bounceParticles == null) return;

            bounceParticles.transform.position = position;

            // More particles at higher groove tiers
            int baseCount = 8;
            if (GrooveSystem.Instance != null)
            {
                baseCount += GrooveSystem.Instance.GrooveTier * 4; // +4 per tier
            }

            bounceParticles.Emit(baseCount);
        }
    }
}
