using System;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Follower))]
public class Target : MonoBehaviour
{
    [SerializeField] private List<Transform> _waypoints;

    private Follower _follower;
    private int _currentWaypoinIndex = 0;

    public event Action Destroyed;

    private void Awake()
    {
        _follower = GetComponent<Follower>();
        _follower.SetTarget(_waypoints[_currentWaypoinIndex]);
    }

    private void OnEnable()
        => _follower.TargetReached += SetNextWaypoint;

    private void OnDisable()
        => _follower.TargetReached -= SetNextWaypoint;

    private void SetNextWaypoint()
    {
        _currentWaypoinIndex = ++_currentWaypoinIndex % _waypoints.Count;
        _follower.SetTarget(_waypoints[_currentWaypoinIndex]);
    }

    public void TakeDamage()
    {
        Destroyed?.Invoke();
        Destroy(gameObject);
    }
}