# SydneyDebugMcp — Tool Reference

MCP server for debugging the Sydney (`Microsoft.Falcon.TuringBot`) codebase via Visual Studio COM/EnvDTE.

## Typical debugging workflow

1. [`connect_to_vs`](connect_to_vs.md) — attach to the running VS instance
2. [`set_breakpoint`](set_breakpoint.md) — set a breakpoint (e.g. `RequestContextInitializer.cs:255`)
3. *(send a chat request to Sydney using a separate tool or browser)*
4. [`wait_for_break`](wait_for_break.md) — wait until VS pauses at the breakpoint
5. [`get_stack_trace`](get_stack_trace.md) — see the call stack
6. [`get_variables`](get_variables.md) — inspect locals in the current frame
7. [`evaluate_expression`](evaluate_expression.md) — drill into nested values
8. [`step_over`](step_over.md) / [`step_into`](step_into.md) / [`step_out`](step_out.md) — navigate code
9. [`continue_execution`](continue_execution.md) — resume when done

---

## Tool index

### Connection
| Tool | Description |
|------|-------------|
| [connect_to_vs](connect_to_vs.md) | Connect to the VS instance with Sydney loaded |
| [get_debug_status](get_debug_status.md) | Get current debugger mode (Break / Running / Design) |

### Breakpoints
| Tool | Description |
|------|-------------|
| [set_breakpoint](set_breakpoint.md) | Set a breakpoint at file:line |
| [remove_breakpoint](remove_breakpoint.md) | Remove a breakpoint at file:line |
| [list_breakpoints](list_breakpoints.md) | List all currently set breakpoints |

### Execution control
| Tool | Description |
|------|-------------|
| [continue_execution](continue_execution.md) | Resume from a breakpoint (F5) |
| [step_over](step_over.md) | Step over the current line (F10) |
| [step_into](step_into.md) | Step into a called method (F11) |
| [step_out](step_out.md) | Step out of the current method (Shift+F11) |
| [wait_for_break](wait_for_break.md) | Poll until VS enters Break mode |

### Inspection
| Tool | Description |
|------|-------------|
| [get_stack_trace](get_stack_trace.md) | Get the current call stack |
| [get_variables](get_variables.md) | Get local variables for a stack frame |
| [evaluate_expression](evaluate_expression.md) | Evaluate a C# expression in the current frame |
