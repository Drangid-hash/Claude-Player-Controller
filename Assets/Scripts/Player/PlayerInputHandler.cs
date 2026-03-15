using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputHandler : MonoBehaviour
{
    [SerializeField] private float inputHoldTime = 0.2f;
    [SerializeField] private InputActionAsset inputActionsAsset;

    public Vector2 RawMovementInput { get; private set; }
    public int     NormInputX       { get; private set; }
    public int     NormInputY       { get; private set; }
    public bool    JumpInput        { get; private set; }
    public bool    JumpInputStop    { get; private set; }
    public bool    DashInput        { get; private set; }
    public bool    CrouchInput      { get; private set; }
    public bool    GrabInput        { get; private set; }
    public bool    CycleFormForward  { get; private set; }
    public bool    CycleFormBackward { get; private set; }

    private InputActionMap playerMap;
    private InputAction    moveAction;
    private InputAction    jumpAction;
    private InputAction    dashAction;
    private InputAction    crouchAction;
    private InputAction    grabAction;

    private float jumpInputStartTime;
    private float dashInputStartTime;
    private bool    simulationActive;
    private Vector2 simulatedMove;


    private void Awake()
    {
        playerMap    = inputActionsAsset.FindActionMap("Player",  throwIfNotFound: true);
        moveAction   = playerMap.FindAction("Move",   throwIfNotFound: true);
        jumpAction   = playerMap.FindAction("Jump",   throwIfNotFound: true);
        dashAction   = playerMap.FindAction("Dash",   throwIfNotFound: true);
        crouchAction = playerMap.FindAction("Crouch", throwIfNotFound: true);
        grabAction   = playerMap.FindAction("Grab",   throwIfNotFound: true);
    }

    private void OnEnable()
    {
        playerMap.Enable();
        jumpAction.started     += OnJumpStarted;
        jumpAction.canceled    += OnJumpCanceled;
        dashAction.started     += OnDashStarted;
        crouchAction.performed += OnCrouchPerformed;
        crouchAction.canceled  += OnCrouchCanceled;
        grabAction.performed   += OnGrabPerformed;
        grabAction.canceled    += OnGrabCanceled;
    }

    private void OnDisable()
    {
        jumpAction.started     -= OnJumpStarted;
        jumpAction.canceled    -= OnJumpCanceled;
        dashAction.started     -= OnDashStarted;
        crouchAction.performed -= OnCrouchPerformed;
        crouchAction.canceled  -= OnCrouchCanceled;
        grabAction.performed   -= OnGrabPerformed;
        grabAction.canceled    -= OnGrabCanceled;
        playerMap.Disable();
    }

private void Update()
    {
        RawMovementInput = simulationActive ? simulatedMove : moveAction.ReadValue<Vector2>();
        NormInputX       = Mathf.RoundToInt(RawMovementInput.x);
        NormInputY       = Mathf.RoundToInt(RawMovementInput.y);
        CheckJumpInputHoldTime();
        CheckDashInputHoldTime();
        CycleFormForward  = Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame;
        CycleFormBackward = Keyboard.current != null && Keyboard.current.qKey.wasPressedThisFrame;
    }

    public void UseCycleFormForward()  => CycleFormForward  = false;
    public void UseCycleFormBackward() => CycleFormBackward = false;

    private void OnJumpStarted(InputAction.CallbackContext ctx)
    {
        JumpInput         = true;
        JumpInputStop     = false;
        jumpInputStartTime = Time.time;
    }

    private void OnJumpCanceled(InputAction.CallbackContext ctx)  => JumpInputStop  = true;
    private void OnDashStarted(InputAction.CallbackContext ctx)
    {
        DashInput         = true;
        dashInputStartTime = Time.time;
    }

    private void OnCrouchPerformed(InputAction.CallbackContext ctx) => CrouchInput = true;
    private void OnCrouchCanceled(InputAction.CallbackContext ctx)  => CrouchInput = false;
    private void OnGrabPerformed(InputAction.CallbackContext ctx)   => GrabInput   = true;
    private void OnGrabCanceled(InputAction.CallbackContext ctx)    => GrabInput   = false;

    public void UseJumpInput() => JumpInput  = false;
    public void UseDashInput() => DashInput  = false;

    // ── Simulation API ───────────────────────────────────────────────
    public void SimulateMove(Vector2 direction)
    {
        simulationActive = true;
        simulatedMove    = direction;
    }

    public void SimulateJumpPress()
    {
        JumpInput          = true;
        JumpInputStop      = false;
        jumpInputStartTime = float.MaxValue; // prevent auto-expiry
    }

    public void SimulateJumpRelease() { JumpInputStop = true; JumpInput = false; }

    public void SimulateDash()
    {
        DashInput          = true;
        dashInputStartTime = float.MaxValue;
    }

    public void SimulateCrouch(bool held) { CrouchInput = held; }
    public void SimulateGrab(bool held)   { GrabInput   = held; }

    public void StopSimulation()
    {
        simulationActive = false;
        simulatedMove    = Vector2.zero;
        JumpInput        = false;
        JumpInputStop    = false;
        DashInput        = false;
        CrouchInput      = false;
        GrabInput        = false;
    }


    private void CheckJumpInputHoldTime()
    {
        if (Time.time >= jumpInputStartTime + inputHoldTime)
            JumpInput = false;
    }

    private void CheckDashInputHoldTime()
    {
        if (Time.time >= dashInputStartTime + inputHoldTime)
            DashInput = false;
    }
}
