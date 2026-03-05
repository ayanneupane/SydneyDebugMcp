// CLAUDE: ToolMessages.cs
// Shared string constants used across multiple tool files.
// Add new shared messages here instead of duplicating them per-tool.

namespace SydneyDebugMcp.Tools;

internal static class ToolMessages
{
    internal const string AfterStep =
        "Use get_variables or get_stack_trace to inspect the new state.";
}
