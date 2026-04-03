using System.Collections;
using UnityEngine;
using IronDome.Core;
using IronDome.Missiles;

namespace IronDome.CameraSystem
{
    public class CameraController : MonoBehaviour
    {
        private enum CameraMode { Orbiting, Gameplay, Following }

        [Header("Panoramic / Main Menu")]
        [SerializeField] private Vector3 panoramicOffset = new(0f, 20f, -35f);
        [SerializeField] private Vector3 panoramicLookAt = new(0f, 5f, 0f);
        [SerializeField] private float panoramicOrbitSpeed = 3f;

        [Header("Gameplay Static View")]
        [SerializeField] private Vector3 gameplayPosition = new(0f, 18f, -30f);
        [SerializeField] private Vector3 gameplayLookAt = new(0f, 10f, 15f);
        [SerializeField] private float gameplayFOV = 55f;
        [SerializeField] private float toGameplayDuration = 1.5f;

        [Header("Transition")]
        [SerializeField] private float toInterceptorDuration = 0.7f;
        [SerializeField] private float toOrbitDuration = 0.6f;

        [Header("FOV")]
        [SerializeField] private float panoramicFOV = 60f;
        [SerializeField] private float flightFOV = 50f;

        [Header("Screen Shake")]
        [SerializeField] private float shakeDecay = 5f;

        private Camera _camera;
        private Transform _followTarget;
        private bool _isTransitioning;
        private CameraMode _mode = CameraMode.Orbiting;
        private float _orbitAngle;

        private float _shakeIntensity;
        private float _shakeTimeRemaining;

        private void Awake()
        {
            _camera = GetComponent<Camera>();
            if (_camera == null)
                _camera = Camera.main;
        }

        private void OnEnable()
        {
            GameEvents.OnGameStateChanged += HandleGameStateChanged;
            GameEvents.OnInterceptorSelected += HandleInterceptorSelected;
            GameEvents.OnInterceptorDetonated += HandleInterceptorDetonated;
        }

        private void OnDisable()
        {
            GameEvents.OnGameStateChanged -= HandleGameStateChanged;
            GameEvents.OnInterceptorSelected -= HandleInterceptorSelected;
            GameEvents.OnInterceptorDetonated -= HandleInterceptorDetonated;
        }

        private void Start()
        {
            SnapToOrbit();
        }

        private void LateUpdate()
        {
            if (_isTransitioning) return;

            switch (_mode)
            {
                case CameraMode.Following:
                    if (_followTarget != null)
                        transform.SetPositionAndRotation(_followTarget.position, _followTarget.rotation);
                    break;

                case CameraMode.Orbiting:
                    _orbitAngle += panoramicOrbitSpeed * Time.deltaTime;
                    if (_orbitAngle > 360f) _orbitAngle -= 360f;
                    Quaternion orbitRot = Quaternion.Euler(0f, _orbitAngle, 0f);
                    transform.position = orbitRot * panoramicOffset;
                    transform.LookAt(panoramicLookAt);
                    break;

                case CameraMode.Gameplay:
                    break;
            }

            ApplyScreenShake();
        }

        public void ScreenShake(float duration, float intensity)
        {
            _shakeTimeRemaining = duration;
            _shakeIntensity = intensity;
        }

        private void ApplyScreenShake()
        {
            if (_shakeTimeRemaining <= 0f) return;

            _shakeTimeRemaining -= Time.deltaTime;
            float currentIntensity = _shakeIntensity * (_shakeTimeRemaining > 0 ? 1f : 0f);
            currentIntensity *= Mathf.Clamp01(_shakeTimeRemaining * shakeDecay);

            Vector3 offset = Random.insideUnitSphere * currentIntensity;
            transform.position += offset;

            if (_shakeTimeRemaining <= 0f)
            {
                _shakeTimeRemaining = 0f;
                _shakeIntensity = 0f;
            }
        }

