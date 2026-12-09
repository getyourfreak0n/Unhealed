using _Project.Code.Player;
using UnityEngine;

namespace _Project.Code.Gameplay.Environment
{
    public class SpawnLogic : MonoBehaviour
    {
        PlayerController _player;

        void Awake()
        {
            _player = FindFirstObjectByType<PlayerController>();
        }

        void Start()
        {
            OnLevelTwoEvent();
        }

        void OnLevelTwoEvent()
        {
            _player.CharacterController.enabled = false;
            _player.transform.position = transform.position;
            _player.CharacterController.enabled = true;
        }
    }
}
