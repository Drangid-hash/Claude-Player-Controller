using UnityEngine;

/// <summary>
/// Drives cartoonish squash-and-stretch on the player sprite based on state machine state.
/// Animates spriteRoot (a child containing only the SpriteRenderer) so the collider
/// on the root GameObject is never resized.
/// </summary>
[RequireComponent(typeof(Player))]
public class PlayerSquashStretch : MonoBehaviour
{
    [Header("Sprite Target")]
    [SerializeField] private Transform spriteRoot;   // child with SpriteRenderer — assign in Inspector

    [Header("Run Oscillation")]
    [SerializeField] private float runFrequency   = 12f;   // oscillations per second (radians)
    [SerializeField] private float runSquashAmount = 0.2f;  // how much width oscillates (0–1)

    [Header("Jump (rising)")]
    [SerializeField] private float jumpXMult = 0.60f;
    [SerializeField] private float jumpYMult = 1.45f;

    [Header("Fall (descending)")]
    [SerializeField] private float fallXMult = 1.15f;
    [SerializeField] private float fallYMult = 0.85f;

    [Header("Crouch")]
    [SerializeField] private float crouchXMult = 1.60f;
    [SerializeField] private float crouchYMult = 0.55f;

    [Header("Liquid Form")]
    [SerializeField] private float liquidXMult = 2.4f;
    [SerializeField] private float liquidYMult = 0.28f;
    public float LiquidXMult => liquidXMult;
    public float LiquidYMult => liquidYMult;

    [Header("Dash")]
    [SerializeField] private float dashXMult = 1.45f;
    [SerializeField] private float dashYMult = 0.65f;

    [Header("Landing Squash")]
    [SerializeField] private float landingXMult     = 1.55f;
    [SerializeField] private float landingYMult     = 0.50f;
    [SerializeField] private float landingDuration  = 0.14f;

    [Header("Smoothing")]
    [SerializeField] private float lerpSpeed = 16f;

    private Player      player;
    private Transform   scaleTarget;    // spriteRoot if assigned, else root transform
    private Vector3     baseScale;      // neutral local scale of scaleTarget
    private Vector3     targetScale;
    private PlayerState prevState;
    private float       landingTimer;

    private void Awake()
    {
        player      = GetComponent<Player>();
        scaleTarget = spriteRoot != null ? spriteRoot : transform;
        baseScale   = scaleTarget.localScale;
        targetScale = baseScale;
    }

    private void LateUpdate()
    {
        if (player.StateMachine?.CurrentState == null) return;

        var state = player.StateMachine.CurrentState;

        DetectLanding(state);
        ComputeTarget(state);

        scaleTarget.localScale = Vector3.Lerp(
            scaleTarget.localScale, targetScale, lerpSpeed * Time.deltaTime);

        prevState = state;
    }

    // ── Landing detection ────────────────────────────────────────────────────
    private void DetectLanding(PlayerState state)
    {
        bool wasAirborne = prevState is PlayerInAirState
                        || prevState is PlayerJumpState
                        || prevState is PlayerWallJumpState;

        bool justLanded = state is PlayerIdleState || state is PlayerRunState;

        if (wasAirborne && justLanded)
            landingTimer = landingDuration;
    }

    // ── Target scale selection ───────────────────────────────────────────────
    private void ComputeTarget(PlayerState state)
    {
        // Liquid form: always wide and flat regardless of movement state
        if (player.CurrentForm == MatterForm.Liquid)
        {
            targetScale = S(liquidXMult, liquidYMult);
            return;
        }

        // Landing squash: a quick bump, then springs back
        if (landingTimer > 0f)
        {
            landingTimer -= Time.deltaTime;
            float t    = 1f - (landingTimer / landingDuration);   // 0 → 1
            float bump = Mathf.Sin(t * Mathf.PI);                  // 0 → 1 → 0 arc
            targetScale = S(
                1f + bump * (landingXMult - 1f),
                1f - bump * (1f - landingYMult));
            return;
        }

        if (state is PlayerCrouchIdleState || state is PlayerCrouchRunState)
        {
            targetScale = S(crouchXMult, crouchYMult);
        }
        else if (state is PlayerDashState)
        {
            targetScale = S(dashXMult, dashYMult);
        }
        else if (state is PlayerRunState)
        {
            // Oscillate between tall+thin and short+fat
            float xMult = 1f + Mathf.Sin(Time.time * runFrequency) * runSquashAmount;
            float yMult = 1f / xMult;   // inverse preserves approximate area
            targetScale = S(xMult, yMult);
        }
        else if (state is PlayerFlyingState)
        {
            float bob = 1f + Mathf.Sin(Time.time * 3f) * 0.04f;
            targetScale = new Vector3(baseScale.x * 0.95f, baseScale.y * bob, baseScale.z);
        }
        else if (state is PlayerInAirState || state is PlayerJumpState || state is PlayerWallJumpState)
        {
            if (player.CurrentVelocity.y >= 0f)
                targetScale = S(jumpXMult, jumpYMult);   // rising — tall and thin
            else
                targetScale = S(fallXMult, fallYMult);   // falling — slight squash
        }
        else
        {
            targetScale = baseScale;    // Idle, WallSlide, LedgeGrab — return to normal
        }
    }

    // Helper: apply multipliers to base scale
    private Vector3 S(float xMult, float yMult)
        => new Vector3(baseScale.x * xMult, baseScale.y * yMult, 1f);
}
