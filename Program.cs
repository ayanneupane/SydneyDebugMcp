// CLAUDE: Program.cs
// Entry point — wires up DI and registers all 13 MCP tool classes.
// VsDebugger is registered as a singleton; the MCP framework injects it automatically
// into each static tool method that declares it as a parameter.
// To add a new tool: create a new sealed class in Tools/ with [McpServerToolType],
// then add a .WithTools<YourNewTool>() call below.

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using ModelContextProtocol.Protocol.Types;
using ModelContextProtocol.Server;
using SydneyDebugMcp.EnvDte;
using SydneyDebugMcp.Tools;

var builder = Host.CreateApplicationBuilder(args);

builder.Services
    .AddSingleton<VsDebugger>()
    .AddMcpServer(options =>
    {
        options.ServerInfo = new Implementation
        {
            Name    = "sydney-debug",
            Version = "1.0.0"
        };
        options.ServerInstructions =
            "MCP server for debugging the Sydney (Microsoft.Falcon.TuringBot) codebase. " +
            "Controls the Visual Studio debugger via COM/EnvDTE: set breakpoints, step through " +
            "code, inspect call stacks and local variables. " +
            "Typical workflow: " +
            "1. connect_to_vs  " +
            "2. set_breakpoint  " +
            "3. (use a separate tool to send a request to Sydney)  " +
            "4. wait_for_break  " +
            "5. get_stack_trace / get_variables / evaluate_expression  " +
            "6. step_over / step_into / step_out as needed  " +
            "7. continue_execution when done.";
    })
    .WithStdioServerTransport()
    .WithTools<ConnectToVsTool>()
    .WithTools<GetDebugStatusTool>()
    .WithTools<SetBreakpointTool>()
    .WithTools<RemoveBreakpointTool>()
    .WithTools<ListBreakpointsTool>()
    .WithTools<ContinueExecutionTool>()
    .WithTools<StepOverTool>()
    .WithTools<StepIntoTool>()
    .WithTools<StepOutTool>()
    .WithTools<WaitForBreakTool>()
    .WithTools<GetStackTraceTool>()
    .WithTools<GetVariablesTool>()
    .WithTools<EvaluateExpressionTool>();

await builder.Build().RunAsync();
