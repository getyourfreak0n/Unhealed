using System;
using _Project.Code.Core;
using _Project.Code.Enemy;
using _Project.Code.Gameplay.Environment;

namespace _Project.Code.Gameplay.Managers
{
    public class EventManager : MonoBehaviourSingleton<EventManager>
    {
        
        
        public event Action<EnemyController> EnemySpawned;
        public event Action<EnemyController> EnemyDeath;
        public event Action<OrbController> OrbSpawned;
        public event Action<OrbController> OrbCollected;
        public event Action<int> OnBlinded;
        public event Action<bool> HighGroundCheck; 
        public event Action LevelChange;
        public event Action PuzzleCompleted;
        
        public void TriggerHighGroundCheck(bool check)
        {
            HighGroundCheck?.Invoke(check);
        }

        public void TriggerOrbSpawned(OrbController orb)
        {
            OrbSpawned?.Invoke(orb);
        }
        public void TriggerOrbCollected(OrbController orb)
        {
            OrbCollected?.Invoke(orb);
        }
        
        public void TriggerPuzzleCompleted()
        {
            PuzzleCompleted?.Invoke();
        }
        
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