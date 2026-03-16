using UnityEngine;

public enum MatterForm { Solid, Liquid, Gas }

public class Player : MonoBehaviour
{
    #region State Variables
    public PlayerStateMachine    StateMachine    { get; private set; }
    public PlayerIdleState       IdleState       { get; private set; }
    public PlayerRunState        RunState        { get; private set; }
    public PlayerJumpState       JumpState       { get; private set; }
    public PlayerInAirState      InAirState      { get; private set; }
    public PlayerWallSlideState  WallSlideState  { get; private set; }
    public PlayerWallJumpState   WallJumpState   { get; private set; }
    public PlayerDashState       DashState       { get; private set; }
    public PlayerCrouchIdleState CrouchIdleState { get; private set; }
    public PlayerCrouchRunState  CrouchRunState  { get; private set; }
    public PlayerLedgeGrabState  LedgeGrabState  { get; private set; }
    public PlayerFlyingState     FlyingState     { get; private set; }
    #endregion

    #region Components
    public Rigidbody2D        RB               { get; private set; }
    public PlayerInputHandler InputHandler     { get; private set; }
    public CapsuleCollider2D  MovementCollider { get; private set; }
    #endregion

    #region Check Transforms
    [SerializeField] private Transform groundCheck;
    [SerializeField] private Transform wallCheck;
    [SerializeField] private Transform ledgeCheck;
    [SerializeField] private Transform ceilingCheck;
    #endregion

    #region Other Variables
    [SerializeField] private PlayerData playerData;

    public Vector2    CurrentVelocity { get; private set; }
    public int        FacingDirection  { get; private set; }
    public MatterForm CurrentForm     { get; private set; } = MatterForm.Solid;
    public PlayerData  Data        => playerData;
    public Transform   GroundCheck => groundCheck;
    private Vector2              workspace;
    private SpriteRenderer       spriteRenderer;
    private PlayerSquashStretch  squashStretch;
    private LiquidParticleEffect liquidParticles;
    private float                defaultColliderWidth;
    private Vector2              defaultColliderSize;
    private Vector2              defaultColliderOffset;
    private CapsuleDirection2D   defaultColliderDirection;
    #endregion

    #region Unity Callbacks
    private void Awake()
    {
        RB               = GetComponent<Rigidbody2D>();
        InputHandler     = GetComponent<PlayerInputHandler>();
        MovementCollider = GetComponent<CapsuleCollider2D>();

        StateMachine    = new PlayerStateMachine();
        IdleState       = new PlayerIdleState      (this, StateMachine, playerData, "idle");
        RunState        = new PlayerRunState       (this, StateMachine, playerData, "run");
        JumpState       = new PlayerJumpState      (this, StateMachine, playerData, "inAir");
        InAirState      = new PlayerInAirState     (this, StateMachine, playerData, "inAir");
        WallSlideState  = new PlayerWallSlideState (this, StateMachine, playerData, "wallSlide");
        WallJumpState   = new PlayerWallJumpState  (this, StateMachine, playerData, "inAir");
        DashState       = new PlayerDashState      (this, StateMachine, playerData, "dash");
        CrouchIdleState = new PlayerCrouchIdleState(this, StateMachine, playerData, "crouchIdle");
        CrouchRunState  = new PlayerCrouchRunState (this, StateMachine, playerData, "crouchMove");
        LedgeGrabState  = new PlayerLedgeGrabState (this, StateMachine, playerData, "ledgeGrab");
        FlyingState     = new PlayerFlyingState    (this, StateMachine, playerData, "flying");
        spriteRenderer           = GetComponentInChildren<SpriteRenderer>();
        squashStretch            = GetComponent<PlayerSquashStretch>();
        liquidParticles          = GetComponent<LiquidParticleEffect>();
        defaultColliderSize      = MovementCollider.size;
        defaultColliderOffset    = MovementCollider.offset;
        defaultColliderDirection = MovementCollider.direction;
        defaultColliderWidth     = MovementCollider.size.x;
    }

