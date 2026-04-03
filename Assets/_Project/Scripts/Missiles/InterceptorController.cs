using UnityEngine;
using IronDome.Core;
using IronDome.Data;

namespace IronDome.Missiles
{
    public enum InterceptorState
    {
        Inactive,
        Launching,
        Orbiting,
        PlayerControlled
    }

    public class InterceptorController : MonoBehaviour
    {
        [SerializeField] private InterceptorConfig config;

        private InterceptorState _state = InterceptorState.Inactive;
        private Vector3 _cityCenter;
        private float _orbitAngle;
        private Vector3 _launchStartPos;
        private float _launchTimer;
        private float _distanceFlown;
        private Vector2 _joystickInput;
        private BallisticMissile _lockedTarget;

        public InterceptorState State => _state;
        public InterceptorConfig Config => config;
        public BallisticMissile LockedTarget => _lockedTarget;

        private void Awake()
        {
            if (config == null)
            {
                #if UNITY_EDITOR
                config = UnityEditor.AssetDatabase.LoadAssetAtPath<InterceptorConfig>(
                    "Assets/_Project/ScriptableObjects/MissileConfigs/DefaultInterceptor.asset");
                #endif
            }
            if (config == null)
                config = Resources.Load<InterceptorConfig>("DefaultInterceptor");
            if (config == null)
            {
                config = ScriptableObject.CreateInstance<InterceptorConfig>();
                Debug.LogWarning("[InterceptorController] No InterceptorConfig found, using runtime defaults.");
            }
        }

        public void Initialize(Vector3 cityCenter, float startAngle)
        {
            _cityCenter = cityCenter;
            _orbitAngle = startAngle;
            _distanceFlown = 0f;
        }

        public void StartOrbiting()
        {
            _state = InterceptorState.Orbiting;
            SnapToOrbitPosition();
        }

        public void StartLaunch(Vector3 launcherPosition)
        {
            _state = InterceptorState.Launching;
            _launchStartPos = launcherPosition;
            _launchTimer = 0f;
            transform.position = launcherPosition;
        }

        public void ActivatePlayerControl()
        {
            _state = InterceptorState.PlayerControlled;
            _distanceFlown = 0f;
            _joystickInput = Vector2.zero;
        }

        public void SetJoystickInput(Vector2 input)
        {
            _joystickInput = input;
        }

        public void Detonate()
        {
            if (_state != InterceptorState.PlayerControlled) return;

            _state = InterceptorState.Inactive;
            GameEvents.InterceptorDetonated();
            GameEvents.InterceptorUsed();
            gameObject.SetActive(false);
        }

        public void ReturnToInactive()
        {
            _state = InterceptorState.Inactive;
            gameObject.SetActive(false);
        }

        private void Update()
        {
            switch (_state)
            {
                case InterceptorState.Launching:
                    UpdateLaunch();
                    break;
                case InterceptorState.Orbiting:
                    UpdateOrbit();
                    break;
                case InterceptorState.PlayerControlled:
                    UpdatePlayerFlight();
                    break;
            }
        }

        private void UpdateLaunch()
        {
            _launchTimer += Time.deltaTime;
            float t = Mathf.Clamp01(_launchTimer / config.launchArcDuration);
            float smoothT = Mathf.SmoothStep(0f, 1f, t);

            Vector3 orbitPos = CalculateOrbitPosition();
            Vector3 midPoint = Vector3.Lerp(_launchStartPos, orbitPos, 0.5f);
            midPoint.y = Mathf.Max(orbitPos.y + 5f, _launchStartPos.y + 10f);

            Vector3 a = Vector3.Lerp(_launchStartPos, midPoint, smoothT);
            Vector3 b = Vector3.Lerp(midPoint, orbitPos, smoothT);
            transform.position = Vector3.Lerp(a, b, smoothT);

            Vector3 direction = (b - a).normalized;
            if (direction.sqrMagnitude > 0.001f)
                transform.rotation = Quaternion.LookRotation(direction);

            if (t >= 1f)
            {
                _state = InterceptorState.Orbiting;
            }
        }

        private void UpdateOrbit()
        {
            _orbitAngle += config.orbitSpeed * Time.deltaTime;
            if (_orbitAngle > 360f) _orbitAngle -= 360f;

            SnapToOrbitPosition();

            Vector3 tangent = Vector3.Cross(Vector3.up, transform.position - _cityCenter).normalized;
            if (tangent.sqrMagnitude > 0.001f)
                transform.rotation = Quaternion.LookRotation(tangent);
        }

        private void UpdatePlayerFlight()
        {
            float pitchInput = -_joystickInput.y * config.turnSpeed * Time.deltaTime;
            float yawInput = _joystickInput.x * config.turnSpeed * Time.deltaTime;
            transform.Rotate(pitchInput, yawInput, 0f, Space.Self);

            _lockedTarget = FindBestTarget();
            if (_lockedTarget != null)
            {
                Vector3 dirToTarget = (_lockedTarget.transform.position - transform.position).normalized;
                Quaternion aimRot = Quaternion.LookRotation(dirToTarget);
                int wave = GameManager.Instance != null ? GameManager.Instance.CurrentWave : 0;
                float strength = Mathf.Max(
                    config.aimAssistMinStrength,
                    config.aimAssistStrength - wave * config.aimAssistDecayPerWave
                );
                transform.rotation = Quaternion.Slerp(transform.rotation, aimRot, strength * Time.deltaTime * 5f);
            }

            transform.position += transform.forward * config.flightSpeed * Time.deltaTime;
            _distanceFlown += config.flightSpeed * Time.deltaTime;

            if (_distanceFlown >= config.maxFlightDistance)
                Detonate();
        }

        private BallisticMissile FindBestTarget()
        {
            BallisticMissile best = null;
            float bestDist = float.MaxValue;
            float coneAngleCos = Mathf.Cos(config.aimAssistConeAngle * Mathf.Deg2Rad);

            foreach (var missile in BallisticMissile.ActiveMissiles)
            {
                if (missile == null) continue;

                Vector3 toMissile = missile.transform.position - transform.position;
                float dist = toMissile.magnitude;

                if (dist > config.aimAssistRange) continue;

                float dot = Vector3.Dot(transform.forward, toMissile.normalized);
                if (dot < coneAngleCos) continue;

                if (dist < bestDist)
                {
                    bestDist = dist;
                    best = missile;
                }
            }

            return best;
        }

        private void SnapToOrbitPosition()
        {
            transform.position = CalculateOrbitPosition();
        }

        private Vector3 CalculateOrbitPosition()
        {
            float rad = _orbitAngle * Mathf.Deg2Rad;
            return _cityCenter + new Vector3(
                Mathf.Sin(rad) * config.orbitRadius,
                config.orbitAltitude,
                Mathf.Cos(rad) * config.orbitRadius
            );
        }

        private void OnTriggerEnter(Collider other)
        {
            if (_state != InterceptorState.PlayerControlled) return;

            if (other.gameObject.layer == LayerMask.NameToLayer("BallisticMissile"))
            {
                if (ExplosionManager.Instance != null)
                    ExplosionManager.Instance.SpawnInterceptionExplosion(transform.position);

                _state = InterceptorState.Inactive;
                GameEvents.InterceptorDetonated();
                GameEvents.InterceptorUsed();
                gameObject.SetActive(false);
            }
        }
    }
}
