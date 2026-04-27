public class AirborneState : IAnimationState
{
    private readonly Movement _player;
    public AirborneState(Movement player)
    {
        _player = player;
    }
    public void Enter() { }
    public void Tick()
    {
        if (_player.IsGrounded && _player.VerticalVelocity <= 0f)
        {
            _player.ChangeState(_player.MoveState);
            return;
        }

        _player.Move();
    }
}
