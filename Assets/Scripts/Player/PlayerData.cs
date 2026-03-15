using UnityEngine;

[CreateAssetMenu(fileName = "newPlayerData", menuName = "Data/Player Data/Base Data")]
public class PlayerData : ScriptableObject
{
    [Header("Move State")]
    public float movementVelocity = 10f;

    [Header("Jump State")]
    public float jumpVelocity = 15f;
    public int amountOfJumps = 1;

    [Header("In Air State")]
    public float coyoteTime = 0.2f;
    public float variableJumpHeightMultiplier = 0.5f;

    [Header("Wall Slide State")]
    public float wallSlideVelocity = 3f;

    [Header("Wall Jump State")]
    public float wallJumpVelocity = 20f;
    public float wallJumpTime = 0.4f;
    public Vector2 wallJumpAngle = new Vector2(1, 2);

    [Header("Dash State")]
    public float dashCooldown = 0.5f;
    public float dashTime = 0.2f;
    public float dashVelocity = 30f;
    public float dashEndYMultiplier = 0.2f;

    [Header("Crouch States")]
    public float crouchMovementVelocity = 5f;
    public float crouchColliderHeight = 0.75f;
    public float standColliderHeight = 1.5f;

    [Header("Ledge States")]
    public Vector2 startOffset = new Vector2(0.21f, 0.63f);
    public Vector2 stopOffset  = new Vector2(0.21f, 0.63f);

    [Header("Check Variables")]
    public float groundCheckRadius = 0.15f;
    public LayerMask whatIsGround;
    public LayerMask whatIsWall;
    public float wallCheckDistance  = 0.5f;
    public float ledgeCheckDistance = 0.4f;

    [Header("Input")]
    public float inputHoldTime = 0.2f;

    [Header("Matter Forms")]
    public float liquidColliderWidth  = 1.5f;
    public float liquidColliderHeight = 0.4f;
    public float gasFloatSpeed        = 5f;
    public Color solidColor  = new Color(0.66f, 0.84f, 1.00f);  // ice blue
    public Color liquidColor = new Color(0.10f, 0.42f, 0.75f);  // deep blue
    public Color gasColor    = new Color(0.90f, 0.90f, 1.00f);  // wispy white
}
