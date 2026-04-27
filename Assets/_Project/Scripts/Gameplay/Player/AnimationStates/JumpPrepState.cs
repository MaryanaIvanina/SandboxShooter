using UnityEngine;

public class JumpPrepState : IAnimationState
{
    private readonly Movement _player;
    private readonly AnimationController _animationController;

    public JumpPrepState(Movement player, AnimationController animationController)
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
    public void Tick() { }
}