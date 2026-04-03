using UnityEngine;
using IronDome.Core;

namespace IronDome.Missiles
{
    public class ExplosionManager : MonoBehaviour
    {
        [SerializeField] private GameObject interceptionExplosionPrefab;
        [SerializeField] private GameObject cityHitExplosionPrefab;
        [SerializeField] private int poolSize = 5;

        private GameObject[] _interceptionPool;
        private GameObject[] _cityHitPool;
        private int _interceptionIndex;
        private int _cityHitIndex;

        public static ExplosionManager Instance { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;

            InitPools();
        }

        private void InitPools()
        {
            _interceptionPool = new GameObject[poolSize];
            _cityHitPool = new GameObject[poolSize];

            for (int i = 0; i < poolSize; i++)
            {
                if (interceptionExplosionPrefab != null)
                {
                    _interceptionPool[i] = Instantiate(interceptionExplosionPrefab, transform);
                    _interceptionPool[i].SetActive(false);
                }

                if (cityHitExplosionPrefab != null)
                {
                    _cityHitPool[i] = Instantiate(cityHitExplosionPrefab, transform);
                    _cityHitPool[i].SetActive(false);
                }
            }
        }

        public void SpawnInterceptionExplosion(Vector3 position)
        {
            SpawnFromPool(_interceptionPool, ref _interceptionIndex, position);
        }

        public void SpawnCityHitExplosion(Vector3 position)
        {
            SpawnFromPool(_cityHitPool, ref _cityHitIndex, position);

            var camController = FindAnyObjectByType<CameraSystem.CameraController>();
            if (camController != null)
                camController.ScreenShake(0.4f, 0.5f);
        }

        private void SpawnFromPool(GameObject[] pool, ref int index, Vector3 position)
        {
            if (pool == null || pool.Length == 0) return;

            var obj = pool[index % pool.Length];
            index = (index + 1) % pool.Length;

            if (obj == null) return;

            obj.transform.position = position;
            obj.SetActive(false);
            obj.SetActive(true);

            var ps = obj.GetComponent<ParticleSystem>();
            if (ps != null)
                ps.Play();
        }
    }
}
