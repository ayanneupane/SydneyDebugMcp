// CLAUDE: ListBreakpointsTool.cs
// Exposes list_breakpoints — enumerates all breakpoints currently registered in VS.

using System.ComponentModel;
using System.Text;
using ModelContextProtocol.Server;
using SydneyDebugMcp.EnvDte;

namespace SydneyDebugMcp.Tools;

[McpServerToolType]
internal sealed class ListBreakpointsTool
{
    [McpServerTool(Name = "list_breakpoints", ReadOnly = true)]
    [Description("Lists all breakpoints currently set in Visual Studio.")]
    public static async Task<string> ListBreakpoints(VsDebugger debugger, CancellationToken ct)
    {
        var bps = await debugger.ListBreakpointsAsync(ct);
        if (bps.Count == 0)
            return "No breakpoints set.";

        var sb = new StringBuilder($"{bps.Count} breakpoint(s):\n");
        foreach (var bp in bps)
            sb.AppendLine($"  [{(bp.Enabled ? "x" : " ")}] {Path.GetFileName(bp.File)}:{bp.Line}  ({bp.File})");
        return sb.ToString().TrimEnd();
    }
}
