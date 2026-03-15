using UnityEngine;

public class PlayerStateMachine
{
    public PlayerState CurrentState { get; private set; }

    public void Initialize(PlayerState startingState)
    {
        CurrentState = startingState;
        CurrentState.Enter();
    }

    public void ChangeState(PlayerState newState)
    {
        Debug.Log($"Changing state to {newState}");
        CurrentState.Exit();
        CurrentState = newState;
        CurrentState.Enter();
    }
}
