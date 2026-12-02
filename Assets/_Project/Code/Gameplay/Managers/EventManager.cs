using System;
using _Project.Code.Enemy;
using UnityEngine;

namespace _Project.Code.Gameplay.Managers
{
    public class EventManager : MonoBehaviour
    {
        public static EventManager Instance;
        
        public event Action<EnemyController> EnemySpawned;
        public event Action<EnemyController> EnemyDeath;
        public event Action OnBlinded;

        void Awake()
        {
            if (Instance != this && Instance != null)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
        }

        public void TriggerBlinded()
        {
            OnBlinded?.Invoke();
        }

        public void TriggerEnemyDeath(EnemyController enemy)
        {
            EnemyDeath?.Invoke(enemy);
        }

        public void TriggerEnemySpawned(EnemyController enemy)
        {
            EnemySpawned?.Invoke(enemy);
        }
    }
}