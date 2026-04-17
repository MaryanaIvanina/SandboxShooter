using UnityEngine;

[RequireComponent(typeof(Animator))]
public class PlayerAnimationController : MonoBehaviour
{
    private Animator _animator;

    public readonly int JumpInPlaceHash = Animator.StringToHash("jumpInPlace");
    public readonly int JumpForwardHash = Animator.StringToHash("jumpForward");
    private readonly int _currentSpeedHash = Animator.StringToHash("currentSpeed");

    private void Awake()
    {
        _animator = GetComponent<Animator>();
    }
    public void SetJumpAnimation(int parameter)
    {
        _animator.SetTrigger(parameter);
    }
    public void SetMovementAnimation(float speed)
    {
        _animator.SetFloat(_currentSpeedHash, speed, 0.1f, Time.deltaTime);
    }
}
