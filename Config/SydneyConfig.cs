// CLAUDE: SydneyConfig.cs
// Central place for all environment-specific constants.
// When Sydney's solution path changes, update SolutionFileName / DefaultBreakpointFile.
// MaxStackFrames, BreakPollIntervalMs, ExpressionTimeoutMs tune debugger behaviour — adjust if needed.

namespace SydneyDebugMcp.Config;

internal static class SydneyConfig
{
    /// <summary>Solution filename used to identify the correct VS instance.</summary>
    public const string SolutionFileName = "Microsoft.Falcon.TuringBot.sln";

    /// <summary>Base URL for the Copilot Dev UI pointing at the local Sydney instance.</summary>
    public const string DevUiUrl =
        "https://aka.ms/copilotdevui?optionsSets=enterprise_flux_work,enterprise_flux_web,flux_hint" +
        "&endpoint=ws://localhost:86/ChatHub&timeoutMillis=110000";

    /// <summary>Default breakpoint (relative to solution dir): first line of InitializeRequestContext, hit on every request.</summary>
    public const string DefaultBreakpointFile =
        @"src\Service\Implementation\RequestContextInitializer\RequestContextInitializer.cs";

    public const int DefaultBreakpointLine = 255;

    /// <summary>Maximum number of stack frames returned by get_stack_trace.</summary>
    public const int MaxStackFrames = 20;

    /// <summary>Polling interval (ms) used by WaitForBreakAsync.</summary>
    public const int BreakPollIntervalMs = 300;

    /// <summary>Timeout (ms) passed to VS for evaluate_expression calls.</summary>
    public const int ExpressionTimeoutMs = 3000;
}
