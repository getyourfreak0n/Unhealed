using System;
using _Project.Code.Core;
using _Project.Code.Gameplay.Combat;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace _Project.Code.Gameplay.Managers
{
    public class LevelManager : MonoBehaviourSingleton<LevelManager>
    {
        // public static event Action LevelTwoEvent;
        
        int _currentScene;
        private int _levelOne;
        private readonly int _levelTwo = 1;


        void Update()
        {
            if (Keyboard.current.hKey.wasPressedThisFrame)
            {
                    LevelTwo();
            }
        }

        public void ReloadScene()
        {
            _currentScene  = SceneManager.GetActiveScene().buildIndex;
            SceneManager.LoadScene(_currentScene);
        }

        public void LevelTwo()
        {
            SceneManager.LoadScene(_levelTwo);
            PlayerShooter.StateMachine.ChangeState(PlayerShooter.ShotgunState);
            // LevelTwoEvent?.Invoke();
        }
    }
}
