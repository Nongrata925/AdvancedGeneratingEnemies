using UnityEngine;
using UnityEngine.Pool;

public class EnemyPool : MonoBehaviour
{
    [SerializeField] SpawnPoint _spawnPoint;
    [SerializeField] private int _poolCapacity = 5;
    [SerializeField] private int _poolMaxSize = 10;

    private ObjectPool<Enemy> _pool;

    private void Awake()
    {
        _pool = new ObjectPool<Enemy>(
            createFunc: CreateEnemy,
            actionOnGet: (enemy) => ActivateEnemy(enemy),
            actionOnRelease: (enemy) => enemy.gameObject.SetActive(false),
            actionOnDestroy: (enemy) => Destroy(enemy),
            collectionCheck: true,
            defaultCapacity: _poolCapacity,
            maxSize: _poolMaxSize);
    }
    
    public void GetEnemy()
    {
        _pool.Get();
    }

    private Enemy CreateEnemy()
    {
        Enemy enemy = Instantiate(_spawnPoint.Enemy);
        
        return enemy;
    }

    private void ActivateEnemy(Enemy enemy)
    {
        enemy.transform.position = _spawnPoint.transform.position;
        enemy.ReleaseZoneReached += ReleaseEnemy;
        enemy.Initialize(_spawnPoint.Target);
        enemy.gameObject.SetActive(true);
    }

    private void ReleaseEnemy(Enemy enemy)
    {
        enemy.ReleaseZoneReached -= ReleaseEnemy;
        _pool.Release(enemy);
    }
}