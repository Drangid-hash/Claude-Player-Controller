using UnityEngine;

public class PlayerLedgeGrabState : PlayerState
{
    private Vector2 detectedPosition;
    private Vector2 cornerPosition;
    private Vector2 startPosition;
    private Vector2 stopPosition;

    // Surface the player grabbed — tracked so we move with it if it's a moving platform
    private Transform grabbedSurface;
    private Vector3   startPositionLocal;
    private Vector3   stopPositionLocal;

    private bool isHanging;
    private bool isClimbing;
    private int  xInput;
    private int  yInput;
    private bool jumpInput;

    public PlayerLedgeGrabState(Player player, PlayerStateMachine stateMachine, PlayerData playerData, string animBoolName)
        : base(player, stateMachine, playerData, animBoolName) { }

public override void Enter()
    {
        base.Enter();

        player.SetVelocityZero();
        player.JumpState.ResetAmountOfJumpsLeft();

        if (!player.TryDetermineCornerPosition(out cornerPosition, out grabbedSurface))
        {
            stateMachine.ChangeState(player.InAirState);
            return;
        }

        startPosition.Set(
            cornerPosition.x - player.FacingDirection * playerData.startOffset.x,
            cornerPosition.y - playerData.startOffset.y
        );
        stopPosition.Set(
            cornerPosition.x + player.FacingDirection * playerData.stopOffset.x,
            cornerPosition.y + playerData.stopOffset.y
        );

        // Store positions in the grabbed surface's local space so we move with it
        startPositionLocal = grabbedSurface.InverseTransformPoint(startPosition);
        stopPositionLocal  = grabbedSurface.InverseTransformPoint(stopPosition);

        player.transform.position = startPosition;
        isHanging = true;
    }

public override void Exit()
    {
        base.Exit();
        isHanging = false;

        if (isClimbing)
        {
            player.transform.position = stopPosition;
            isClimbing = false;
        }

        grabbedSurface = null;
    }

public override void LogicUpdate()
    {
        base.LogicUpdate();

        xInput    = player.InputHandler.NormInputX;
        yInput    = player.InputHandler.NormInputY;
        jumpInput = player.InputHandler.JumpInput;

        // If the grabbed surface has moved, update world positions from local offsets
        if (grabbedSurface != null)
        {
            startPosition = grabbedSurface.TransformPoint(startPositionLocal);
            stopPosition  = grabbedSurface.TransformPoint(stopPositionLocal);
        }

        // Hold player in place on the surface
        player.SetVelocityZero();
        player.transform.position = startPosition;

        if (yInput == 1 && isHanging && !isClimbing)
        {
            isClimbing = true;
            stateMachine.ChangeState(player.IdleState);
        }
        else if (yInput == -1 && isHanging && !isClimbing)
        {
            stateMachine.ChangeState(player.InAirState);
        }
        else if (jumpInput && !isClimbing)
        {
            player.WallJumpState.DetermineWallJumpDirection(true);
            player.InputHandler.UseJumpInput();
            stateMachine.ChangeState(player.WallJumpState);
        }
    }

    public void SetDetectedPosition(Vector2 pos) => detectedPosition = pos;
}
