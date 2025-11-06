using System.Collections;
using UnityEngine;
using UnityEngine.Pool;

public class EnemySpawner : MonoBehaviour
{
    [Header("Pool settings")]
    [SerializeField] private Enemy _enemyPrefab;
    [SerializeField] private Transform _container;
    [Header("Spawner settings")]
    [SerializeField] private float _spawnIntervalSeconds = 2f;
    [SerializeField] private Target _target;

    private IObjectPool<Enemy> _enemiesPool;
    private Coroutine _spawnCoroutine;

    private void Awake()
        => _enemiesPool = new ObjectPool<Enemy>(OnPoolCreate, OnPoolGet, OnPoolRelease, OnPoolDestroy);

    private void Start()
        => _spawnCoroutine = StartCoroutine(Spawn());

    private void OnEnable()
        => _target.Destroyed += OnTargetDestroyed;

    private void OnDisable()
        => _target.Destroyed -= OnTargetDestroyed;

    private Enemy OnPoolCreate()
        => Instantiate(_enemyPrefab, _container);

    private void OnPoolGet(Enemy enemy)
        => enemy.gameObject.SetActive(true);

    private void OnPoolRelease(Enemy enemy)
        => enemy.gameObject.SetActive(false);

    private void OnPoolDestroy(Enemy enemy)
        => Destroy(enemy);

    private IEnumerator Spawn()
    {
        WaitForSecondsRealtime wait = new WaitForSecondsRealtime(_spawnIntervalSeconds);

        while (_target != null)
        {
            Enemy enemy = _enemiesPool.Get();

            Vector3 spawnPosition = transform.position;

            enemy.Initialize(_target.transform);
            enemy.transform.position = spawnPosition;
            enemy.Destroyed += OnEnemyDestroyed;

            yield return wait;
        }
    }

    private void OnTargetDestroyed() { }

    private void OnEnemyDestroyed(Enemy enemy)
    {
        enemy.Destroyed -= OnEnemyDestroyed;
        _enemiesPool.Release(enemy);
    }
}