using System.Collections.Generic;
using _Project.Code.Enemy;
using UnityEngine;

namespace _Project.Code.Gameplay.Managers
{
    public class LevelEnemyController : MonoBehaviour
    {
        public static LevelEnemyController  Instance;
        
        [SerializeField] private GameObject portal;
        
        private EventManager _eventManager;
        private List<EnemyController> _enemiesAlive = new List<EnemyController>();

        void Awake()
        {
            if (Instance != this && Instance != null)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            
            _eventManager = EventManager.Instance;
        }

        private void OnEnable()
        {
            _eventManager.EnemySpawned += OnEnemySpawned;
            _eventManager.EnemyDeath += OnEnemyDeath;
        }

        private void OnDisable()
        {
            _eventManager.EnemySpawned -= OnEnemySpawned;
            _eventManager.EnemyDeath -= OnEnemyDeath;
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
