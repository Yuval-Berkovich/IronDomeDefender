using UnityEngine;
using IronDome.Core;

namespace IronDome.UI
{
    public class UIManager : MonoBehaviour
    {
        [Header("Panels")]
        [SerializeField] private GameObject mainMenuPanel;
        [SerializeField] private GameObject hudPanel;
        [SerializeField] private GameObject gameOverPanel;
        [SerializeField] private GameObject alertPanel;

        private void OnEnable()
        {
            GameEvents.OnGameStateChanged += HandleGameStateChanged;
        }

        private void OnDisable()
        {
            GameEvents.OnGameStateChanged -= HandleGameStateChanged;
        }

        private void HandleGameStateChanged(GameState state)
        {
            mainMenuPanel.SetActive(state == GameState.MainMenu);
            hudPanel.SetActive(state == GameState.Playing || state == GameState.InterceptorFlight || state == GameState.AlertSequence);
            gameOverPanel.SetActive(state == GameState.GameOver);
            alertPanel.SetActive(state == GameState.AlertSequence);
        }
    }
}
