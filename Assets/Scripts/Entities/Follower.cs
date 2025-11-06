using System;
using UnityEngine;

public class Follower : MonoBehaviour
{
    [SerializeField] private float _speed;
    [SerializeField] private float _reachingTargetRange = 0.2f;

    private Transform _target;

    public event Action TargetReached;
    public event Action TargetMissed;

    private void Update()
    {
        Follow();

        if (_target != null && IsTargetEnoughClose())
            TargetReached?.Invoke();
    }

    public void SetTarget(Transform target)
        => _target = target;

    private void Follow()
    {
        if (_target != null)
            transform.position = Vector3.MoveTowards(transform.position, _target.position, _speed * Time.deltaTime);
        else
            TargetMissed?.Invoke();
    }

    private bool IsTargetEnoughClose()
        => transform.position.IsEnoughClose(_target.position, _reachingTargetRange);
}