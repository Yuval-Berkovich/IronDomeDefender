using UnityEngine;
using UnityEngine.UI;
using IronDome.Core;
using IronDome.Missiles;

namespace IronDome.UI
{
    public class SelfDestructButton : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Button button;
        [SerializeField] private InterceptorManager interceptorManager;
        [SerializeField] private GameObject buttonContainer;

        private void Awake()
        {
            if (button == null)
                button = GetComponentInChildren<Button>();
            if (interceptorManager == null)
                interceptorManager = FindAnyObjectByType<InterceptorManager>();
        }

        private void OnEnable()
        {
            if (button != null) button.onClick.AddListener(OnDetonatePressed);
            GameEvents.OnGameStateChanged += HandleGameStateChanged;

            if (buttonContainer != null)
                buttonContainer.SetActive(false);
        }

        private void OnDisable()
        {
            if (button != null) button.onClick.RemoveListener(OnDetonatePressed);
            GameEvents.OnGameStateChanged -= HandleGameStateChanged;
        }

        private void HandleGameStateChanged(GameState state)
        {
            bool visible = state == GameState.InterceptorFlight;
            if (buttonContainer != null)
                buttonContainer.SetActive(visible);
        }

        private void OnDetonatePressed()
        {
            if (interceptorManager != null)
                interceptorManager.DetonatePlayerInterceptor();
        }
    }
}
