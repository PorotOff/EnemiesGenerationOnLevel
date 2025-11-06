using System;
using UnityEngine;

[RequireComponent(typeof(TargetCollisionChecker))]
public class Enemy : MonoBehaviour
{
    [SerializeField] private float _speed;

    private TargetCollisionChecker _targetCollisionChecker;
    private Transform _target;

    public event Action<Enemy> Destroyed;

    private void Awake()
        => _targetCollisionChecker = GetComponent<TargetCollisionChecker>();

    private void OnEnable()
        => _targetCollisionChecker.Collided += OnTargetCollided;

    private void OnDisable()
        => _targetCollisionChecker.Collided -= OnTargetCollided;

    private void Update()
        => FollowTarget();

    public void Initialize(Transform target)
        => _target = target;

    private void FollowTarget()
    {
        if (_target != null)
            transform.position = Vector3.MoveTowards(transform.position, _target.position, _speed * Time.deltaTime);
        else
            Destroyed?.Invoke(this);
    }

    private void OnTargetCollided(Target target)
    {
        target.TakeDamage();
        Destroyed?.Invoke(this);
    }
}