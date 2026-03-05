# get_variables

**Category:** Inspection
**Read-only:** Yes

## Description
Returns the local variables for a specific stack frame while VS is in Break mode.
Shows each variable's name, type, and value.

## Parameters
| Name       | Type | Required | Default | Description                                        |
|------------|------|----------|---------|----------------------------------------------------|
| frameIndex | int  | no       | 1       | Stack frame index (1 = top/current, 2 = caller…)   |

## Returns
A formatted variable list, e.g.:
```
Locals (frame 1, 3 variable(s)):
  request                        (TuringBotRequest) = {Microsoft.Falcon.TuringBot...}
  response                       (TuringBotResponse) = {Microsoft.Falcon.TuringBot...}
  apiName                        (string) = "Chat"
```

Returns `"No locals in frame N (is VS in Break mode?)."` if not paused or frame is empty.

## Example
```
get_variables(frameIndex: 1)
```

## Notes
- Frame indices correspond to `get_stack_trace` output (frame [1] = current method).
- For deeply nested values, use `evaluate_expression` to drill into properties.
- If the frame index is out of range, an exception is surfaced as an MCP error.