    private void Start()
    {
        FacingDirection = 1;
        StateMachine.Initialize(IdleState);
    }

    private void Update()
    {
        CurrentVelocity = RB.linearVelocity;
        HandleFormSwitch();
        StateMachine.CurrentState.LogicUpdate();
    }

    private void FixedUpdate()
    {
        StateMachine.CurrentState.PhysicsUpdate();
    }
    #endregion

    #region Set Functions
    public void SetVelocityZero()
    {
        RB.linearVelocity = Vector2.zero;
        CurrentVelocity   = Vector2.zero;
    }

    public void SetVelocity(float velocity, Vector2 angle, int direction)
    {
        angle.Normalize();
        workspace.Set(angle.x * velocity * direction, angle.y * velocity);
        RB.linearVelocity = workspace;
        CurrentVelocity   = workspace;
    }

    public void SetVelocity(float velocity, Vector2 direction)
    {
        workspace         = direction.normalized * velocity;
        RB.linearVelocity = workspace;
        CurrentVelocity   = workspace;
    }

    public void SetVelocityX(float velocity)
    {
        workspace.Set(velocity, CurrentVelocity.y);
        RB.linearVelocity = workspace;
        CurrentVelocity   = workspace;
    }

    public void SetVelocityY(float velocity)
    {
        workspace.Set(CurrentVelocity.x, velocity);
        RB.linearVelocity = workspace;
        CurrentVelocity   = workspace;
    }
    #endregion

    #region Check Functions
    public bool CheckIfGrounded()
        => Physics2D.OverlapCircle(groundCheck.position, playerData.groundCheckRadius, playerData.whatIsGround);

public bool CheckIfBodyTouchingWall()
        => Physics2D.Raycast(wallCheck.position, Vector2.right * FacingDirection, playerData.wallCheckDistance, playerData.whatIsGround);

public bool CheckIfBodyTouchingWallBack()
        => Physics2D.Raycast(wallCheck.position, Vector2.right * -FacingDirection, playerData.wallCheckDistance, playerData.whatIsGround);

public bool CheckIfHeadTouchingWall()
        => Physics2D.Raycast(ledgeCheck.position, Vector2.right * FacingDirection, playerData.ledgeCheckDistance, playerData.whatIsGround);

    public bool CheckForCeiling()
        => Physics2D.OverlapCircle(ceilingCheck.position, playerData.groundCheckRadius, playerData.whatIsGround);

    public void CheckIfShouldFlip(int xInput)
    {
        if (xInput != 0 && xInput != FacingDirection)
            Flip();
    }
    #endregion

    #region Other Functions
    public void SetColliderSize(Vector2 size)
    {
        float oldHeight = MovementCollider.size.y;
        MovementCollider.size = size;
        Vector2 newOffset = MovementCollider.offset;
        newOffset.y += (size.y - oldHeight) / 2f;
        MovementCollider.offset = newOffset;
    }

    private void HandleFormSwitch()
    {
        if (InputHandler.CycleFormForward)
        {
            InputHandler.UseCycleFormForward();
            SetForm((MatterForm)(((int)CurrentForm + 1) % 3));
        }
        else if (InputHandler.CycleFormBackward)
        {
            InputHandler.UseCycleFormBackward();
            SetForm((MatterForm)(((int)CurrentForm + 2) % 3));
        }
    }

    private void SetForm(MatterForm newForm)
    {
        if (CurrentForm == MatterForm.Liquid && newForm != MatterForm.Liquid)
            liquidParticles?.Deactivate();

        CurrentForm = newForm;

        switch (newForm)
        {
            case MatterForm.Solid:
                RestoreDefaultCollider();
                if (spriteRenderer != null) { spriteRenderer.enabled = true; spriteRenderer.color = playerData.solidColor; }
                if (StateMachine.CurrentState == FlyingState)
                    StateMachine.ChangeState(IdleState);
                break;

            case MatterForm.Liquid:
                ApplyLiquidCollider();
                if (spriteRenderer != null) spriteRenderer.enabled = false;
                if (StateMachine.CurrentState == FlyingState)
                    StateMachine.ChangeState(IdleState);
                liquidParticles?.Activate();
                break;

            case MatterForm.Gas:
                RestoreDefaultCollider();
                if (spriteRenderer != null) { spriteRenderer.enabled = true; spriteRenderer.color = playerData.gasColor; }
                StateMachine.ChangeState(FlyingState);
                break;
        }
    }

