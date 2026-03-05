// CLAUDE: EvaluateExpressionTool.cs
// Exposes evaluate_expression — evaluates a C# expression in the current stack frame context.
// Useful for inspecting nested properties or computed values not shown by get_variables.

using System.ComponentModel;
using ModelContextProtocol.Server;
using SydneyDebugMcp.EnvDte;

namespace SydneyDebugMcp.Tools;

[McpServerToolType]
internal sealed class EvaluateExpressionTool
{
    [McpServerTool(Name = "evaluate_expression", ReadOnly = true)]
    [Description(
        "Evaluates a C# expression in the context of the current stack frame while VS is in Break mode. " +
        "Examples: 'request.Conversation.Id', 'response.ResponseType', 'myList.Count'.")]
    public static async Task<string> EvaluateExpression(
        VsDebugger debugger,
        [Description("C# expression to evaluate (use the variable names visible in the current scope)")] string expression,
        CancellationToken ct = default)
    {
        var result = await debugger.EvaluateExpressionAsync(expression, ct);
        if (!result.IsValid)
            return $"Expression '{expression}' could not be evaluated. Value: {result.Value}";
        return $"{expression} ({result.Type}) = {result.Value}";
    }
}