        private void HandleGameStateChanged(GameState state)
        {
            switch (state)
            {
                case GameState.MainMenu:
                    StopAllCoroutines();
                    _isTransitioning = false;
                    StartCoroutine(TransitionToOrbit());
                    break;

                case GameState.AlertSequence:
                    StopAllCoroutines();
                    _isTransitioning = false;
                    StartCoroutine(TransitionToGameplay());
                    break;

                case GameState.Playing:
                case GameState.GameOver:
                    break;
            }
        }

        private void HandleInterceptorSelected(GameObject interceptorObj)
        {
            _followTarget = interceptorObj.transform;
            StopAllCoroutines();
            _isTransitioning = false;
            StartCoroutine(TransitionToInterceptor());
        }

        private void HandleInterceptorDetonated()
        {
            StopAllCoroutines();
            _isTransitioning = false;
            StartCoroutine(TransitionToGameplay());
        }

        private IEnumerator TransitionToInterceptor()
        {
            _isTransitioning = true;

            Vector3 startPos = transform.position;
            Quaternion startRot = transform.rotation;
            float startFOV = _camera.fieldOfView;
            float elapsed = 0f;

            while (elapsed < toInterceptorDuration && _followTarget != null)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.SmoothStep(0f, 1f, elapsed / toInterceptorDuration);

                transform.position = Vector3.Lerp(startPos, _followTarget.position, t);
                transform.rotation = Quaternion.Slerp(startRot, _followTarget.rotation, t);
                _camera.fieldOfView = Mathf.Lerp(startFOV, flightFOV, t);

                yield return null;
            }

            _camera.fieldOfView = flightFOV;
            _mode = CameraMode.Following;
            _isTransitioning = false;
        }

        private IEnumerator TransitionToGameplay()
        {
            _isTransitioning = true;
            _followTarget = null;

            Vector3 startPos = transform.position;
            Quaternion startRot = transform.rotation;
            float startFOV = _camera.fieldOfView;

            Quaternion targetRot = Quaternion.LookRotation((gameplayLookAt - gameplayPosition).normalized);

            float elapsed = 0f;

            while (elapsed < toGameplayDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.SmoothStep(0f, 1f, elapsed / toGameplayDuration);

                transform.position = Vector3.Lerp(startPos, gameplayPosition, t);
                transform.rotation = Quaternion.Slerp(startRot, targetRot, t);
                _camera.fieldOfView = Mathf.Lerp(startFOV, gameplayFOV, t);

                yield return null;
            }

            transform.position = gameplayPosition;
            transform.rotation = targetRot;
            _camera.fieldOfView = gameplayFOV;
            _mode = CameraMode.Gameplay;
            _isTransitioning = false;

            if (GameManager.Instance != null &&
                GameManager.Instance.CurrentState == GameState.InterceptorFlight)
                GameManager.Instance.ExitInterceptorFlight();
        }

        private IEnumerator TransitionToOrbit()
        {
            _isTransitioning = true;
            _followTarget = null;

            Vector3 startPos = transform.position;
            Quaternion startRot = transform.rotation;
            float startFOV = _camera.fieldOfView;

            Quaternion orbitRot = Quaternion.Euler(0f, _orbitAngle, 0f);
            Vector3 targetPos = orbitRot * panoramicOffset;
            Quaternion targetRot = Quaternion.LookRotation((panoramicLookAt - targetPos).normalized);

            float elapsed = 0f;

            while (elapsed < toOrbitDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.SmoothStep(0f, 1f, elapsed / toOrbitDuration);

                transform.position = Vector3.Lerp(startPos, targetPos, t);
                transform.rotation = Quaternion.Slerp(startRot, targetRot, t);
                _camera.fieldOfView = Mathf.Lerp(startFOV, panoramicFOV, t);

                yield return null;
            }

            _camera.fieldOfView = panoramicFOV;
            _mode = CameraMode.Orbiting;
            _isTransitioning = false;
        }

        private void SnapToOrbit()
        {
            Quaternion orbitRot = Quaternion.Euler(0f, _orbitAngle, 0f);
            transform.position = orbitRot * panoramicOffset;
            transform.LookAt(panoramicLookAt);
            _mode = CameraMode.Orbiting;
            if (_camera != null)
                _camera.fieldOfView = panoramicFOV;
        }
    }
}
