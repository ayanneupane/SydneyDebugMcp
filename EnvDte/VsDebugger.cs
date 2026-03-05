// CLAUDE: VsDebugger.cs
// Core service that wraps EnvDTE COM automation to control the VS debugger.
//
// THREADING RULE: ALL COM calls must happen on the dedicated STA thread — never call _dte or Dbg
// directly from an async/thread-pool thread or you will get RPC_E_WRONG_THREAD.
// The BlockingCollection<Action> queue + STA thread pattern is the correct way to marshal work.
// Add new debug operations by following the existing RunAsync(() => { ... }) pattern.
// EnsureConnected() is called inside each RunAsync lambda — do not call it from outside the queue.

using System.Collections.Concurrent;
using EnvDTE;
using EnvDTE80;
using SydneyDebugMcp.Config;

namespace SydneyDebugMcp.EnvDte;

/// <summary>
/// Singleton service that wraps the EnvDTE COM connection and marshals all calls
/// onto a dedicated STA thread (required for COM interop with Visual Studio).
/// Thread-safe: all public methods may be called from any thread.
/// </summary>
internal sealed class VsDebugger : IDisposable
{
    private readonly BlockingCollection<Action> _queue = new();
    private DTE2? _dte;
    private string? _solutionDirectory;
    private bool _disposed;

    public string? SolutionDirectory => _solutionDirectory;  // safe: string ref write is atomic

    public VsDebugger()
    {
        var thread = new System.Threading.Thread(RunLoop)
        {
            IsBackground = true,
            Name = "VsDebugger-STA"
        };
        thread.SetApartmentState(System.Threading.ApartmentState.STA);
        thread.Start();
    }

    // ── STA dispatch ──────────────────────────────────────────────────────────

    private void RunLoop()
    {
        foreach (var action in _queue.GetConsumingEnumerable())
            action();
    }

    /// <summary>Executes a function on the STA thread and returns the result.</summary>
    public async Task<T> RunAsync<T>(Func<T> func, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        var tcs = new TaskCompletionSource<T>(TaskCreationOptions.RunContinuationsAsynchronously);
        _queue.Add(() =>
        {
            try   { tcs.SetResult(func()); }
            catch (Exception ex) { tcs.SetException(ex); }
        });
        return await tcs.Task.WaitAsync(ct);
    }

    /// <summary>Executes an action on the STA thread.</summary>
    public Task RunAsync(Action action, CancellationToken ct = default)
        => RunAsync<bool>(() => { action(); return true; }, ct);

    // ── Connection ────────────────────────────────────────────────────────────

    /// <summary>Connects (or reconnects) to VS. Called from STA thread.</summary>
    private void EnsureConnected()
    {
        if (_dte is null)
        {
            _dte = VsConnection.FindSydneyInstance();
            _solutionDirectory = Path.GetDirectoryName(_dte.Solution.FullName);
        }
    }

    private string ResolveFilePath(string path)
    {
        if (Path.IsPathRooted(path)) return path;
        if (_solutionDirectory is null)
            throw new InvalidOperationException("Not connected to VS — call connect_to_vs first.");
        return Path.Combine(_solutionDirectory, path);
    }

    private DTE2 Dte => _dte!;
    private Debugger2 Dbg => (Debugger2)_dte!.Debugger;

    /// <summary>Explicitly connects to the VS instance. Idempotent.</summary>
    public Task ConnectAsync(CancellationToken ct = default)
        => RunAsync(EnsureConnected, ct);

    public bool IsConnected => _dte is not null;

    // ── Status ────────────────────────────────────────────────────────────────

    public Task<string> GetDebugStatusAsync(CancellationToken ct = default)
        => RunAsync(() =>
        {
            EnsureConnected();
            return Dbg.CurrentMode switch
            {
                dbgDebugMode.dbgBreakMode  => "Break",
                dbgDebugMode.dbgRunMode    => "Running",
                dbgDebugMode.dbgDesignMode => "Design (not debugging)",
                _                          => "Unknown"
            };
        }, ct);

    // ── Breakpoints ───────────────────────────────────────────────────────────

    public Task SetBreakpointAsync(string file, int line, CancellationToken ct = default)
        => RunAsync(() =>
        {
            EnsureConnected();
            var resolved = ResolveFilePath(file);
            var dbg = Dbg;
            foreach (Breakpoint bp in dbg.Breakpoints)
            {
                if (bp.File.Equals(resolved, StringComparison.OrdinalIgnoreCase) && bp.FileLine == line)
                { bp.Delete(); break; }
            }
            dbg.Breakpoints.Add(File: resolved, Line: line);
        }, ct);

