using UnityEngine;
using VContainer;

[RequireComponent(typeof(CharacterController), typeof(PlayerAnimationController))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private CameraFollow _cameraFollow;
    [SerializeField] private float _moveSpeed = 3f;
    [SerializeField] private float _sprintSpeed = 8f;
    [SerializeField] private float _rotationSpeed = 10f;
    [SerializeField] private float _jumpHeight = 1f;

    private const float _gravityValue = -9.81f;
    public float VerticalVelocity { get; private set; }
    public InputService Input { get; private set; }
    private CharacterController _characterController;
    private PlayerAnimationController _animationController;
    private Transform _cameraTransform;

    private IPlayerState _currentState;

    public bool IsGrounded => _characterController.isGrounded;

    public PlayerMoveState MoveState { get; private set; }
    public PlayerAirborneState AirborneState { get; private  set; }
    public PlayerJumpPrepState PlayerJumpPrepState { get; private set; }

    [Inject]
    public void Construct(InputService input)
    {
        Input = input;
    }

    private void Awake()
    {
        _characterController = GetComponent<CharacterController>();
        _animationController = GetComponent<PlayerAnimationController>();
        _cameraTransform = Camera.main.transform;

        MoveState = new PlayerMoveState(this);
        PlayerJumpPrepState = new PlayerJumpPrepState(this, _animationController);
        AirborneState = new PlayerAirborneState(this);
    }

    private void Start()
    {
        _cameraFollow.SetTarget(transform);
        ChangeState(MoveState);
    }
    private void Update()
    {
        CalculateGravity();
        _currentState.Tick();
    }
    private void CalculateGravity()
    {
        if (IsGrounded && VerticalVelocity < 0f)
            VerticalVelocity = -2f;

        VerticalVelocity += _gravityValue * Time.deltaTime;
    }
    public void ChangeState(IPlayerState newState)
    {
        _currentState = newState;
        _currentState.Enter();
    }
    public void Move()
    {
        Vector2 input = Input.MoveAxis;
        Vector3 movement = Vector3.zero;
        float currentSpeed = 0f;

        if (input != Vector2.zero)
        {
            Vector3 direction = new(input.x, 0, input.y);

            float targetAngle = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg + _cameraTransform.eulerAngles.y;
            Quaternion rotation = Quaternion.Euler(0f, targetAngle, 0f);
            transform.rotation = Quaternion.Lerp(transform.rotation, rotation, Time.deltaTime * _rotationSpeed);

            Vector3 moveDir = rotation * Vector3.forward;

            currentSpeed = Input.IsSprintPressed ? _sprintSpeed : _moveSpeed;

            movement = moveDir.normalized * currentSpeed;
        }

        movement.y = VerticalVelocity;

        _characterController.Move(movement * Time.deltaTime);
        _animationController.SetMovementAnimation(currentSpeed);
    }
    private void Jump()
    {
        VerticalVelocity = Mathf.Sqrt(_jumpHeight * -2f * _gravityValue);
    }
    public void OnJumpPushOff()
    {
        Jump();
        ChangeState(AirborneState);
    }
}