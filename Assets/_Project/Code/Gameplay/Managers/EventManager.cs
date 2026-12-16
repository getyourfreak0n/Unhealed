using System;
using _Project.Code.Core;
using _Project.Code.Enemy;

namespace _Project.Code.Gameplay.Managers
{
    public class EventManager : MonoBehaviourSingleton<EventManager>
    {
        
        
        public event Action<EnemyController> EnemySpawned;
        public event Action<EnemyController> EnemyDeath;
        public event Action<int> OnBlinded;
        public event Action LevelChange;
        

        public void TriggerBlinded(int chance)
        {
            OnBlinded?.Invoke(chance);
        }

        public void TriggerLevelChange()
        {
            LevelChange?.Invoke();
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