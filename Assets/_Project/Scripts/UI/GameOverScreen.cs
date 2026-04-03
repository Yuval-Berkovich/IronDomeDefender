using UnityEngine;
using TMPro;
using UnityEngine.UI;
using IronDome.Core;

namespace IronDome.UI
{
    public class GameOverScreen : MonoBehaviour
    {
        [Header("Text Elements")]
        [SerializeField] private TextMeshProUGUI finalScoreText;
        [SerializeField] private TextMeshProUGUI highScoreText;
        [SerializeField] private TextMeshProUGUI waveReachedText;
        [SerializeField] private TextMeshProUGUI newHighScoreText;

        [Header("Buttons")]
        [SerializeField] private Button playAgainButton;
        [SerializeField] private Button mainMenuButton;

        [Header("References")]
        [SerializeField] private ScoreManager scoreManager;

        private void OnEnable()
        {
            if (playAgainButton != null) playAgainButton.onClick.AddListener(OnPlayAgain);
            if (mainMenuButton != null) mainMenuButton.onClick.AddListener(OnMainMenu);
            GameEvents.OnGameStateChanged += HandleGameStateChanged;

            if (GameManager.Instance != null && GameManager.Instance.CurrentState == GameState.GameOver)
                UpdateDisplay();
        }

        private void OnDisable()
        {
            if (playAgainButton != null) playAgainButton.onClick.RemoveListener(OnPlayAgain);
            if (mainMenuButton != null) mainMenuButton.onClick.RemoveListener(OnMainMenu);
            GameEvents.OnGameStateChanged -= HandleGameStateChanged;
        }

        private void HandleGameStateChanged(GameState state)
        {
            if (state == GameState.GameOver)
                UpdateDisplay();
        }

        private void UpdateDisplay()
        {
            if (scoreManager == null)
                scoreManager = FindAnyObjectByType<ScoreManager>();

            if (scoreManager == null) return;

            if (finalScoreText != null)
                finalScoreText.text = scoreManager.CurrentScore.ToString("N0");

            if (highScoreText != null)
                highScoreText.text = $"BEST: {scoreManager.HighScore:N0}";

            if (waveReachedText != null)
            {
                int wave = GameManager.Instance != null ? GameManager.Instance.CurrentWave + 1 : 0;
                waveReachedText.text = $"WAVE {wave}";
            }

            if (newHighScoreText != null)
                newHighScoreText.gameObject.SetActive(scoreManager.CurrentScore >= scoreManager.HighScore && scoreManager.CurrentScore > 0);
        }

        private void OnPlayAgain()
        {
            if (GameManager.Instance != null)
                GameManager.Instance.StartGame();
        }

        private void OnMainMenu()
        {
            if (GameManager.Instance != null)
                GameManager.Instance.ReturnToMenu();
        }
    }
}
