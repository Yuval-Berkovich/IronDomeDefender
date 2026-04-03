using UnityEngine;

namespace IronDome.Data
{
    [CreateAssetMenu(fileName = "NewInterceptorConfig", menuName = "IronDome/Interceptor Config")]
    public class InterceptorConfig : ScriptableObject
    {
        [Header("Orbit")]
        [Tooltip("Speed of interceptor orbiting the city (degrees per second)")]
        public float orbitSpeed = 30f;

        [Tooltip("Altitude above the city at which interceptors orbit")]
        public float orbitAltitude = 15f;

        [Tooltip("Radius of the orbit circle around the city center")]
        public float orbitRadius = 25f;

        [Header("Player-Controlled Flight")]
        [Tooltip("Forward flight speed when player is controlling the interceptor")]
        public float flightSpeed = 25f;

        [Tooltip("How quickly the interceptor turns in response to joystick input")]
        public float turnSpeed = 150f;

        [Header("Selection")]
        [Tooltip("Radius of the invisible collider used for tap detection (larger = easier to tap)")]
        public float selectionColliderRadius = 5f;

        [Tooltip("Radius of the actual interception trigger collider")]
        public float interceptionColliderRadius = 4f;

        [Header("Lifecycle")]
        [Tooltip("Max distance the interceptor can fly before auto-returning (prevents flying off forever)")]
        public float maxFlightDistance = 150f;

        [Tooltip("Delay in seconds before a replacement interceptor launches")]
        public float replacementDelay = 2f;

        [Tooltip("Time in seconds for a new interceptor to arc from launcher to orbit altitude")]
        public float launchArcDuration = 1.5f;

        [Header("Aim Assist")]
        [Tooltip("Detection cone half-angle in degrees from the interceptor's forward direction")]
        public float aimAssistConeAngle = 45f;

        [Tooltip("Base blend factor for aim assist (0 = no help, 1 = full auto-aim)")]
        [Range(0f, 1f)]
        public float aimAssistStrength = 0.7f;

        [Tooltip("Minimum aim-assist strength (floor value so it never fully disappears)")]
        [Range(0f, 1f)]
        public float aimAssistMinStrength = 0.15f;

        [Tooltip("How much aim-assist strength decreases each wave")]
        public float aimAssistDecayPerWave = 0.05f;

        [Tooltip("Max distance at which aim assist can detect a target missile")]
        public float aimAssistRange = 120f;
    }
}
