using System;
using UnityEngine;
using VContainer;
using VContainer.Unity;

public class InputService : IStartable, ITickable, IDisposable
{
    private InputSystem_Actions _gameInput;

    public Vector2 MoveAxis { get; private set; }
    public Vector2 LookAxis { get; private set; }
    public bool IsJumpPressed { get; private set; }
    public bool IsSprintPressed { get; private set; }
    // public bool IsBraking { get; private set; }

    public void Start()
    {
        _gameInput = new InputSystem_Actions();
        _gameInput.Player.Enable();
    }

    /* public void EnablePlayerInput()
    {
        _gameInput.Vahicle.Disable();
        _gameInput.Player.Enable();
    }

    public void EnableVehicleInput()
    {
        _gameInput.Player.Disable();
        _gameInput.Vahicle.Enable();
    }*/
    public void Tick()
    {
        // if (_gameInput.Player.enabled) {
            MoveAxis = _gameInput.Player.Move.ReadValue<Vector2>();
            LookAxis = _gameInput.Player.Look.ReadValue<Vector2>();

            IsJumpPressed = _gameInput.Player.Jump.WasPressedThisFrame();
            IsSprintPressed = _gameInput.Player.Sprint.IsPressed();
        // }
        /*else if (_gameInput.Vahicle.enabled)
        {
            MoveAxis = _gameInput.Vahicle.Move.ReadValue<Vector2>();
            LookAxis = _gameInput.Vahicle.Look.ReadValue<Vector2>();

            IsBraking = _gameInput.Vahicle.Brake.IsPressed();
        }*/
    }

    public void Dispose()
    {
        _gameInput.Player.Disable();
        _gameInput?.Dispose();
    }
}