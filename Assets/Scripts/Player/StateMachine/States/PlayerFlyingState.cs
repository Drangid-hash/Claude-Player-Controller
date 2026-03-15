using UnityEngine;

public class PlayerFlyingState : PlayerState
{
    public PlayerFlyingState(Player player, PlayerStateMachine stateMachine, PlayerData playerData, string animBoolName)
        : base(player, stateMachine, playerData, animBoolName) { }

    public override void Enter()
    {
        base.Enter();
        player.RB.gravityScale = 0f;
        player.SetVelocityZero();
    }

    public override void LogicUpdate()
    {
        base.LogicUpdate();
        // Exits only via Player.HandleFormSwitch() — no state transitions here
    }

    public override void PhysicsUpdate()
    {
        base.PhysicsUpdate();
        float x = player.InputHandler.NormInputX * playerData.gasFloatSpeed;
        float y = player.InputHandler.NormInputY * playerData.gasFloatSpeed;
        player.SetVelocityX(x);
        player.SetVelocityY(y);
    }

    public override void Exit()
    {
        base.Exit();
        player.RB.gravityScale = 1f;
    }
}