    public Task RemoveBreakpointAsync(string file, int line, CancellationToken ct = default)
        => RunAsync(() =>
        {
            EnsureConnected();
            var resolved = ResolveFilePath(file);
            foreach (Breakpoint bp in Dbg.Breakpoints)
            {
                if (bp.File.Equals(resolved, StringComparison.OrdinalIgnoreCase) && bp.FileLine == line)
                { bp.Delete(); return; }
            }
        }, ct);

    public Task<List<BreakpointInfo>> ListBreakpointsAsync(CancellationToken ct = default)
        => RunAsync(() =>
        {
            EnsureConnected();
            var list = new List<BreakpointInfo>();
            foreach (Breakpoint bp in Dbg.Breakpoints)
                list.Add(new(bp.File, bp.FileLine, bp.Enabled));
            return list;
        }, ct);

    // ── Execution ─────────────────────────────────────────────────────────────

    public Task ContinueAsync(CancellationToken ct = default)
        => RunAsync(() => { EnsureConnected(); Dbg.Go(WaitForBreakOrEnd: false); }, ct);

    public Task StepOverAsync(CancellationToken ct = default)
        => RunAsync(() => { EnsureConnected(); Dbg.StepOver(WaitForBreakOrEnd: true); }, ct);

    public Task StepIntoAsync(CancellationToken ct = default)
        => RunAsync(() => { EnsureConnected(); Dbg.StepInto(WaitForBreakOrEnd: true); }, ct);

    public Task StepOutAsync(CancellationToken ct = default)
        => RunAsync(() => { EnsureConnected(); Dbg.StepOut(WaitForBreakOrEnd: true); }, ct);

    // ── Wait for break ────────────────────────────────────────────────────────

    public async Task WaitForBreakAsync(int timeoutSeconds = 60, CancellationToken ct = default)
    {
        var deadline = DateTime.UtcNow.AddSeconds(timeoutSeconds);
        while (true)
        {
            ct.ThrowIfCancellationRequested();
            var mode = await RunAsync(() => { EnsureConnected(); return Dbg.CurrentMode; }, ct);
            if (mode == dbgDebugMode.dbgBreakMode) return;
            if (DateTime.UtcNow > deadline)
                throw new TimeoutException($"Breakpoint not hit within {timeoutSeconds}s.");
            await Task.Delay(SydneyConfig.BreakPollIntervalMs, ct);
        }
    }

    // ── Inspection ────────────────────────────────────────────────────────────

    public Task<List<StackFrameInfo>> GetStackTraceAsync(CancellationToken ct = default)
        => RunAsync(() =>
        {
            EnsureConnected();
            var frames = new List<StackFrameInfo>();
            int i = 0;
            foreach (EnvDTE.StackFrame frame in Dbg.CurrentThread.StackFrames)
            {
                frames.Add(new(frame.FunctionName, frame.Module));
                if (++i >= SydneyConfig.MaxStackFrames) break;
            }
            return frames;
        }, ct);

    public Task<List<VariableInfo>> GetVariablesAsync(int frameIndex = 1, CancellationToken ct = default)
        => RunAsync(() =>
        {
            EnsureConnected();
            var vars = new List<VariableInfo>();
            var frame = (EnvDTE.StackFrame)Dbg.CurrentThread.StackFrames.Item(frameIndex);
            foreach (Expression local in frame.Locals)
                vars.Add(new(local.Name, local.Type, local.Value));
            return vars;
        }, ct);

    public Task<EvalResult> EvaluateExpressionAsync(string expression, CancellationToken ct = default)
        => RunAsync(() =>
        {
            EnsureConnected();
            var expr = Dbg.GetExpression(expression, UseAutoExpandRules: false, Timeout: SydneyConfig.ExpressionTimeoutMs);
            return new EvalResult(expr.Name, expr.Type, expr.Value, expr.IsValidValue);
        }, ct);

    // ── IDisposable ───────────────────────────────────────────────────────────

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        _queue.CompleteAdding();
    }
}

// ── Value types returned by VsDebugger ───────────────────────────────────────

internal sealed record BreakpointInfo(string File, int Line, bool Enabled);
internal sealed record StackFrameInfo(string Function, string Module);
internal sealed record VariableInfo(string Name, string Type, string Value);
internal sealed record EvalResult(string Name, string Type, string Value, bool IsValid);
