using UnityEngine;

namespace IronDome.City
{
    public class CitizenController : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField] private float walkSpeed = 1.5f;
        [SerializeField] private float runSpeed = 5f;
        [SerializeField] private Transform[] waypoints;
        [SerializeField] private Transform shelterTarget;

        private int _currentWaypoint;
        private float _currentSpeed;
        private bool _isMoving;
        private bool _isRunningToShelter;

        public void StartWalking()
        {
            gameObject.SetActive(true);
            _isMoving = true;
            _isRunningToShelter = false;
            _currentSpeed = walkSpeed;
            _currentWaypoint = 0;

            if (waypoints != null && waypoints.Length > 0)
                transform.position = waypoints[0].position;
        }

        public void RunToShelter()
        {
            _isRunningToShelter = true;
            _currentSpeed = runSpeed;
        }

        public void Hide()
        {
            _isMoving = false;
            gameObject.SetActive(false);
        }

        private void Update()
        {
            if (!_isMoving) return;

            if (_isRunningToShelter && shelterTarget != null)
            {
                transform.position = Vector3.MoveTowards(
                    transform.position, shelterTarget.position, _currentSpeed * Time.deltaTime);

                if (Vector3.Distance(transform.position, shelterTarget.position) < 0.3f)
                    Hide();

                return;
            }

            if (waypoints == null || waypoints.Length == 0) return;

            Transform target = waypoints[_currentWaypoint];
            transform.position = Vector3.MoveTowards(
                transform.position, target.position, _currentSpeed * Time.deltaTime);

            Vector3 direction = (target.position - transform.position).normalized;
            if (direction.sqrMagnitude > 0.001f)
                transform.forward = direction;

            if (Vector3.Distance(transform.position, target.position) < 0.3f)
            {
                _currentWaypoint = (_currentWaypoint + 1) % waypoints.Length;
            }
        }
    }
}
