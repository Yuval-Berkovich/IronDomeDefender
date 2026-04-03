using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using IronDome.Core;

namespace IronDome.UI
{
    public class MainMenuScreen : MonoBehaviour
    {
        [Header("Text Elements")]
        [SerializeField] private TextMeshProUGUI titleText;
        [SerializeField] private TextMeshProUGUI tapToPlayText;
        [SerializeField] private TextMeshProUGUI highScoreText;

        [Header("Pulse Settings")]
        [SerializeField] private float pulseSpeed = 1.5f;
        [SerializeField] private float pulseMinAlpha = 0.3f;

        [Header("References")]
        [SerializeField] private ScoreManager scoreManager;

        private bool _isActive;
        private bool _waitingForTap;

        private void OnEnable()
        {
            GameEvents.OnGameStateChanged += HandleGameStateChanged;

            if (GameManager.Instance != null && GameManager.Instance.CurrentState == GameState.MainMenu)
            {
                _isActive = true;
                _waitingForTap = true;
                UpdateHighScoreDisplay();
            }
        }

        private void OnDisable()
        {
            GameEvents.OnGameStateChanged -= HandleGameStateChanged;
        }

        private void HandleGameStateChanged(GameState state)
        {
            _isActive = state == GameState.MainMenu;

            if (_isActive)
            {
                UpdateHighScoreDisplay();
                _waitingForTap = true;
            }
            else
            {
                _waitingForTap = false;
            }
        }

        private void Update()
        {
            if (!_isActive) return;

            PulseTapText();

            if (_waitingForTap && WasTapPerformed())
            {
                _waitingForTap = false;
                if (GameManager.Instance != null)
                    GameManager.Instance.StartGame();
            }
        }

        private void PulseTapText()
        {
            if (tapToPlayText == null) return;

            Color c = tapToPlayText.color;
            float alpha = Mathf.Lerp(pulseMinAlpha, 1f, (Mathf.Sin(Time.time * pulseSpeed * Mathf.PI) + 1f) * 0.5f);
            c.a = alpha;
            tapToPlayText.color = c;
        }

        private bool WasTapPerformed()
        {
            var mouse = Mouse.current;
            if (mouse != null && mouse.leftButton.wasPressedThisFrame)
                return true;

            var touchscreen = Touchscreen.current;
            if (touchscreen != null && touchscreen.primaryTouch.press.wasPressedThisFrame)
                return true;

            return false;
        }

        private void UpdateHighScoreDisplay()
        {
            if (highScoreText == null || scoreManager == null) return;

            int highScore = scoreManager.HighScore;
            highScoreText.text = highScore > 0 ? $"HIGH SCORE: {highScore:N0}" : "";
        }
    }
}
