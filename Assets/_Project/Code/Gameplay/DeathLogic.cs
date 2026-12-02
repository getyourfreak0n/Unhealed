using _Project.Code.Gameplay.Managers;
using UnityEngine;

namespace _Project.Code.Gameplay
{
    public class DeathLogic : MonoBehaviour
    {
        private LevelManager _levelManager;

        void Start()
        {
            _levelManager = LevelManager.Instance;
        }

        void OnTriggerEnter(Collider other)
        {
            if (other.gameObject.CompareTag("Player"))
            {
                Destroy(gameObject);
                _levelManager.ReloadScene();
            }
        }
    }
}
