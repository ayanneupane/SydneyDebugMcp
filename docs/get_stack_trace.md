# get_stack_trace

**Category:** Inspection
**Read-only:** Yes

## Description
Returns the call stack of the current thread while VS is in Break mode.
Shows up to 20 frames with function name and module.

## Parameters
None.

## Returns
A formatted call stack, e.g.:
```
Call stack (5 frame(s)):
  [1] Microsoft.Falcon.TuringBot.Implementation.RequestContextInitializer.InitializeRequestContext  [Microsoft.Falcon.TuringBot]
  [2] ...
```

Returns `"No stack frames available (is VS in Break mode?)."` if not paused.

## Example
```
get_stack_trace()
```

## Notes
- Frame [1] is the top of the stack (current execution point).
- Use the frame index with `get_variables` to inspect locals in a specific frame.
- Maximum 20 frames are returned (controlled by `SydneyConfig.MaxStackFrames`).
