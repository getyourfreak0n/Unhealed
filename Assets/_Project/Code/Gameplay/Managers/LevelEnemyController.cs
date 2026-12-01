using System.Collections.Generic;
using _Project.Code.Core.Singleton;
using _Project.Code.Enemy;
using UnityEngine;

namespace _Project.Code.Gameplay
{
    public class LevelEnemyController : SingletonBase<LevelEnemyController>
    {
        [SerializeField] private GameObject portal;
        
        private List<EnemyController> _enemiesAlive = new List<EnemyController>();
        
        private void Start()
        {
            EventManager.Instance.EnemySpawned += OnEnemySpawned;
            EventManager.Instance.EnemyDeath += OnEnemyDeath;
        }

        private void OnDisable()
        {
            EventManager.Instance.EnemySpawned -= OnEnemySpawned;
        }

        void OnEnemySpawned(EnemyController enemy)
        {
            _enemiesAlive.Add(enemy);
            Debug.Log(_enemiesAlive.Count);
        }

        void OnEnemyDeath(EnemyController enemy)
        {
            _enemiesAlive.Remove(enemy);
            Debug.Log(_enemiesAlive.Count);

            if (_enemiesAlive.Count == 0)
            {
                portal.SetActive(true);
            }
        }
    }
}
