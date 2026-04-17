using UnityEngine;

public class PlayerJumpPrepState : IPlayerState
{
    private readonly PlayerMovement _player;
    private readonly PlayerAnimationController _animationController;

    public PlayerJumpPrepState(PlayerMovement player, PlayerAnimationController animationController)
    {
        _player = player;
        _animationController = animationController;
    }

    public void Enter()
    {
        if (_player.Input.MoveAxis == Vector2.zero)
            _animationController.SetJumpAnimation(_animationController.JumpInPlaceHash);
        else
        {
            _animationController.SetJumpAnimation(_animationController.JumpForwardHash);
            _player.OnJumpPushOff();
        }
        
    }

    public void Tick()
    {

    }
}