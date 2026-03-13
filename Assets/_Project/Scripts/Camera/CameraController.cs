using System.Collections;
using UnityEngine;
using IronDome.Core;
using IronDome.Missiles;

namespace IronDome.CameraSystem
{
    public class CameraController : MonoBehaviour
    {
        [Header("Panoramic Settings")]
        [SerializeField] private Vector3 panoramicPosition = new(0f, 20f, -35f);
        [SerializeField] private Vector3 panoramicRotation = new(25f, 0f, 0f);
        [SerializeField] private float panoramicOrbitSpeed = 2f;
        [SerializeField] private bool enablePanoramicOrbit = true;

        [Header("Transition")]
        [SerializeField] private float transitionDuration = 0.5f;

        [Header("References")]
        [SerializeField] private InterceptorManager interceptorManager;

        private Camera _camera;
        private Transform _followTarget;
        private bool _isTransitioning;
        private bool _isFollowing;
        private float _panoramicOrbitAngle;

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
            SnapToPanoramic();
        }

        private void LateUpdate()
        {
            if (_isTransitioning) return;

            if (_isFollowing && _followTarget != null)
            {
                transform.SetPositionAndRotation(_followTarget.position, _followTarget.rotation);
            }
            else if (enablePanoramicOrbit && !_isFollowing)
            {
                _panoramicOrbitAngle += panoramicOrbitSpeed * Time.deltaTime;
                Quaternion orbitRot = Quaternion.Euler(0f, _panoramicOrbitAngle, 0f);
                Vector3 rotatedPos = orbitRot * panoramicPosition;
                transform.position = rotatedPos;
                transform.LookAt(Vector3.zero);
                transform.rotation *= Quaternion.Euler(panoramicRotation.x - transform.eulerAngles.x, 0f, 0f);
                transform.LookAt(Vector3.up * 5f);
            }
        }

        private void HandleGameStateChanged(GameState state)
        {
            switch (state)
            {
                case GameState.MainMenu:
                case GameState.AlertSequence:
                case GameState.Playing:
                    if (_isFollowing)
                        StartCoroutine(TransitionToPanoramic());
                    break;
            }
        }

        private void HandleInterceptorSelected(GameObject interceptorObj)
        {
            _followTarget = interceptorObj.transform;
            StartCoroutine(TransitionToInterceptor());
        }

        private void HandleInterceptorDetonated()
        {
            StartCoroutine(TransitionToPanoramic());
        }

        private IEnumerator TransitionToInterceptor()
        {
            _isTransitioning = true;
            _isFollowing = false;

            Vector3 startPos = transform.position;
            Quaternion startRot = transform.rotation;
            float elapsed = 0f;

            while (elapsed < transitionDuration && _followTarget != null)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.SmoothStep(0f, 1f, elapsed / transitionDuration);

                transform.position = Vector3.Lerp(startPos, _followTarget.position, t);
                transform.rotation = Quaternion.Slerp(startRot, _followTarget.rotation, t);

                yield return null;
            }

            _isFollowing = true;
            _isTransitioning = false;
        }

        private IEnumerator TransitionToPanoramic()
        {
            _isTransitioning = true;
            _isFollowing = false;
            _followTarget = null;

            Vector3 startPos = transform.position;
            Quaternion startRot = transform.rotation;

            Quaternion orbitRot = Quaternion.Euler(0f, _panoramicOrbitAngle, 0f);
            Vector3 targetPos = orbitRot * panoramicPosition;
            Quaternion targetRot = Quaternion.LookRotation((Vector3.up * 5f - targetPos).normalized);

            float elapsed = 0f;

            while (elapsed < transitionDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.SmoothStep(0f, 1f, elapsed / transitionDuration);

                transform.position = Vector3.Lerp(startPos, targetPos, t);
                transform.rotation = Quaternion.Slerp(startRot, targetRot, t);

                yield return null;
            }

            _isTransitioning = false;

            if (GameManager.Instance != null)
                GameManager.Instance.ExitInterceptorFlight();
        }

        private void SnapToPanoramic()
        {
            Quaternion orbitRot = Quaternion.Euler(0f, _panoramicOrbitAngle, 0f);
            transform.position = orbitRot * panoramicPosition;
            transform.LookAt(Vector3.up * 5f);
            _isFollowing = false;
        }
    }
}
