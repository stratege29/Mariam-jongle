using UnityEngine;
using MariamJongle.Core;

namespace MariamJongle.Utils
{
    /// <summary>
    /// Micro-zooms the camera on each beat, creating a breathing effect
    /// synchronized with the music. Intensity scales with groove tier.
    /// Independent from CameraShake (which modifies position, not zoom).
    /// Attach to the Main Camera alongside CameraShake.
    /// </summary>
    public class CameraBeatSync : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Camera targetCamera;

        [Header("Beat Zoom")]
        [SerializeField] private float zoomAmount = 0.005f;
        [SerializeField] private float zoomDuration = 0.12f;
        [SerializeField] private int minGrooveTier = 2;

        [Header("Flow State")]
        [SerializeField] private float flowZoomOut = 0.02f;
        [SerializeField] private float flowTransitionDuration = 0.5f;

        private float baseFOV;
        private float baseOrthoSize;
        private int currentTier;
        private bool isOrtho;

        // Beat pulse state
        private float pulseTimer;
        private float pulseTarget;

        // Flow zoom state
        private float flowZoomTarget;
        private float flowZoomCurrent;

        private void Awake()
        {
            if (targetCamera == null)
                targetCamera = GetComponent<Camera>();

            if (targetCamera != null)
            {
                baseFOV = targetCamera.fieldOfView;
                baseOrthoSize = targetCamera.orthographicSize;
                isOrtho = targetCamera.orthographic;
            }
        }

        private void OnEnable()
        {
            GameEvents.OnBeat += HandleBeat;
            GameEvents.OnGrooveTierChanged += HandleTierChange;
            GameEvents.OnFlowStateActivated += HandleFlowActivated;
            GameEvents.OnFlowStateEnded += HandleFlowEnded;
        }

        private void OnDisable()
        {
            GameEvents.OnBeat -= HandleBeat;
            GameEvents.OnGrooveTierChanged -= HandleTierChange;
            GameEvents.OnFlowStateActivated -= HandleFlowActivated;
            GameEvents.OnFlowStateEnded -= HandleFlowEnded;
        }

        private void LateUpdate()
        {
            if (targetCamera == null) return;

            // Smooth flow zoom transition
            float flowSpeed = 1f / Mathf.Max(flowTransitionDuration, 0.01f);
            flowZoomCurrent = Mathf.MoveTowards(flowZoomCurrent, flowZoomTarget, flowSpeed * Time.deltaTime);

            // Beat pulse decay
            float beatPulse = 0f;
            if (pulseTimer > 0f)
            {
                pulseTimer -= Time.deltaTime;
                float t = Mathf.Clamp01(pulseTimer / zoomDuration);
                // Ease out for smooth return
                beatPulse = pulseTarget * t * t;
            }

            // Apply combined zoom
            if (isOrtho)
            {
                // Ortho: smaller size = zoom in, larger = zoom out
                targetCamera.orthographicSize = baseOrthoSize - beatPulse + flowZoomCurrent;
            }
            else
            {
                // Perspective: larger FOV = zoom out, smaller = zoom in
                targetCamera.fieldOfView = baseFOV + beatPulse * 10f - flowZoomCurrent * 50f;
            }
        }

        private void HandleBeat()
        {
            if (currentTier < minGrooveTier) return;

            // Intensity ramps from tier 2 to 4
            float intensity = (currentTier - 1) / 3f; // 0.33 → 1.0
            pulseTarget = zoomAmount * intensity;
            pulseTimer = zoomDuration;
        }

        private void HandleTierChange(int tier)
        {
            currentTier = tier;
        }

        private void HandleFlowActivated()
        {
            // Zoom out slightly to show more of the scene
            flowZoomTarget = flowZoomOut;
        }

        private void HandleFlowEnded()
        {
            flowZoomTarget = 0f;
        }

        private void OnDestroy()
        {
            // Restore original camera values
            if (targetCamera != null)
            {
                if (isOrtho)
                    targetCamera.orthographicSize = baseOrthoSize;
                else
                    targetCamera.fieldOfView = baseFOV;
            }
        }
    }
}
