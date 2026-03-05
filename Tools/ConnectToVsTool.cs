// CLAUDE: ConnectToVsTool.cs
// Exposes the connect_to_vs tool — call this first to establish the COM connection to VS.
// Safe to call multiple times (idempotent); VsDebugger.ConnectAsync is a no-op if already connected.

using System.ComponentModel;
using ModelContextProtocol.Server;
using SydneyDebugMcp.EnvDte;

namespace SydneyDebugMcp.Tools;

[McpServerToolType]
internal sealed class ConnectToVsTool
{
    [McpServerTool(Name = "connect_to_vs", ReadOnly = true)]
    [Description(
        "Connects to the running Visual Studio instance that has the Sydney solution loaded. " +
        "Call this before any other debug tools if you get 'not connected' errors. " +
        "Idempotent — safe to call multiple times.")]
    public static async Task<string> ConnectToVs(VsDebugger debugger, CancellationToken ct)
    {
        await debugger.ConnectAsync(ct);
        return $"Connected to Visual Studio with Sydney solution. Solution root: {debugger.SolutionDirectory}";
    }
}
