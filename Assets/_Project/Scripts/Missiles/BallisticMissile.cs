using System.Collections.Generic;
using UnityEngine;
using IronDome.Core;
using IronDome.Data;

namespace IronDome.Missiles
{
    public class BallisticMissile : MonoBehaviour
    {
        public static readonly HashSet<BallisticMissile> ActiveMissiles = new();

        [SerializeField] private MissileConfig config;

        private Vector3 _targetPosition;
        private float _currentSpeed;
        private bool _isActive;
        private ObjectPool _pool;

        private void Awake()
        {
            if (config == null)
            {
                #if UNITY_EDITOR
                config = UnityEditor.AssetDatabase.LoadAssetAtPath<MissileConfig>(
                    "Assets/_Project/ScriptableObjects/MissileConfigs/DefaultMissile.asset");
                #endif
            }
            if (config == null)
                config = Resources.Load<MissileConfig>("DefaultMissile");
            if (config == null)
            {
                config = ScriptableObject.CreateInstance<MissileConfig>();
                Debug.LogWarning("[BallisticMissile] No MissileConfig found, using runtime defaults.");
            }
        }

        private void OnEnable()
        {
            ActiveMissiles.Add(this);
        }

        public void Initialize(Vector3 target, float speedMultiplier, ObjectPool pool)
        {
            _targetPosition = target;
            _currentSpeed = config.speed * speedMultiplier;
            _pool = pool;
            _isActive = true;
        }

        private void Update()
        {
            if (!_isActive) return;

            Vector3 direction = (_targetPosition - transform.position).normalized;
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, config.rotationSpeed * Time.deltaTime);

            transform.position = Vector3.MoveTowards(
                transform.position,
                _targetPosition,
                _currentSpeed * Time.deltaTime
            );

            if (Vector3.Distance(transform.position, _targetPosition) < 1f)
            {
                HitCity();
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!_isActive) return;

            if (other.gameObject.layer == LayerMask.NameToLayer("Interceptor"))
            {
                Intercepted();
            }
        }

        private void Intercepted()
        {
            _isActive = false;
            if (ExplosionManager.Instance != null)
                ExplosionManager.Instance.SpawnInterceptionExplosion(transform.position);
            GameEvents.MissileIntercepted(config.scoreValue);
            ReturnToPool();
        }

        private void HitCity()
        {
            _isActive = false;
            if (ExplosionManager.Instance != null)
                ExplosionManager.Instance.SpawnCityHitExplosion(transform.position);
            GameEvents.CityHit();
            ReturnToPool();
        }

        private void ReturnToPool()
        {
            _isActive = false;
            if (_pool != null)
                _pool.Return(gameObject);
            else
                gameObject.SetActive(false);
        }

        private void OnDisable()
        {
            _isActive = false;
            ActiveMissiles.Remove(this);
        }
    }
}
