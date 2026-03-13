using UnityEngine;

namespace IronDome.Core
{
    public class ScoreManager : MonoBehaviour
    {
        private const string HighScoreKey = "IronDome_HighScore";
        private const string HighWaveKey = "IronDome_HighWave";

        private int _currentScore;
        private int _streak;
        private int _highScore;
        private int _highWave;

        public int CurrentScore => _currentScore;
        public int Streak => _streak;
        public int HighScore => _highScore;
        public int HighWave => _highWave;

        private void Awake()
        {
            _highScore = PlayerPrefs.GetInt(HighScoreKey, 0);
            _highWave = PlayerPrefs.GetInt(HighWaveKey, 0);
        }

        private void OnEnable()
        {
            GameEvents.OnMissileIntercepted += HandleMissileIntercepted;
            GameEvents.OnGameStateChanged += HandleGameStateChanged;
        }

        private void OnDisable()
        {
            GameEvents.OnMissileIntercepted -= HandleMissileIntercepted;
            GameEvents.OnGameStateChanged -= HandleGameStateChanged;
        }

        private void HandleMissileIntercepted(int baseScore)
        {
            _streak++;
            int streakMultiplier = Mathf.Min(_streak, 5);
            int totalScore = baseScore * streakMultiplier;
            _currentScore += totalScore;

            GameEvents.ScoreChanged(_currentScore, _streak);
        }

        private void HandleGameStateChanged(GameState state)
        {
            if (state == GameState.GameOver)
            {
                SaveHighScore();
            }

            if (state == GameState.InterceptorFlight)
            {
                // Don't reset streak on entering flight
            }
            else if (state == GameState.Playing)
            {
                // Streak resets when returning to panoramic without interception
            }
        }

        public void BreakStreak()
        {
            _streak = 0;
        }

        public void ResetScore()
        {
            _currentScore = 0;
            _streak = 0;
        }

        private void SaveHighScore()
        {
            int currentWave = GameManager.Instance != null ? GameManager.Instance.CurrentWave : 0;

            if (_currentScore > _highScore)
            {
                _highScore = _currentScore;
                PlayerPrefs.SetInt(HighScoreKey, _highScore);
                GameEvents.NewHighScore(_highScore);
            }

            if (currentWave > _highWave)
            {
                _highWave = currentWave;
                PlayerPrefs.SetInt(HighWaveKey, _highWave);
            }

            PlayerPrefs.Save();
        }
    }
}
