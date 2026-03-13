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
        public float flightSpeed = 40f;

        [Tooltip("How quickly the interceptor turns in response to joystick input")]
        public float turnSpeed = 90f;

        [Header("Selection")]
        [Tooltip("Radius of the invisible collider used for tap detection (larger = easier to tap)")]
        public float selectionColliderRadius = 5f;

        [Tooltip("Radius of the actual interception trigger collider")]
        public float interceptionColliderRadius = 2f;

        [Header("Lifecycle")]
        [Tooltip("Max distance the interceptor can fly before auto-returning (prevents flying off forever)")]
        public float maxFlightDistance = 150f;

        [Tooltip("Delay in seconds before a replacement interceptor launches")]
        public float replacementDelay = 2f;

        [Tooltip("Time in seconds for a new interceptor to arc from launcher to orbit altitude")]
        public float launchArcDuration = 1.5f;
    }
}
