using _Project.Code.Core;
using UnityEditor;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace _Project.Code.Gameplay.Managers
{
    public class LevelManager : MonoBehaviourSingleton<LevelManager>
    {
        int _currentScene;
        private int _levelOne;
        private readonly int _levelTwo = 2;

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
        }
        public void NextScene()
        {
            _currentScene = SceneManager.GetActiveScene().buildIndex;
            SceneManager.LoadScene(_currentScene + 1);
        }
        
        public void QuitGame()
        {
#if UNITY_EDITOR
            EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
        }
    }
}
