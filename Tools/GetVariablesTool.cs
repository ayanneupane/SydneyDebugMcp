// CLAUDE: GetVariablesTool.cs
// Exposes get_variables — returns local variables for a specific stack frame when VS is in Break mode.
// Frame 1 = top of stack (current method).

using System.ComponentModel;
using System.Text;
using ModelContextProtocol.Server;
using SydneyDebugMcp.EnvDte;

namespace SydneyDebugMcp.Tools;

[McpServerToolType]
internal sealed class GetVariablesTool
{
    [McpServerTool(Name = "get_variables", ReadOnly = true)]
    [Description(
        "Returns local variables for a specific stack frame while VS is in Break mode. " +
        "Frame 1 = top of stack (current method). Shows name, type, and value.")]
    public static async Task<string> GetVariables(
        VsDebugger debugger,
        [Description("Stack frame index (1 = top/current frame, 2 = caller, etc.)")] int frameIndex = 1,
        CancellationToken ct = default)
    {
        var vars = await debugger.GetVariablesAsync(frameIndex, ct);
        if (vars.Count == 0)
            return $"No locals in frame {frameIndex} (is VS in Break mode?).";

        var sb = new StringBuilder($"Locals (frame {frameIndex}, {vars.Count} variable(s)):\n");
        foreach (var v in vars)
            sb.AppendLine($"  {v.Name,-30} ({v.Type}) = {v.Value}");
        return sb.ToString().TrimEnd();
    }
}
