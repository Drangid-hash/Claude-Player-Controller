using UnityEngine;

public class PlayerDashState : PlayerAbilityState
{
    private float   startTime;
    private float   lastDashTime = -100f;   // -100 ensures dash is available at game start
    private Vector2 dashDirection;

    public PlayerDashState(Player player, PlayerStateMachine stateMachine, PlayerData playerData, string animBoolName)
        : base(player, stateMachine, playerData, animBoolName) { }

    public override void Enter()
    {
        base.Enter();
        startTime = Time.time;

        dashDirection = new Vector2(player.InputHandler.NormInputX, player.InputHandler.NormInputY);
        if (dashDirection == Vector2.zero)
            dashDirection = new Vector2(player.FacingDirection, 0f);

        player.SetVelocity(playerData.dashVelocity, dashDirection);
    }

    public override void LogicUpdate()
    {
        base.LogicUpdate();

        if (!isAbilityDone && Time.time >= startTime + playerData.dashTime)
            isAbilityDone = true;
    }

    public override void Exit()
    {
        base.Exit();
        lastDashTime = Time.time;

        if (player.CurrentVelocity.y > 0f)
            player.SetVelocityY(player.CurrentVelocity.y * playerData.dashEndYMultiplier);
    }

    public bool CheckIfCanDash() => Time.time >= lastDashTime + playerData.dashCooldown;
}
