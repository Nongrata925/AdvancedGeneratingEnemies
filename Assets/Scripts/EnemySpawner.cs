using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{ 
    [SerializeField] private List<EnemyPool> _pools;
    
    private float _delay = 1.0f;

    private void Start()
    {
        StartCoroutine(Spawn());
    }

    private IEnumerator Spawn()
    {
        bool isSpawned = true;
        
        var wait = new WaitForSeconds(_delay);
        
        while (isSpawned)
        {
            yield return wait;
        
            int randomIndex = Random.Range(0, _pools.Count);
            
            _pools[randomIndex].GetEnemy();
        }
    }
}