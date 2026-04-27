public class MoveState : IAnimationState
{
    private readonly Movement _player;
    public MoveState(Movement player)
    {
        _player = player;
    }
    public void Enter() { }
    public void Tick()
    {
        if (_player.Input.IsJumpPressed && _player.IsGrounded)
        {
            _player.ChangeState(_player.JumpPrepState);
            return;
        }
        if (!_player.IsGrounded)
        {
            _player.ChangeState(_player.AirborneState);
            return;
        }

        _player.Move();
    }
}
