// CLAUDE: WaitForBreakTool.cs
// Exposes wait_for_break — polls until VS enters Break mode (breakpoint hit).
// Typical use: call after sending a request to Sydney, then call get_stack_trace / get_variables.

using System.ComponentModel;
using ModelContextProtocol.Server;
using SydneyDebugMcp.EnvDte;

namespace SydneyDebugMcp.Tools;

[McpServerToolType]
internal sealed class WaitForBreakTool
{
    [McpServerTool(Name = "wait_for_break", ReadOnly = true)]
    [Description(
        "Polls until Visual Studio enters Break mode (i.e. a breakpoint is hit). " +
        "Use after sending a request via the browser to wait for the breakpoint to trigger. " +
        "Returns as soon as Break mode is detected or throws on timeout.")]
    public static async Task<string> WaitForBreak(
        VsDebugger debugger,
        [Description("Maximum seconds to wait before giving up (default: 60)")] int timeoutSeconds = 60,
        CancellationToken ct = default)
    {
        await debugger.WaitForBreakAsync(timeoutSeconds, ct);
        return "Breakpoint hit — VS is now in Break mode. Use get_stack_trace and get_variables to inspect.";
    }
}
