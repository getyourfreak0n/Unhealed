using System.Collections.Generic;
using _Project.Code.Core;
using _Project.Code.Enemy;
using UnityEngine;

namespace _Project.Code.Gameplay.Managers
{
    public class LevelEnemyController : MonoBehaviourSingleton<LevelEnemyController>
    {
        [SerializeField] private GameObject portal;
        
        private EventManager _event;
        private List<EnemyController> _enemiesAlive = new List<EnemyController>();
        
        void Awake()
        {
            _event = EventManager.GetInstance();
        }

        private void OnEnable()
        {
            _event.EnemySpawned += OnEnemySpawned;
            _event.EnemyDeath += OnEnemyDeath;
            _event.LevelChange += OnLevelChange;
        }

        private void OnDisable()
        {
            _event.EnemySpawned -= OnEnemySpawned;
            _event.EnemyDeath -= OnEnemyDeath;
            _event.LevelChange -= OnLevelChange;
        }

        void OnLevelChange()
        {
            _enemiesAlive.Clear();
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
                if(portal == null)return;
                portal.SetActive(true);
            }
        }
    }
}
