public class PlayerMoveState : IPlayerState
{
    private readonly PlayerMovement _player;
    public PlayerMoveState(PlayerMovement player)
    {
        _player = player;
    }
    public void Enter()
    {
    }
    public void Tick() 
    {
        if (_player.Input.IsJumpPressed && _player.IsGrounded)
        {
            _player.ChangeState(_player.PlayerJumpPrepState);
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