    private void ApplyLiquidCollider()
    {
        float xMult = squashStretch != null ? squashStretch.LiquidXMult : 1f;
        float yMult = squashStretch != null ? squashStretch.LiquidYMult : 1f;
        float newWidth  = defaultColliderSize.x * xMult;
        float newHeight = defaultColliderSize.y * yMult;

        // Horizontal capsule supports width > height (avoids Unity clamping)
        MovementCollider.direction = CapsuleDirection2D.Horizontal;
        MovementCollider.size      = new Vector2(newWidth, newHeight);

        // Keep the bottom of the collider at the same world position
        float defaultBottom = defaultColliderOffset.y - defaultColliderSize.y / 2f;
        Vector2 offset      = MovementCollider.offset;
        offset.y            = defaultBottom + newHeight / 2f;
        MovementCollider.offset = offset;
    }

    private void RestoreDefaultCollider()
    {
        MovementCollider.direction = defaultColliderDirection;
        MovementCollider.size      = defaultColliderSize;
        MovementCollider.offset    = defaultColliderOffset;
    }

    public void SetColliderHeight(float height)
    {
        float    oldHeight = MovementCollider.size.y;
        Vector2  newSize   = MovementCollider.size;
        newSize.y          = height;
        MovementCollider.size = newSize;

        Vector2 newOffset  = MovementCollider.offset;
        newOffset.y       += (height - oldHeight) / 2f;
        MovementCollider.offset = newOffset;
    }

public bool TryDetermineCornerPosition(out Vector2 corner, out Transform grabbedSurface)
    {
        RaycastHit2D xHit = Physics2D.Raycast(
            wallCheck.position,
            Vector2.right * FacingDirection,
            playerData.wallCheckDistance,
            playerData.whatIsGround
        );

        if (!xHit)
        {
            corner = Vector2.zero;
            grabbedSurface = null;
            return false;
        }

        grabbedSurface = xHit.transform;
        float xDist = xHit.distance;
        workspace.Set(xDist * FacingDirection, 0f);

        RaycastHit2D yHit = Physics2D.Raycast(
            ledgeCheck.position + (Vector3)workspace,
            Vector2.down,
            ledgeCheck.position.y - wallCheck.position.y + 0.015f,
            playerData.whatIsGround
        );

        if (!yHit)
        {
            corner = Vector2.zero;
            grabbedSurface = null;
            return false;
        }

        corner = new Vector2(
            wallCheck.position.x + xDist * FacingDirection,
            ledgeCheck.position.y - yHit.distance
        );
        return true;
    }

    private void Flip()
    {
        FacingDirection *= -1;
        transform.Rotate(0f, 180f, 0f);
    }

    // Animator event hooks (for future animation integration)
    private void AnimationTrigger()       => StateMachine.CurrentState.AnimationTrigger();
    private void AnimationFinishTrigger() => StateMachine.CurrentState.AnimationFinishTrigger();

    private void OnDrawGizmos()
    {
        if (playerData == null) return;

        if (groundCheck != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(groundCheck.position, playerData.groundCheckRadius);
        }
        if (wallCheck != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawLine(wallCheck.position,
                wallCheck.position + Vector3.right * FacingDirection * playerData.wallCheckDistance);
        }
        if (ledgeCheck != null)
        {
            Gizmos.color = Color.blue;
            Gizmos.DrawLine(ledgeCheck.position,
                ledgeCheck.position + Vector3.right * FacingDirection * playerData.ledgeCheckDistance);
        }
        if (ceilingCheck != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(ceilingCheck.position, playerData.groundCheckRadius);
        }
    }
    #endregion
}
