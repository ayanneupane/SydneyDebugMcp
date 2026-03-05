// CLAUDE: StepOverTool.cs
// Exposes step_over — executes one source line without entering called methods (F10 in VS).

using System.ComponentModel;
using ModelContextProtocol.Server;
using SydneyDebugMcp.EnvDte;

namespace SydneyDebugMcp.Tools;

[McpServerToolType]
internal sealed class StepOverTool
{
    [McpServerTool(Name = "step_over")]
    [Description(
        "Steps over the current source line (F10 in VS). " +
        "Executes the current statement without entering called methods.")]
    public static async Task<string> StepOver(VsDebugger debugger, CancellationToken ct)
    {
        await debugger.StepOverAsync(ct);
        return $"Stepped over. {ToolMessages.AfterStep}";
    }
}
