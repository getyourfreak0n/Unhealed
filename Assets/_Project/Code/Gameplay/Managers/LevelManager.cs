using _Project.Code.Gameplay.Combat;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace _Project.Code.Gameplay.Managers
{
    public class LevelManager : MonoBehaviour
    {
        public static LevelManager Instance;
        
        int _currentScene;
        private int _levelOne;
        private readonly int _levelTwo = 1;

        void Awake()
        {
            if (Instance != this && Instance != null)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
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
        }
    }
}
