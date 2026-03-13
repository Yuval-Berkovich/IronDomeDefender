using UnityEngine;
using IronDome.Core;
using IronDome.Data;

namespace IronDome.Missiles
{
    public class BallisticMissile : MonoBehaviour
    {
        [SerializeField] private MissileConfig config;

        private Vector3 _targetPosition;
        private float _currentSpeed;
        private bool _isActive;
        private ObjectPool _pool;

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
            GameEvents.MissileIntercepted(config.scoreValue);
            ReturnToPool();
        }

        private void HitCity()
        {
            _isActive = false;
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
        }
    }
}
