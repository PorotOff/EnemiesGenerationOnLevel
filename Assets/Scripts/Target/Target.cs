using System;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(WaypointTriggerChecker))]
public class Target : MonoBehaviour
{
    [SerializeField] private List<Transform> _waypoints;
    [SerializeField] private float _speed;

    private WaypointTriggerChecker _waypointCollisionChecker;
    private Transform _currentWaypoint;
    private int _currentWaypoinIndex = 0;

    public event Action Destroyed;

    private void Awake()
    {
        _waypointCollisionChecker = GetComponent<WaypointTriggerChecker>();
        _currentWaypoint = _waypoints[_currentWaypoinIndex];
    }

    private void OnEnable()
        => _waypointCollisionChecker.Triggered += SetNextWaypoint;

    private void OnDisable()
        => _waypointCollisionChecker.Triggered -= SetNextWaypoint;

    private void Update()
        => FollowWaypoints();

    private void FollowWaypoints()
        => transform.position = Vector3.MoveTowards(transform.position, _currentWaypoint.position, _speed * Time.deltaTime);

    private void SetNextWaypoint()
    {
        _currentWaypoinIndex++;

        if (_currentWaypoinIndex >= _waypoints.Count)
            _currentWaypoinIndex = 0;

        _currentWaypoint = _waypoints[_currentWaypoinIndex];
    }

    public void TakeDamage()
    {
        Destroyed?.Invoke();
        Destroy(gameObject);
    }
}