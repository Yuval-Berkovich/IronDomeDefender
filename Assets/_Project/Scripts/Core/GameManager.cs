using UnityEngine;
using IronDome.Data;

namespace IronDome.Core
{
    public class GameManager : MonoBehaviour
    {
        [Header("Configuration")]
        [SerializeField] private DifficultyConfig difficultyConfig;

        [Header("References")]
        [SerializeField] private ScoreManager scoreManager;

        private GameState _currentState = GameState.MainMenu;
        private int _currentWave;

        public GameState CurrentState => _currentState;
        public DifficultyConfig Difficulty => difficultyConfig;
        public int CurrentWave => _currentWave;

        public static GameManager Instance { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;

            if (scoreManager == null)
                scoreManager = GetComponent<ScoreManager>();
            if (scoreManager == null)
                scoreManager = FindAnyObjectByType<ScoreManager>();
        }

        private void OnEnable()
        {
            GameEvents.OnCityHit += HandleCityHit;
            GameEvents.OnAlertFinished += HandleAlertFinished;
            GameEvents.OnWaveCompleted += HandleWaveCompleted;
        }

        private void OnDisable()
        {
            GameEvents.OnCityHit -= HandleCityHit;
            GameEvents.OnAlertFinished -= HandleAlertFinished;
            GameEvents.OnWaveCompleted -= HandleWaveCompleted;
        }

        private void Start()
        {
            _currentState = GameState.None;
            SetState(GameState.MainMenu);
        }

        public void StartGame()
        {
            _currentWave = 0;
            if (scoreManager != null)
                scoreManager.ResetScore();
            SetState(GameState.AlertSequence);
        }

        public void ReturnToMenu()
        {
            SetState(GameState.MainMenu);
        }

        public void EnterInterceptorFlight()
        {
            SetState(GameState.InterceptorFlight);
        }

        public void ExitInterceptorFlight()
        {
            if (_currentState == GameState.InterceptorFlight)
                SetState(GameState.Playing);
        }

        private void HandleCityHit()
        {
            SetState(GameState.GameOver);
        }

        private void HandleAlertFinished()
        {
            StartNextWave();
            SetState(GameState.Playing);
        }

        private void HandleWaveCompleted(int completedWave)
        {
            _currentWave++;
            StartNextWave();
        }

        private void StartNextWave()
        {
            GameEvents.WaveStarted(_currentWave);
        }

        private void SetState(GameState newState)
        {
            if (_currentState == newState) return;
            _currentState = newState;
            GameEvents.GameStateChanged(newState);
        }
    }
}
