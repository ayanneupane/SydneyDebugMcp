// CLAUDE: GetStackTraceTool.cs
// Exposes get_stack_trace — returns the call stack (up to MaxStackFrames) when VS is in Break mode.

using System.ComponentModel;
using System.Text;
using ModelContextProtocol.Server;
using SydneyDebugMcp.EnvDte;

namespace SydneyDebugMcp.Tools;

[McpServerToolType]
internal sealed class GetStackTraceTool
{
    [McpServerTool(Name = "get_stack_trace", ReadOnly = true)]
    [Description(
        "Returns the call stack of the current thread while VS is in Break mode. " +
        "Shows up to 20 frames with function name, module, and line number.")]
    public static async Task<string> GetStackTrace(VsDebugger debugger, CancellationToken ct)
    {
        var frames = await debugger.GetStackTraceAsync(ct);
        if (frames.Count == 0)
            return "No stack frames available (is VS in Break mode?).";

        var sb = new StringBuilder($"Call stack ({frames.Count} frame(s)):\n");
        for (int i = 0; i < frames.Count; i++)
        {
            var f = frames[i];
            sb.AppendLine($"  [{i + 1}] {f.Function}  [{f.Module}]");
        }
        return sb.ToString().TrimEnd();
    }
}
