using System.Collections.Generic;
using UnityEngine;

public class TargetMover : MonoBehaviour
{
    [SerializeField] private List<WayPoint> _waypoints;

    private int _currentWaypointIndex;
    private float _speed = 7.0f;

    private void Update()
    {
        Vector3 currentWaypoint = _waypoints[_currentWaypointIndex].transform.position;

        transform.position = Vector3.MoveTowards(transform.position, currentWaypoint, _speed * Time.deltaTime);

        if (transform.position == currentWaypoint)
        {
            _currentWaypointIndex = (_currentWaypointIndex + 1) % _waypoints.Count;
        }
    }
}