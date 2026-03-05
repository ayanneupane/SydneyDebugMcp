// CLAUDE: SydneyConfig.cs
// Central place for all environment-specific constants.
// When the VS version changes, update VsProgId.
// When Sydney's solution path changes, update SolutionFileName / DefaultBreakpointFile.
// MaxStackFrames, BreakPollIntervalMs, ExpressionTimeoutMs tune debugger behaviour — adjust if needed.

namespace SydneyDebugMcp.Config;

internal static class SydneyConfig
{
    /// <summary>ProgID for the running VS instance (VS 2025 Insiders = 18.0).</summary>
    public const string VsProgId = "VisualStudio.DTE.18.0";

    /// <summary>Solution filename used to identify the correct VS instance.</summary>
    public const string SolutionFileName = "Microsoft.Falcon.TuringBot.sln";

    /// <summary>Base URL for the Copilot Dev UI pointing at the local Sydney instance.</summary>
    public const string DevUiUrl =
        "https://aka.ms/copilotdevui?optionsSets=enterprise_flux_work,enterprise_flux_web,flux_hint" +
        "&endpoint=ws://localhost:86/ChatHub&timeoutMillis=110000";

    /// <summary>Default breakpoint: first line of InitializeRequestContext, hit on every request.</summary>
    public const string DefaultBreakpointFile =
        @"C:\Sydney\services\TuringBot\src\Service\Implementation\RequestContextInitializer\RequestContextInitializer.cs";

    public const int DefaultBreakpointLine = 255;

    /// <summary>Maximum number of stack frames returned by get_stack_trace.</summary>
    public const int MaxStackFrames = 20;

    /// <summary>Polling interval (ms) used by WaitForBreakAsync.</summary>
    public const int BreakPollIntervalMs = 300;

    /// <summary>Timeout (ms) passed to VS for evaluate_expression calls.</summary>
    public const int ExpressionTimeoutMs = 3000;
}
