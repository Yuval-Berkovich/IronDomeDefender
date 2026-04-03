using UnityEngine;
using UnityEngine.InputSystem;
using IronDome.Core;
using IronDome.Missiles;

namespace IronDome.Input
{
    public class InterceptorSelectionHandler : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private InterceptorManager interceptorManager;
        [SerializeField] private Camera mainCamera;

        [Header("Settings")]
        [SerializeField] private LayerMask selectableLayer;

        private bool _canSelect = true;

        private void Awake()
        {
            if (mainCamera == null)
                mainCamera = Camera.main;
            if (interceptorManager == null)
                interceptorManager = FindAnyObjectByType<InterceptorManager>();

            selectableLayer = LayerMask.GetMask("Selectable");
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
            _canSelect = state == GameState.Playing;
        }

        private void Update()
        {
            if (!_canSelect) return;

#if UNITY_EDITOR
            if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
            {
                TrySelect(Mouse.current.position.ReadValue());
            }
#endif

            if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
            {
                TrySelect(Touchscreen.current.primaryTouch.position.ReadValue());
            }
        }

        private void TrySelect(Vector2 screenPosition)
        {
            Ray ray = mainCamera.ScreenPointToRay(screenPosition);

            if (Physics.Raycast(ray, out RaycastHit hit, 200f, selectableLayer))
            {
                var interceptor = hit.collider.GetComponentInParent<InterceptorController>();
                if (interceptor != null)
                {
                    interceptorManager.TrySelectInterceptor(interceptor);
                }
            }
        }
    }
}
