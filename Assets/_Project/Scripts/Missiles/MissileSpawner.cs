using System.Collections;
using UnityEngine;
using IronDome.Core;
using IronDome.Data;

namespace IronDome.Missiles
{
    public class MissileSpawner : MonoBehaviour
    {
        [Header("Configuration")]
        [SerializeField] private DifficultyConfig difficultyConfig;
        [SerializeField] private MissileConfig missileConfig;

        [Header("Spawn Settings")]
        [SerializeField] private float spawnDistance = 100f;
        [SerializeField] private float spawnHeight = 65f;
        [SerializeField] private Vector3 cityCenter = Vector3.zero;
        [SerializeField] private float cityTargetRadius = 5f;

        [Header("Spawn Direction")]
        [Tooltip("Base compass angle missiles come from in degrees (0 = +Z direction)")]
        [SerializeField] private float spawnDirectionAngle = 0f;
        [Tooltip("Random horizontal spread applied to each missile (+/- degrees)")]
        [SerializeField] private float horizontalSpreadAngle = 40f;

        [Header("References")]
        [SerializeField] private ObjectPool missilePool;

        private int _currentWave;
        private int _missilesRemainingInWave;
        private int _missilesActiveInWave;
        private bool _isSpawning;

        private void Awake()
        {
            if (missilePool == null)
                missilePool = GetComponent<ObjectPool>();
            if (missilePool == null)
                missilePool = FindAnyObjectByType<ObjectPool>();

            if (difficultyConfig == null)
            {
                #if UNITY_EDITOR
                difficultyConfig = UnityEditor.AssetDatabase.LoadAssetAtPath<DifficultyConfig>(
                    "Assets/_Project/ScriptableObjects/DifficultyConfigs/DefaultDifficulty.asset");
                #endif
            }
            if (difficultyConfig == null)
            {
                Debug.LogError("[MissileSpawner] No DifficultyConfig assigned! Missiles will not spawn.");
            }
        }

        private void OnEnable()
        {
            GameEvents.OnWaveStarted += HandleWaveStarted;
            GameEvents.OnMissileIntercepted += HandleMissileDestroyed;
            GameEvents.OnCityHit += HandleMissileDestroyed;
            GameEvents.OnGameStateChanged += HandleGameStateChanged;
        }

        private void OnDisable()
        {
            GameEvents.OnWaveStarted -= HandleWaveStarted;
            GameEvents.OnMissileIntercepted -= HandleMissileDestroyed;
            GameEvents.OnCityHit -= HandleMissileDestroyed;
            GameEvents.OnGameStateChanged -= HandleGameStateChanged;
        }

        private void HandleGameStateChanged(GameState state)
        {
            if (state == GameState.GameOver || state == GameState.MainMenu)
            {
                StopAllCoroutines();
                _isSpawning = false;
                if (missilePool != null)
                    missilePool.ReturnAll();
            }
        }

        private void HandleWaveStarted(int waveNumber)
        {
            _currentWave = waveNumber;
            StartCoroutine(SpawnWave());
        }

        private void HandleMissileDestroyed(int _) => MissileFinished();
        private void HandleMissileDestroyed() => MissileFinished();

        private void MissileFinished()
        {
            _missilesActiveInWave--;
            if (_missilesActiveInWave <= 0 && _missilesRemainingInWave <= 0)
            {
                GameEvents.WaveCompleted(_currentWave);
            }
        }

        private IEnumerator SpawnWave()
        {
            WaveConfig wave = difficultyConfig.GetWave(_currentWave);

            int missileCount;
            float speedMultiplier;
            float spawnInterval;
            float angleRange;

            if (wave != null)
            {
                missileCount = wave.missileCount;
                speedMultiplier = wave.speedMultiplier;
                spawnInterval = wave.spawnInterval;
                angleRange = wave.approachAngleRange;
                yield return new WaitForSeconds(wave.waveStartDelay);
            }
            else
            {
                int endlessWave = _currentWave - difficultyConfig.DefinedWaveCount;
                missileCount = Mathf.Min(
                    3 + endlessWave * difficultyConfig.endlessMissileIncrement,
                    difficultyConfig.maxMissilesPerWave
                );
                speedMultiplier = 1f + endlessWave * difficultyConfig.endlessSpeedIncrement;
                spawnInterval = Mathf.Max(1f, 3f - endlessWave * 0.2f);
                angleRange = Mathf.Min(60f, 10f + endlessWave * 5f);
                yield return new WaitForSeconds(1.5f);
            }

            _missilesRemainingInWave = missileCount;
            _missilesActiveInWave = 0;
            _isSpawning = true;

            for (int i = 0; i < missileCount; i++)
            {
                SpawnMissile(speedMultiplier, angleRange);
                _missilesRemainingInWave--;
                _missilesActiveInWave++;

                if (i < missileCount - 1)
                    yield return new WaitForSeconds(spawnInterval);
            }

            _isSpawning = false;
        }

        private void SpawnMissile(float speedMultiplier, float angleRange)
        {
            float spread = Random.Range(-horizontalSpreadAngle, horizontalSpreadAngle);
            float rad = (spawnDirectionAngle + spread) * Mathf.Deg2Rad;

            Vector3 spawnPos = new Vector3(
                Mathf.Sin(rad) * spawnDistance,
                spawnHeight,
                Mathf.Cos(rad) * spawnDistance
            );

            Vector3 targetPos = cityCenter + new Vector3(
                Random.Range(-cityTargetRadius, cityTargetRadius),
                0f,
                Random.Range(-cityTargetRadius, cityTargetRadius)
            );

            Quaternion spawnRotation = Quaternion.LookRotation((targetPos - spawnPos).normalized);
            GameObject missileObj = missilePool.Get(spawnPos, spawnRotation);

            if (missileObj.TryGetComponent<BallisticMissile>(out var missile))
            {
                missile.Initialize(targetPos, speedMultiplier, missilePool);
            }
        }
    }
}
