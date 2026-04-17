public class PlayerAirborneState : IPlayerState
{
    private readonly PlayerMovement _player;
    public PlayerAirborneState(PlayerMovement player)
    {
        _player = player;
    }
    public void Enter()
    {
    }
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
