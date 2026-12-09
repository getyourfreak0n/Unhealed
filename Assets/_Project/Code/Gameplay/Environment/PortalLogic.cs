using _Project.Code.Gameplay.Managers;
using UnityEngine;

namespace _Project.Code.Gameplay.Environment
{
    public class PortalLogic : MonoBehaviour
    {
        private LevelManager _levelManager;

        void Start()
        {
            _levelManager = LevelManager.GetInstance();
        }

        void OnTriggerExit(Collider other)
        {
            if (other.CompareTag("Player"))
            {
                _levelManager.LevelTwo();
            }
        }
    }
}
