public class PlayerCrouchRunState : PlayerGroundedState
{
    public PlayerCrouchRunState(Player player, PlayerStateMachine stateMachine, PlayerData playerData, string animBoolName)
        : base(player, stateMachine, playerData, animBoolName) { }

    public override void Enter()
    {
        base.Enter();
        player.SetColliderHeight(playerData.crouchColliderHeight);
    }

    public override void Exit()
    {
        base.Exit();
        player.SetColliderHeight(playerData.standColliderHeight);
    }

    public override void LogicUpdate()
    {
        base.LogicUpdate();
        if (isExitingState) return;

        player.CheckIfShouldFlip(xInput);
        player.SetVelocityX(playerData.crouchMovementVelocity * xInput);

        if (xInput == 0)
            stateMachine.ChangeState(player.CrouchIdleState);
        else if (!player.InputHandler.CrouchInput && !player.CheckForCeiling())
            stateMachine.ChangeState(player.RunState);
    }
}
