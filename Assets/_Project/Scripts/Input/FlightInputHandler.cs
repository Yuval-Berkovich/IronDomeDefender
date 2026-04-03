using UnityEngine;
using UnityEngine.InputSystem;
using IronDome.Core;
using IronDome.Missiles;

namespace IronDome.Input
{
    public class FlightInputHandler : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private InterceptorManager interceptorManager;

        [Header("Settings")]
        [SerializeField] private float deadZone = 0.15f;

        private bool _isFlightActive;
        private Vector2 _currentInput;

        private void Awake()
        {
            if (interceptorManager == null)
                interceptorManager = FindAnyObjectByType<InterceptorManager>();
        }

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
            _isFlightActive = state == GameState.InterceptorFlight;

            if (!_isFlightActive)
            {
                _currentInput = Vector2.zero;
                if (interceptorManager != null)
                    interceptorManager.SetPlayerJoystickInput(Vector2.zero);
            }
        }

        /// <summary>
        /// Called by the On-Screen Stick via Unity's Input System.
        /// Can also be called from a custom joystick UI component.
        /// </summary>
        public void OnJoystickInput(InputAction.CallbackContext context)
        {
            if (!_isFlightActive) return;

            _currentInput = context.ReadValue<Vector2>();

            if (_currentInput.magnitude < deadZone)
                _currentInput = Vector2.zero;

            interceptorManager.SetPlayerJoystickInput(_currentInput);
        }

        /// <summary>
        /// Fallback for direct Vector2 input (e.g., from a custom UI joystick).
        /// </summary>
        public void SetJoystickInput(Vector2 input)
        {
            if (!_isFlightActive) return;

            _currentInput = input.magnitude < deadZone ? Vector2.zero : input;
            interceptorManager.SetPlayerJoystickInput(_currentInput);
        }
    }
}
