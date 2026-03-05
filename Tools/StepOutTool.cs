// CLAUDE: StepOutTool.cs
// Exposes step_out — runs until the current method returns, pausing in the caller (Shift+F11 in VS).

using System.ComponentModel;
using ModelContextProtocol.Server;
using SydneyDebugMcp.EnvDte;

namespace SydneyDebugMcp.Tools;

[McpServerToolType]
internal sealed class StepOutTool
{
    [McpServerTool(Name = "step_out")]
    [Description(
        "Steps out of the current method (Shift+F11 in VS). " +
        "Executes until the current method returns, then pauses in the caller.")]
    public static async Task<string> StepOut(VsDebugger debugger, CancellationToken ct)
    {
        await debugger.StepOutAsync(ct);
        return $"Stepped out. {ToolMessages.AfterStep}";
    }
}
