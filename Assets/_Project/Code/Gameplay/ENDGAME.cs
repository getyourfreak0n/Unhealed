using _Project.Code.Gameplay.Managers;
using UnityEngine;

namespace _Project.Code.Gameplay
{
    public class ENDGAME : MonoBehaviour
    {
        LevelManager _level;

        void Awake()
        {
            
            _level = LevelManager.GetInstance();
        }

        void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Player"))
            {
                _level.NextScene();
            }
        }
    }
}
