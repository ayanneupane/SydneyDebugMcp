// CLAUDE: RemoveBreakpointTool.cs
// Exposes remove_breakpoint — deletes a breakpoint by file:line (no-op if absent).

using System.ComponentModel;
using ModelContextProtocol.Server;
using SydneyDebugMcp.EnvDte;

namespace SydneyDebugMcp.Tools;

[McpServerToolType]
internal sealed class RemoveBreakpointTool
{
    [McpServerTool(Name = "remove_breakpoint")]
    [Description("Removes the breakpoint at the given file and line. No-op if none exists.")]
    public static async Task<string> RemoveBreakpoint(
        VsDebugger debugger,
        [Description(@"Path to the source file — absolute, or relative to the solution directory (shown by connect_to_vs). Example: src\Service\Implementation\RequestContextInitializer\RequestContextInitializer.cs")] string file,
        [Description("1-based line number")] int line,
        CancellationToken ct)
    {
        await debugger.RemoveBreakpointAsync(file, line, ct);
        return $"Breakpoint removed (if it existed) at {Path.GetFileName(file)}:{line}";
    }
}
