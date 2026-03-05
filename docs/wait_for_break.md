# wait_for_break

**Category:** Execution control
**Read-only:** Yes

## Description
Polls Visual Studio until it enters Break mode (a breakpoint is hit).
Use this after sending a chat request to Sydney to wait for execution to pause.

## Parameters
| Name           | Type | Required | Default | Description                                   |
|----------------|------|----------|---------|-----------------------------------------------|
| timeoutSeconds | int  | no       | 60      | Maximum seconds to wait before giving up      |

## Returns
`"Breakpoint hit — VS is now in Break mode. Use get_stack_trace and get_variables to inspect."`

Throws `TimeoutException` if Break mode is not reached within the timeout.

## Example
```
wait_for_break(timeoutSeconds: 30)
```

## Notes
- Polling interval is 300 ms (defined in `SydneyConfig.BreakPollIntervalMs`).
- After this returns, call `get_stack_trace` and `get_variables` to inspect the paused state.
- If the request finishes without hitting a breakpoint, check that the breakpoint is set correctly.
