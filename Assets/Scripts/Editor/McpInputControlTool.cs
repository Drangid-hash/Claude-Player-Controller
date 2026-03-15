using MCPForUnity.Editor.Helpers;
using MCPForUnity.Editor.Tools;
using Newtonsoft.Json.Linq;
using UnityEngine;

/// <summary>
/// MCP tool for sending simulated player inputs during Play mode.
/// Allows AI-driven testing of movement states without hardware input.
/// </summary>
[McpForUnityTool("simulate_player_input",
    Description = "Simulate player inputs during Play mode for AI-driven testing. " +
                  "Actions: move (x,y), jump_press, jump_release, dash, crouch (held bool), grab (held bool), stop.",
    Group = "testing",
    AutoRegister = true)]
public static class McpInputControlTool
{
    public static object HandleCommand(JObject @params)
    {
        if (!Application.isPlaying)
            return new ErrorResponse("Game must be running (press Play first).");

        var playerGO = GameObject.Find("Player");
        if (playerGO == null)
            return new ErrorResponse("Player GameObject not found in scene.");

        var handler = playerGO.GetComponent<PlayerInputHandler>();
        if (handler == null)
            return new ErrorResponse("PlayerInputHandler component not found on Player.");

        string action = @params["action"]?.ToString() ?? "";

        switch (action)
        {
            case "move":
                float x = @params["x"]?.Value<float>() ?? 0f;
                float y = @params["y"]?.Value<float>() ?? 0f;
                handler.SimulateMove(new Vector2(x, y));
                return new SuccessResponse($"Move set to ({x}, {y})");

            case "jump_press":
                handler.SimulateJumpPress();
                return new SuccessResponse("Jump pressed");

            case "jump_release":
                handler.SimulateJumpRelease();
                return new SuccessResponse("Jump released");

            case "dash":
                handler.SimulateDash();
                return new SuccessResponse("Dash triggered");

            case "crouch":
                bool crouch = @params["held"]?.Value<bool>() ?? true;
                handler.SimulateCrouch(crouch);
                return new SuccessResponse($"Crouch held={crouch}");

            case "grab":
                bool grab = @params["held"]?.Value<bool>() ?? true;
                handler.SimulateGrab(grab);
                return new SuccessResponse($"Grab held={grab}");

            case "stop":
                handler.StopSimulation();
                return new SuccessResponse("All simulation cleared — hardware input restored");

            default:
                return new ErrorResponse(
                    $"Unknown action '{action}'. Valid: move, jump_press, jump_release, dash, crouch, grab, stop");
        }
    }
}
