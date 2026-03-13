using UnityEngine;

namespace IronDome.City
{
    public class VehicleController : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField] private float driveSpeed = 4f;
        [SerializeField] private Transform[] roadWaypoints;

        private int _currentWaypoint;
        private bool _isDriving;

        public void StartDriving()
        {
            gameObject.SetActive(true);
            _isDriving = true;
            _currentWaypoint = 0;

            if (roadWaypoints != null && roadWaypoints.Length > 0)
                transform.position = roadWaypoints[0].position;
        }

        public void StopVehicle()
        {
            _isDriving = false;
        }

        private void Update()
        {
            if (!_isDriving) return;
            if (roadWaypoints == null || roadWaypoints.Length == 0) return;

            Transform target = roadWaypoints[_currentWaypoint];
            transform.position = Vector3.MoveTowards(
                transform.position, target.position, driveSpeed * Time.deltaTime);

            Vector3 direction = (target.position - transform.position).normalized;
            if (direction.sqrMagnitude > 0.001f)
                transform.forward = direction;

            if (Vector3.Distance(transform.position, target.position) < 0.5f)
            {
                _currentWaypoint = (_currentWaypoint + 1) % roadWaypoints.Length;
            }
        }
    }
}
