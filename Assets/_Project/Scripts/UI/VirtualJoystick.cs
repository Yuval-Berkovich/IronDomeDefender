using UnityEngine;
using UnityEngine.EventSystems;
using IronDome.Core;
using IronDome.Input;

namespace IronDome.UI
{
    /// <summary>
    /// Custom virtual joystick UI component.
    /// Handles touch drag input and outputs a normalized Vector2 direction.
    /// </summary>
    public class VirtualJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        [Header("Settings")]
        [SerializeField] private float handleRange = 50f;
        [SerializeField] private float deadZone = 0.15f;

        [Header("References")]
        [SerializeField] private RectTransform background;
        [SerializeField] private RectTransform handle;
        [SerializeField] private FlightInputHandler flightInputHandler;

        private Canvas _canvas;
        private Vector2 _inputVector;

        private void Awake()
        {
            _canvas = GetComponentInParent<Canvas>();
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
            bool visible = state == GameState.InterceptorFlight;
            background.gameObject.SetActive(visible);
            handle.gameObject.SetActive(visible);

            if (!visible)
            {
                ResetHandle();
            }
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            OnDrag(eventData);
        }

        public void OnDrag(PointerEventData eventData)
        {
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                background, eventData.position, eventData.pressEventCamera, out Vector2 localPoint);

            Vector2 normalized = localPoint / (background.sizeDelta * 0.5f);
            _inputVector = normalized.magnitude > 1f ? normalized.normalized : normalized;

            if (_inputVector.magnitude < deadZone)
                _inputVector = Vector2.zero;

            handle.anchoredPosition = _inputVector * handleRange;

            if (flightInputHandler != null)
                flightInputHandler.SetJoystickInput(_inputVector);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            ResetHandle();
        }

        private void ResetHandle()
        {
            _inputVector = Vector2.zero;
            handle.anchoredPosition = Vector2.zero;

            if (flightInputHandler != null)
                flightInputHandler.SetJoystickInput(Vector2.zero);
        }
    }
}
