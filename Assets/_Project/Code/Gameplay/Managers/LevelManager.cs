using _Project.Code.Core;
using _Project.Code.Gameplay.Combat;
using _Project.Code.Player;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace _Project.Code.Gameplay.Managers
{
    public class LevelManager : MonoBehaviourSingleton<LevelManager>
    {
        int _currentScene;
        private int _levelOne;
        private readonly int _levelTwo = 1;

        EventManager _event;

        void Start()
        {
            _event = EventManager.GetInstance();
        }

        void Update()
        {
            if (Keyboard.current.hKey.wasPressedThisFrame)
            {
                    LevelTwo();
            }
        }

        public void ReloadScene()
        {
            _event.TriggerLevelChange();
            _currentScene  = SceneManager.GetActiveScene().buildIndex;
            SceneManager.LoadScene(_currentScene);
        }

        public void LevelTwo()
        {
            _event.TriggerLevelChange();
            SceneManager.LoadScene(_levelTwo);
            PlayerShooter.StateMachine.ChangeState(PlayerShooter.ShotgunState);
            PlayerController.DashUnlocked = true;
        }
    }
}
