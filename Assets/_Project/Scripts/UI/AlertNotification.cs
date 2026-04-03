using System.Collections;
using UnityEngine;
using IronDome.Core;

namespace IronDome.UI
{
    public class AlertNotification : MonoBehaviour
    {
        [Header("Animation")]
        [SerializeField] private RectTransform phoneFrame;
        [SerializeField] private float slideInDuration = 0.3f;
        [SerializeField] private float displayDuration = 2f;
        [SerializeField] private float slideOutDuration = 0.3f;

        [Header("Positions")]
        [SerializeField] private Vector2 offScreenPosition = new(400f, 0f);
        [SerializeField] private Vector2 onScreenPosition = new(-20f, -20f);

        private void OnEnable()
        {
            GameEvents.OnGameStateChanged += HandleGameStateChanged;

            if (GameManager.Instance != null && GameManager.Instance.CurrentState == GameState.AlertSequence)
                StartCoroutine(PlayAlertSequence());
        }

        private void OnDisable()
        {
            GameEvents.OnGameStateChanged -= HandleGameStateChanged;
        }

        private void HandleGameStateChanged(GameState state)
        {
            if (state == GameState.AlertSequence)
            {
                StartCoroutine(PlayAlertSequence());
            }
            else
            {
                StopAllCoroutines();
                if (phoneFrame != null)
                    phoneFrame.anchoredPosition = offScreenPosition;
            }
        }

        private IEnumerator PlayAlertSequence()
        {
            if (phoneFrame == null) yield break;

            GameEvents.AlertStarted();

            phoneFrame.anchoredPosition = offScreenPosition;

            // Slide in
            float elapsed = 0f;
            while (elapsed < slideInDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.SmoothStep(0f, 1f, elapsed / slideInDuration);
                phoneFrame.anchoredPosition = Vector2.Lerp(offScreenPosition, onScreenPosition, t);
                yield return null;
            }

            phoneFrame.anchoredPosition = onScreenPosition;

            // Hold
            yield return new WaitForSeconds(displayDuration);

            // Slide out
            elapsed = 0f;
            while (elapsed < slideOutDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.SmoothStep(0f, 1f, elapsed / slideOutDuration);
                phoneFrame.anchoredPosition = Vector2.Lerp(onScreenPosition, offScreenPosition, t);
                yield return null;
            }

            phoneFrame.anchoredPosition = offScreenPosition;

            // Brief pause then transition to playing
            yield return new WaitForSeconds(0.5f);
            GameEvents.AlertFinished();
        }
    }
}
