using System;
using UnityEngine;

[RequireComponent(typeof(TargetCollisionChecker))]
[RequireComponent(typeof(Follower))]
public class Enemy : MonoBehaviour
{
    private TargetCollisionChecker _targetCollisionChecker;
    private Follower _follower;    

    public event Action<Enemy> Destroyed;

    private void Awake()
    {
        _targetCollisionChecker = GetComponent<TargetCollisionChecker>();
        _follower = GetComponent<Follower>();
    }

    private void OnEnable()
    {
        _targetCollisionChecker.Collided += OnTargetCollided;
        _follower.TargetMissed += OnTargetMissed;
    }

    private void OnDisable()
    {
        _targetCollisionChecker.Collided -= OnTargetCollided;
        _follower.TargetMissed -= OnTargetMissed;
    }

    public void Initialize(Transform target)
        => _follower.SetTarget(target);

    private void OnTargetMissed()
        => Destroyed?.Invoke(this);

    private void OnTargetCollided(Target target)
    {
        target.TakeDamage();
        Destroyed?.Invoke(this);
    }
}