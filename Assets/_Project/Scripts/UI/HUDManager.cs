using System.Collections;
using UnityEngine;
using TMPro;
using IronDome.Core;

namespace IronDome.UI
{
    public class HUDManager : MonoBehaviour
    {
        [Header("Score")]
        [SerializeField] private TextMeshProUGUI scoreText;
        [SerializeField] private float scoreCountUpSpeed = 50f;

        [Header("Wave")]
        [SerializeField] private TextMeshProUGUI waveText;
        [SerializeField] private float waveFadeInDuration = 0.3f;
        [SerializeField] private float waveDisplayDuration = 2f;
        [SerializeField] private float waveFadeOutDuration = 0.5f;

        [Header("Streak")]
        [SerializeField] private TextMeshProUGUI streakText;

        private int _displayedScore;
        private int _targetScore;
        private Coroutine _waveCoroutine;

        private void OnEnable()
        {
            GameEvents.OnScoreChanged += HandleScoreChanged;
            GameEvents.OnWaveStarted += HandleWaveStarted;
            GameEvents.OnGameStateChanged += HandleGameStateChanged;
        }

        private void OnDisable()
        {
            GameEvents.OnScoreChanged -= HandleScoreChanged;
            GameEvents.OnWaveStarted -= HandleWaveStarted;
            GameEvents.OnGameStateChanged -= HandleGameStateChanged;
        }

        private void HandleGameStateChanged(GameState state)
        {
            if (state == GameState.Playing || state == GameState.AlertSequence)
            {
                _displayedScore = 0;
                _targetScore = 0;
                UpdateScoreDisplay(0);
                if (streakText != null)
                    streakText.gameObject.SetActive(false);
            }
        }

        private void HandleScoreChanged(int newScore, int streak)
        {
            _targetScore = newScore;

            if (streakText != null && streak > 1)
            {
                streakText.gameObject.SetActive(true);
                streakText.text = $"x{streak} STREAK!";
            }
            else if (streakText != null)
            {
                streakText.gameObject.SetActive(false);
            }
        }

        private void HandleWaveStarted(int waveNumber)
        {
            if (_waveCoroutine != null)
                StopCoroutine(_waveCoroutine);
            _waveCoroutine = StartCoroutine(ShowWaveIndicator(waveNumber));
        }

        private void Update()
        {
            if (_displayedScore < _targetScore)
            {
                _displayedScore = (int)Mathf.MoveTowards(_displayedScore, _targetScore, scoreCountUpSpeed * Time.deltaTime);
                UpdateScoreDisplay(_displayedScore);
            }
        }

        private void UpdateScoreDisplay(int score)
        {
            if (scoreText != null)
                scoreText.text = score.ToString("N0");
        }

        private IEnumerator ShowWaveIndicator(int waveNumber)
        {
            if (waveText == null) yield break;

            waveText.text = $"WAVE {waveNumber + 1}";
            waveText.gameObject.SetActive(true);

            Color c = waveText.color;

            // Fade in
            float elapsed = 0f;
            while (elapsed < waveFadeInDuration)
            {
                elapsed += Time.deltaTime;
                c.a = Mathf.Lerp(0f, 1f, elapsed / waveFadeInDuration);
                waveText.color = c;
                yield return null;
            }

            yield return new WaitForSeconds(waveDisplayDuration);

            // Fade out
            elapsed = 0f;
            while (elapsed < waveFadeOutDuration)
            {
                elapsed += Time.deltaTime;
                c.a = Mathf.Lerp(1f, 0f, elapsed / waveFadeOutDuration);
                waveText.color = c;
                yield return null;
            }

            waveText.gameObject.SetActive(false);
        }
    }
}
