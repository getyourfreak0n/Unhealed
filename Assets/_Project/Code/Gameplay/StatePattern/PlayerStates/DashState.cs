using _Project.Code.Player;
using UnityEngine;

namespace _Project.Code.Gameplay.StatePattern.PlayerStates
{
    public class DashState : IState
    {
        
        readonly PlayerController _player;

        public DashState(PlayerController player)
        {
            _player = player;
        }
        
        public void Enter()
        {
            _player.Renderer.rendererFeatures[1].SetActive(true);
            _player.StartTime = Time.time;
            _player.CharacterController.detectCollisions = false;
            _player.CharacterController.excludeLayers 
                = LayerMask.GetMask("EnemyProjectile");
            _player.StartCoroutine(_player.Dash());
        }

        public void FrameUpdate()
        {
            PlayerRotation();
        }

        public void Exit()
        {
            _player.StopCoroutine(_player.Dash());
            _player.CharacterController.detectCollisions = true;
            _player.CharacterController.excludeLayers = 0;
            _player.Renderer.rendererFeatures[1].SetActive(false);

        }
        
        void PlayerRotation()
        {
            if (_player.LookInputX != 0f && Mathf.Abs(_player.LookInputX) > _player.MouseRigidity)
            {
                _player.RotateVector = new Vector3( 0, _player.LookInputX, 0);
            }
            else
            {
                _player.RotateVector = Vector3.zero;
            }
            
            _player.transform.Rotate( _player.MouseSensitivity * _player.RotateVector);
        }
    }
}
