public class PlayerRunState : PlayerGroundedState
{
    public PlayerRunState(Player player, PlayerStateMachine stateMachine, PlayerData playerData, string animBoolName)
        : base(player, stateMachine, playerData, animBoolName) { }

    public override void LogicUpdate()
    {
        base.LogicUpdate();
        if (isExitingState) return;

        player.CheckIfShouldFlip(xInput);
        player.SetVelocityX(playerData.movementVelocity * xInput);

        if (xInput == 0)
            stateMachine.ChangeState(player.IdleState);
        else if (player.InputHandler.CrouchInput)
            stateMachine.ChangeState(player.CrouchRunState);
    }
}
