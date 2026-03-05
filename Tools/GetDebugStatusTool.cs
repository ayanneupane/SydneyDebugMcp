// CLAUDE: GetDebugStatusTool.cs
// Exposes get_debug_status — returns Break / Running / Design.
// Useful to check whether VS is currently paused before calling inspection tools.

using System.ComponentModel;
using ModelContextProtocol.Server;
using SydneyDebugMcp.EnvDte;

namespace SydneyDebugMcp.Tools;

[McpServerToolType]
internal sealed class GetDebugStatusTool
{
    [McpServerTool(Name = "get_debug_status", ReadOnly = true)]
    [Description(
        "Returns the current Visual Studio debugger state: 'Break' (paused at breakpoint), " +
        "'Running' (executing), or 'Design' (not debugging).")]
    public static async Task<string> GetDebugStatus(VsDebugger debugger, CancellationToken ct)
    {
        var status = await debugger.GetDebugStatusAsync(ct);
        return $"VS debugger status: {status}";
    }
}
