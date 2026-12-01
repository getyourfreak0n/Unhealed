using _Project.Code.Core.Singleton;
using UnityEngine.SceneManagement;

namespace _Project.Code.Gameplay.Managers
{
    public class LevelManager : SingletonBase<LevelManager>
    {
        int _currentScene;
        private int _levelOne;
        private readonly int _levelTwo = 1;

        public void ReloadScene()
        {
            _currentScene  = SceneManager.GetActiveScene().buildIndex;
            SceneManager.LoadScene(_currentScene);
        }

        public void NextLevel()
        {
            SceneManager.LoadScene(_levelTwo);
        }
    }
}
