using System;
using UnityEngine;

namespace IronDome.Core
{
    /// <summary>
    /// Central event bus for cross-system communication.
    /// All game-wide events are declared here to avoid circular dependencies.
    /// </summary>
    public static class GameEvents
    {
        // Game State
        public static event Action<GameState> OnGameStateChanged;
        public static void GameStateChanged(GameState newState) => OnGameStateChanged?.Invoke(newState);

        // Missiles
        public static event Action<int> OnMissileIntercepted;
        public static void MissileIntercepted(int scoreValue) => OnMissileIntercepted?.Invoke(scoreValue);

        public static event Action OnCityHit;
        public static void CityHit() => OnCityHit?.Invoke();

        // Interceptors
        public static event Action<GameObject> OnInterceptorSelected;
        public static void InterceptorSelected(GameObject interceptor) => OnInterceptorSelected?.Invoke(interceptor);

        public static event Action OnInterceptorDetonated;
        public static void InterceptorDetonated() => OnInterceptorDetonated?.Invoke();

        public static event Action OnInterceptorUsed;
        public static void InterceptorUsed() => OnInterceptorUsed?.Invoke();

        public static event Action OnInterceptorReplaced;
        public static void InterceptorReplaced() => OnInterceptorReplaced?.Invoke();

        // Waves
        public static event Action<int> OnWaveStarted;
        public static void WaveStarted(int waveNumber) => OnWaveStarted?.Invoke(waveNumber);

        public static event Action<int> OnWaveCompleted;
        public static void WaveCompleted(int waveNumber) => OnWaveCompleted?.Invoke(waveNumber);

        // Score
        public static event Action<int, int> OnScoreChanged;
        public static void ScoreChanged(int currentScore, int streak) => OnScoreChanged?.Invoke(currentScore, streak);

        public static event Action<int> OnNewHighScore;
        public static void NewHighScore(int score) => OnNewHighScore?.Invoke(score);

        // Alert
        public static event Action OnAlertStarted;
        public static void AlertStarted() => OnAlertStarted?.Invoke();

        public static event Action OnAlertFinished;
        public static void AlertFinished() => OnAlertFinished?.Invoke();
    }
}
