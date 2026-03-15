public class PlayerWallSlideState : PlayerState
{
    private bool isGrounded;
    private bool isTouchingWall;
    private bool jumpInput;
    private bool grabInput;
    private int  xInput;

    public PlayerWallSlideState(Player player, PlayerStateMachine stateMachine, PlayerData playerData, string animBoolName)
        : base(player, stateMachine, playerData, animBoolName) { }

    public override void DoChecks()
    {
        base.DoChecks();
        isGrounded     = player.CheckIfGrounded();
        isTouchingWall = player.CheckIfBodyTouchingWall();
    }

    public override void LogicUpdate()
    {
        base.LogicUpdate();

        xInput    = player.InputHandler.NormInputX;
        jumpInput = player.InputHandler.JumpInput;
        grabInput = player.InputHandler.GrabInput;

        if (jumpInput)
        {
            player.WallJumpState.DetermineWallJumpDirection(true);
            player.InputHandler.UseJumpInput();
            stateMachine.ChangeState(player.WallJumpState);
        }
        else if (isGrounded)
        {
            stateMachine.ChangeState(player.IdleState);
        }
        else if (!isTouchingWall || (!grabInput && xInput != player.FacingDirection))
        {
            player.InAirState.StartWallJumpCoyoteTime();
            stateMachine.ChangeState(player.InAirState);
        }
    }

    public override void PhysicsUpdate()
    {
        base.PhysicsUpdate();
        player.SetVelocityY(-playerData.wallSlideVelocity);
    }
}
