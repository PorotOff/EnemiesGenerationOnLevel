using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class Spawner : MonoBehaviour
{
    [Header("Pool settings")]
    [SerializeField] private Enemy _enemyPrefab;
    [SerializeField] private Transform _container;
    [SerializeField] private int _defaultPoolSize = 10;
    [SerializeField] private int _maxPoolSize = 20;
    [Header("Spawner settings")]
    [SerializeField] private List<Transform> _spawnPoints;
    [SerializeField] private float _spawnPauseSeconds = 2f;

    private IObjectPool<Enemy> _enemiesPool;

    private void Awake()
        => _enemiesPool = new ObjectPool<Enemy>(OnPoolCreate, OnPoolGet, OnPoolRelease, OnPoolDestroy, true, _defaultPoolSize, _maxPoolSize);

    private Enemy OnPoolCreate()
        => Instantiate(_enemyPrefab, _container);

    private void OnPoolGet(Enemy enemy)
        => enemy.gameObject.SetActive(true);

    private void OnPoolRelease(Enemy enemy)
        => enemy.gameObject.SetActive(false);

    private void OnPoolDestroy(Enemy enemy)
        => Destroy(enemy);

    private void Start()
        => StartCoroutine(Spawn());

    private IEnumerator Spawn()
    {
        WaitForSecondsRealtime wait = new WaitForSecondsRealtime(_spawnPauseSeconds);

        while (gameObject.activeSelf)
        {
            Enemy enemy = _enemiesPool.Get();

            Transform spawnPoint = _spawnPoints[Random.Range(0, _spawnPoints.Count - 1)];
            Vector3 spawnPosition = spawnPoint.position;
            Vector3 movementDirection = Random.onUnitSphere;
            movementDirection.y = 0;

            enemy.Initialize(movementDirection);
            enemy.transform.position = spawnPosition;
            enemy.Destroyed += ReturnToPool;

            yield return wait;
        }
    }

    private void ReturnToPool(Enemy enemy)
    {
        enemy.Destroyed -= ReturnToPool;
        _enemiesPool.Release(enemy);
    }
}