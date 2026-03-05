// CLAUDE: SetBreakpointTool.cs
// Exposes set_breakpoint — adds (or replaces) a breakpoint at a file:line location.
// The canonical test breakpoint is RequestContextInitializer.cs:255 (hit on every Sydney request).

using System.ComponentModel;
using ModelContextProtocol.Server;
using SydneyDebugMcp.EnvDte;

namespace SydneyDebugMcp.Tools;

[McpServerToolType]
internal sealed class SetBreakpointTool
{
    [McpServerTool(Name = "set_breakpoint")]
    [Description(
        "Sets a breakpoint at a specific file path and line number in the Sydney codebase. " +
        "If a breakpoint already exists at that location it is replaced. " +
        "Default breakpoint (hit on every request): RequestContextInitializer.cs:255.")]
    public static async Task<string> SetBreakpoint(
        VsDebugger debugger,
        [Description(@"Path to the source file — absolute, or relative to the solution directory (shown by connect_to_vs). Example: src\Service\Implementation\RequestContextInitializer\RequestContextInitializer.cs")] string file,
        [Description("1-based line number")] int line,
        CancellationToken ct)
    {
        await debugger.SetBreakpointAsync(file, line, ct);
        return $"Breakpoint set at {Path.GetFileName(file)}:{line}";
    }
}
