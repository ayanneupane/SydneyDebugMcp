// CLAUDE: ContinueExecutionTool.cs
// Exposes continue_execution — resumes Sydney execution from a breakpoint (F5 in VS).

using System.ComponentModel;
using ModelContextProtocol.Server;
using SydneyDebugMcp.EnvDte;

namespace SydneyDebugMcp.Tools;

[McpServerToolType]
internal sealed class ContinueExecutionTool
{
    [McpServerTool(Name = "continue_execution")]
    [Description(
        "Resumes execution from a breakpoint (equivalent to F5 / Continue in VS). " +
        "Sydney will keep running until the next breakpoint is hit or the request completes.")]
    public static async Task<string> ContinueExecution(VsDebugger debugger, CancellationToken ct)
    {
        await debugger.ContinueAsync(ct);
        return "Execution resumed.";
    }
}
