using MCPForUnity.Editor.Helpers;
using MCPForUnity.Editor.Tools;
using Newtonsoft.Json.Linq;
using UnityEngine;

/// <summary>
/// MCP tool for reading current player state during Play mode.
/// Use after simulate_player_input to verify outcomes.
/// </summary>
[McpForUnityTool("get_player_state",
    Description = "Read the current player state, position, velocity, and input during Play mode. " +
                  "Use after simulate_player_input to verify state transitions.",
    Group = "testing",
    AutoRegister = true)]
public static class McpGetPlayerStateTool
{
    public static object HandleCommand(JObject @params)
    {
        if (!Application.isPlaying)
            return new ErrorResponse("Game must be running.");

        var playerGO = GameObject.Find("Player");
        if (playerGO == null)
            return new ErrorResponse("Player GameObject not found.");

        var player  = playerGO.GetComponent<Player>();
        var handler = playerGO.GetComponent<PlayerInputHandler>();
        var rb      = playerGO.GetComponent<Rigidbody2D>();

        if (player == null)
            return new ErrorResponse("Player component not found.");

        string stateName = player.StateMachine?.CurrentState?
            .GetType().Name
            .Replace("Player", "").Replace("State", "")
            ?? "Unknown";

        var pos = playerGO.transform.position;
        var vel = rb != null ? rb.linearVelocity : Vector2.zero;

        return new SuccessResponse("Player state retrieved", new
        {
            state          = stateName,
            position       = new { x = Mathf.Round(pos.x * 100f) / 100f, y = Mathf.Round(pos.y * 100f) / 100f },
            velocity       = new { x = Mathf.Round(vel.x * 100f) / 100f, y = Mathf.Round(vel.y * 100f) / 100f },
            facingDirection = player.FacingDirection,
            input = handler != null ? (object)new
            {
                moveX  = handler.NormInputX,
                moveY  = handler.NormInputY,
                jump   = handler.JumpInput,
                dash   = handler.DashInput,
                crouch = handler.CrouchInput,
                grab   = handler.GrabInput
            } : null
        });
    }
}
