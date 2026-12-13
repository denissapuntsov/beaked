using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerIdleState : GameState, PlayerInputActions.IPlayerActions
{
    private PlayerInputActions _actions;
    private PlayerData _data;
    public ExitState ExitState { get; private set; }
    
    public PlayerIdleState(PlayerInputActions actions, PlayerData data) : base()
    {
        _actions = actions;
        _data = data;
    }

    public override void Enter()
    {
        _actions.Player.Enable();
        _actions.Player.SetCallbacks(this);
    }

    public void OnListen(InputAction.CallbackContext context)
    {
        ExitState = ExitState.Listening;
        Complete();
    }

    public void OnSpeak(InputAction.CallbackContext context)
    {
        if (!context.started)
        {
            return;
        }
        if (!_data.CurrentSound) return;
        ExitState = ExitState.Speaking;
        Complete();
    }

    public void OnInteract(InputAction.CallbackContext context)
    {
        if (!context.started) return;
        ExitState = ExitState.Interacting;
        Complete();
    }

    public void OnWalk(InputAction.CallbackContext context)
    {
        _data.walkInput = context.ReadValue<Vector2>() switch
        {
            { x: > -1f and < 0f, y: > -1f and < 0f } => new Vector2(-1, 0),
            { x: > -1f and < 0f, y: < 1f and > 0f } => new Vector2(0, 1),
            { x: > 0f and < 1f, y: > 0f and < 1f } => new Vector2(1, 0),
            { x: > 0f and < 1f, y: > -1f and < 0f} => new Vector2(0, -1),
            _ => context.ReadValue<Vector2>()
        };

        if (_data.walkInput == Vector2.zero)
        {
            return;
        }

        ExitState = ExitState.Walking;
        Complete();
    }

    public void OnMenu(InputAction.CallbackContext context)
    {
        PauseManager.instance.Toggle();
        return;
    }

    public override void Exit()
    {
        base.Exit();
        ExitState = ExitState.None;
        _actions.Player.RemoveCallbacks(this);
    }
}

public enum ExitState
{
    Listening,
    Speaking,
    Interacting,
    Walking,
    Pause,
    None
}
