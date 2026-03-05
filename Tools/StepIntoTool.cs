// CLAUDE: StepIntoTool.cs
// Exposes step_into — steps into the called method on the current line (F11 in VS).

using System.ComponentModel;
using ModelContextProtocol.Server;
using SydneyDebugMcp.EnvDte;

namespace SydneyDebugMcp.Tools;

[McpServerToolType]
internal sealed class StepIntoTool
{
    [McpServerTool(Name = "step_into")]
    [Description(
        "Steps into the current source line (F11 in VS). " +
        "Enters the called method if the current statement is a function call.")]
    public static async Task<string> StepInto(VsDebugger debugger, CancellationToken ct)
    {
        await debugger.StepIntoAsync(ct);
        return $"Stepped into. {ToolMessages.AfterStep}";
    }
}
