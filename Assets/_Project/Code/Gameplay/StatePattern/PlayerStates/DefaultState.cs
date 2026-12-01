using _Project.Code.Player;
using UnityEngine;

namespace _Project.Code.Gameplay.StatePattern.PlayerStates
{
    public class DefaultState : IState
    {
        PlayerController _player { get; }
        
        public DefaultState(PlayerController player)
        {
            this._player = player;
        }
        
        public void Enter()
        {
        }
        
        public void FrameUpdate()
        {
            PlayerMovement();
            PlayerRotation();
        }

        public void Exit()
        {
            Vector3 dir = new Vector3(_player.CurrentVector.x, 0f, _player.CurrentVector.z).normalized;
            _player.LastMoveVector = dir * _player.MaxSpeed;
        }
        
        void PlayerMovement()
        {
            _player.MoveVector = ((_player.transform.right * _player.MoveInput.x) +
                          (_player.transform.forward * _player.MoveInput.z));

            Vector3 horizontalVector =  _player.MoveVector * _player.MaxSpeed;

            float rate = horizontalVector.sqrMagnitude > 0.01f ? _player.Acceleration : _player.Deceleration;
            _player.CurrentVector = Vector3.Lerp(_player.CurrentVector, horizontalVector, rate * Time.deltaTime);
            
            _player.VerticalVelocity = _player.Gravity;
            
            _player.MoveVector = new Vector3(_player.CurrentVector.x,_player.VerticalVelocity, _player.CurrentVector.z);
            _player.CharacterController.Move(_player.MoveVector * Time.deltaTime);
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
