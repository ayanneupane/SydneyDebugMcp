# step_out

**Category:** Execution control
**Read-only:** No

## Description
Steps out of the current method (Shift+F11 in VS).
Executes until the current method returns, then pauses in the caller.

## Parameters
None.

## Returns
`"Stepped out. Use get_variables or get_stack_trace to inspect the new state."`

## Example
```
step_out()
```

## Notes
- VS must be in Break mode.
- Useful when you've descended too deep and want to return to the caller level.
- Use `get_stack_trace` after to confirm which frame you are now in.
