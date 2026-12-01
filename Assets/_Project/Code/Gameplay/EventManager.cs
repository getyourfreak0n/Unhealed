using System;
using _Project.Code.Core.Singleton;
using _Project.Code.Enemy;

namespace _Project.Code.Gameplay
{
    public class EventManager : SingletonBase<EventManager>
    {
        public event Action<EnemyController> EnemySpawned;
        public event Action<EnemyController> EnemyDeath;
        public event Action OnBlinded;
        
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