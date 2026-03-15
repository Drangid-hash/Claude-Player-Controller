using UnityEngine;

public class PlayerInAirState : PlayerState
{
    private int  xInput;
    private bool jumpInput;
    private bool jumpInputStop;
    private bool dashInput;
    private bool grabInput;

    private bool isGrounded;
    private bool isBodyTouchingWall;
    private bool isBodyTouchingWallBack;
    private bool isHeadTouchingWall;

    private bool  coyoteTime;
    private bool  wallJumpCoyoteTime;
    private float startWallJumpCoyoteTime;

    private bool  isJumping;
    private float startTime;

    public PlayerInAirState(Player player, PlayerStateMachine stateMachine, PlayerData playerData, string animBoolName)
        : base(player, stateMachine, playerData, animBoolName) { }

    public override void Enter()
    {
        base.Enter();
        startTime = Time.time;
    }

    public override void DoChecks()
    {
        base.DoChecks();
        isGrounded         = player.CheckIfGrounded();
        isBodyTouchingWall     = player.CheckIfBodyTouchingWall();
        isBodyTouchingWallBack = player.CheckIfBodyTouchingWallBack();
        isHeadTouchingWall    = player.CheckIfHeadTouchingWall();

        if (isBodyTouchingWall && !isHeadTouchingWall)
            player.LedgeGrabState.SetDetectedPosition(player.transform.position);
    }

public override void LogicUpdate()
    {
        base.LogicUpdate();

        // Refresh every Update frame so transition checks are never stale.
        isGrounded         = player.CheckIfGrounded();
        isBodyTouchingWall     = player.CheckIfBodyTouchingWall();
        isBodyTouchingWallBack = player.CheckIfBodyTouchingWallBack();
        isHeadTouchingWall    = player.CheckIfHeadTouchingWall();

        CheckCoyoteTime();
        CheckWallJumpCoyoteTime();

        xInput        = player.InputHandler.NormInputX;
        jumpInput     = player.InputHandler.JumpInput;
        jumpInputStop = player.InputHandler.JumpInputStop;
        dashInput     = player.InputHandler.DashInput;
        grabInput     = player.InputHandler.GrabInput;

        CheckJumpMultiplier();

        if (isGrounded && player.CurrentVelocity.y < 0.01f)
        {
            stateMachine.ChangeState(player.IdleState);
        }
        else if (jumpInput && (isBodyTouchingWall || isBodyTouchingWallBack || wallJumpCoyoteTime))
        {
            StopWallJumpCoyoteTime();
            isBodyTouchingWall = player.CheckIfBodyTouchingWall();
            player.WallJumpState.DetermineWallJumpDirection(isBodyTouchingWall);
            player.InputHandler.UseJumpInput();
            stateMachine.ChangeState(player.WallJumpState);
        }
        else if (isBodyTouchingWall && !isHeadTouchingWall && !isGrounded)
        {
            player.LedgeGrabState.SetDetectedPosition(player.transform.position);
            stateMachine.ChangeState(player.LedgeGrabState);
        }
        else if (isBodyTouchingWall && !isGrounded && (grabInput || xInput == player.FacingDirection))
        {
            stateMachine.ChangeState(player.WallSlideState);
        }
        else if (jumpInput && player.JumpState.CanJump())
        {
            player.InputHandler.UseJumpInput();
            stateMachine.ChangeState(player.JumpState);
        }
        else if (dashInput && player.DashState.CheckIfCanDash())
        {
            player.InputHandler.UseDashInput();
            stateMachine.ChangeState(player.DashState);
        }
        else
        {
            player.CheckIfShouldFlip(xInput);
            player.SetVelocityX(playerData.movementVelocity * xInput);
        }
    }

    private void CheckJumpMultiplier()
    {
        if (!isJumping) return;

        if (jumpInputStop)
        {
            player.SetVelocityY(player.CurrentVelocity.y * playerData.variableJumpHeightMultiplier);
            isJumping = false;
        }
        else if (player.CurrentVelocity.y <= 0f)
        {
            isJumping = false;
        }
    }

    private void CheckCoyoteTime()
    {
        if (coyoteTime && Time.time > startTime + playerData.coyoteTime)
        {
            coyoteTime = false;
            player.JumpState.DecreaseAmountOfJumpsLeft();
        }
    }

    private void CheckWallJumpCoyoteTime()
    {
        if (wallJumpCoyoteTime && Time.time > startWallJumpCoyoteTime + playerData.coyoteTime)
            wallJumpCoyoteTime = false;
    }

    public void StartCoyoteTime()  => coyoteTime = true;
    public void StopWallJumpCoyoteTime() => wallJumpCoyoteTime = false;
    public void SetIsJumping()     => isJumping = true;

    public void StartWallJumpCoyoteTime()
    {
        wallJumpCoyoteTime        = true;
        startWallJumpCoyoteTime   = Time.time;
    }
}
