using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using IronDome.Core;
using IronDome.Data;

namespace IronDome.Missiles
{
    public class InterceptorManager : MonoBehaviour
    {
        [Header("Configuration")]
        [SerializeField] private InterceptorConfig interceptorConfig;
        [SerializeField] private int activeInterceptorCount = 4;

        [Header("Scene References")]
        [SerializeField] private GameObject interceptorPrefab;
        [SerializeField] private Transform[] launcherPositions;
        [SerializeField] private Vector3 cityCenter = Vector3.zero;

        private readonly List<InterceptorController> _orbitingInterceptors = new();
        private readonly List<InterceptorController> _allInterceptors = new();
        private InterceptorController _playerControlled;
        private int _nextLauncherIndex;

        public InterceptorController PlayerControlledInterceptor => _playerControlled;

        private void Awake()
        {
            if (interceptorPrefab == null)
                interceptorPrefab = Resources.Load<GameObject>("Interceptor");
            if (interceptorPrefab == null)
            {
                var prefabPath = "Assets/_Project/Prefabs/Missiles/Interceptor.prefab";
                #if UNITY_EDITOR
                interceptorPrefab = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
                #endif
            }

            if (launcherPositions == null || launcherPositions.Length == 0)
            {
                var launcher1 = GameObject.Find("Launcher_1");
                var launcher2 = GameObject.Find("Launcher_2");
                var launchers = new List<Transform>();
                if (launcher1 != null) launchers.Add(launcher1.transform);
                if (launcher2 != null) launchers.Add(launcher2.transform);
                if (launchers.Count > 0)
                    launcherPositions = launchers.ToArray();
            }
        }

        private void OnEnable()
        {
            GameEvents.OnGameStateChanged += HandleGameStateChanged;
            GameEvents.OnInterceptorUsed += HandleInterceptorUsed;
            GameEvents.OnAlertFinished += HandleAlertFinished;
        }

        private void OnDisable()
        {
            GameEvents.OnGameStateChanged -= HandleGameStateChanged;
            GameEvents.OnInterceptorUsed -= HandleInterceptorUsed;
            GameEvents.OnAlertFinished -= HandleAlertFinished;
        }

        private void HandleGameStateChanged(GameState state)
        {
            if (state == GameState.MainMenu || state == GameState.GameOver)
            {
                StopAllCoroutines();
                DeactivateAll();
            }
        }

        private void HandleAlertFinished()
        {
            StartCoroutine(LaunchInitialInterceptors());
        }

        private void HandleInterceptorUsed()
        {
            if (_playerControlled != null)
            {
                _orbitingInterceptors.Remove(_playerControlled);
                _playerControlled = null;
            }

            StartCoroutine(LaunchReplacement());
        }

        public bool TrySelectInterceptor(InterceptorController interceptor)
        {
            if (interceptor.State != InterceptorState.Orbiting) return false;
            if (_playerControlled != null) return false;

            _playerControlled = interceptor;
            _orbitingInterceptors.Remove(interceptor);
            interceptor.ActivatePlayerControl();

            GameEvents.InterceptorSelected(interceptor.gameObject);

            if (GameManager.Instance != null)
                GameManager.Instance.EnterInterceptorFlight();

            return true;
        }

        public void SetPlayerJoystickInput(Vector2 input)
        {
            if (_playerControlled != null)
                _playerControlled.SetJoystickInput(input);
        }

        public void DetonatePlayerInterceptor()
        {
            if (_playerControlled != null)
            {
                var scoreManager = GameManager.Instance?.GetComponent<ScoreManager>()
                    ?? FindAnyObjectByType<ScoreManager>();
                if (scoreManager != null)
                    scoreManager.BreakStreak();

                _playerControlled.Detonate();
            }
        }

        private IEnumerator LaunchInitialInterceptors()
        {
            float angleStep = 360f / activeInterceptorCount;

            for (int i = 0; i < activeInterceptorCount; i++)
            {
                float angle = i * angleStep;
                InterceptorController interceptor = GetOrCreateInterceptor();
                interceptor.Initialize(cityCenter, angle);
                interceptor.gameObject.SetActive(true);

                Vector3 launchPos = GetNextLauncherPosition();
                interceptor.StartLaunch(launchPos);
                _orbitingInterceptors.Add(interceptor);

                yield return new WaitForSeconds(0.3f);
            }
        }

        private IEnumerator LaunchReplacement()
        {
            yield return new WaitForSeconds(interceptorConfig.replacementDelay);

            if (GameManager.Instance != null &&
                (GameManager.Instance.CurrentState == GameState.GameOver ||
                 GameManager.Instance.CurrentState == GameState.MainMenu))
                yield break;

            float angle = FindLargestOrbitGap();
            InterceptorController interceptor = GetOrCreateInterceptor();
            interceptor.Initialize(cityCenter, angle);
            interceptor.gameObject.SetActive(true);

            Vector3 launchPos = GetNextLauncherPosition();
            interceptor.StartLaunch(launchPos);
            _orbitingInterceptors.Add(interceptor);

            GameEvents.InterceptorReplaced();
        }

        private float FindLargestOrbitGap()
        {
            if (_orbitingInterceptors.Count == 0) return 0f;
            return Random.Range(0f, 360f);
        }

        private Vector3 GetNextLauncherPosition()
        {
            if (launcherPositions == null || launcherPositions.Length == 0)
                return cityCenter + new Vector3(5f, 0f, -10f);

            Vector3 pos = launcherPositions[_nextLauncherIndex].position;
            _nextLauncherIndex = (_nextLauncherIndex + 1) % launcherPositions.Length;
            return pos;
        }

        private InterceptorController GetOrCreateInterceptor()
        {
            foreach (var interceptor in _allInterceptors)
            {
                if (interceptor.State == InterceptorState.Inactive && !interceptor.gameObject.activeSelf)
                    return interceptor;
            }

            var obj = Instantiate(interceptorPrefab, transform);
            var controller = obj.GetComponent<InterceptorController>();
            _allInterceptors.Add(controller);
            return controller;
        }

        private void DeactivateAll()
        {
            _playerControlled = null;
            _orbitingInterceptors.Clear();
            foreach (var interceptor in _allInterceptors)
            {
                interceptor.ReturnToInactive();
            }
        }
    }
}
