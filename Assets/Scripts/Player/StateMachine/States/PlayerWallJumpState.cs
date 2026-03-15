using UnityEngine;

public class PlayerWallJumpState : PlayerAbilityState
{
    private int   wallJumpDirection;
    private float startTime;

    public PlayerWallJumpState(Player player, PlayerStateMachine stateMachine, PlayerData playerData, string animBoolName)
        : base(player, stateMachine, playerData, animBoolName) { }

    public override void Enter()
    {
        base.Enter();
        startTime = Time.time;
        player.InputHandler.UseJumpInput();
        player.InAirState.SetIsJumping();
        player.JumpState.ResetAmountOfJumpsLeft();
        player.SetVelocity(playerData.wallJumpVelocity, playerData.wallJumpAngle, wallJumpDirection);
    }

    public override void LogicUpdate()
    {
        base.LogicUpdate();
        player.CheckIfShouldFlip(wallJumpDirection);

        if (!isAbilityDone && Time.time >= startTime + playerData.wallJumpTime)
            isAbilityDone = true;
    }

    public void DetermineWallJumpDirection(bool isTouchingWall)
    {
        wallJumpDirection = isTouchingWall ? -player.FacingDirection : player.FacingDirection;
    }
}
