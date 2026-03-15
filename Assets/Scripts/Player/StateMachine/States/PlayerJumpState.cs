public class PlayerJumpState : PlayerAbilityState
{
    private int amountOfJumpsLeft;
    private int maxJumps;           // starts at playerData.amountOfJumps; raised by power-ups

    public PlayerJumpState(Player player, PlayerStateMachine stateMachine, PlayerData playerData, string animBoolName)
        : base(player, stateMachine, playerData, animBoolName)
    {
        maxJumps          = playerData.amountOfJumps;
        amountOfJumpsLeft = maxJumps;
    }

    public override void Enter()
    {
        base.Enter();
        player.InputHandler.UseJumpInput();
        player.InAirState.SetIsJumping();
        player.SetVelocityY(playerData.jumpVelocity);
        isAbilityDone = true;   // Immediately hand off to InAirState
        amountOfJumpsLeft--;
    }

    public bool CanJump()                    => amountOfJumpsLeft > 0;
    public void ResetAmountOfJumpsLeft()     => amountOfJumpsLeft = maxJumps;
    public void DecreaseAmountOfJumpsLeft()  => amountOfJumpsLeft--;

    /// <summary>Called by DoubleJumpPickup to permanently unlock a second jump.</summary>
    public void UnlockDoubleJump()
    {
        maxJumps          = 2;
        amountOfJumpsLeft = maxJumps;
    }
}
