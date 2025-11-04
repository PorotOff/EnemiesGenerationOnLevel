using System;
using System.Collections;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private float _speed;
    [SerializeField] private float _destroyingTimeSeconds = 10f;

    private Vector3 _movementDirection;

    public event Action<Enemy> Destroyed;

    public void Initialize(Vector3 movementDirection)
        => _movementDirection = movementDirection;

    private void OnEnable()
        => StartCoroutine(DestroyDelayed());

    private void Update()
        => Move();

    public void Move()
    {
        if (_movementDirection != null)
            transform.position += _movementDirection * _speed * Time.deltaTime;
    }

    private IEnumerator DestroyDelayed()
    {
        yield return new WaitForSecondsRealtime(_destroyingTimeSeconds);
        Destroyed?.Invoke(this);
    }
}