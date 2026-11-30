using System;
using _Project.Code.Core.Singleton;

namespace _Project.Code.Gameplay
{
    public class EventManager : SingletonBase<EventManager>
    {
        public event Action OnEnemySpawned;
        public event Action OnEnemyDeath;
        public event Action OnBlinded;
        
        public void TriggerBlinded()
        {
            OnBlinded?.Invoke();
        }

        public void TriggerEnemyDeath()
        {
            OnEnemyDeath?.Invoke();
        }

        public void TriggerEnemySpawned()
        {
            OnEnemySpawned?.Invoke();
        }
    }
}