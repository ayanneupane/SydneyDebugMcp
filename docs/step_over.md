# step_over

**Category:** Execution control
**Read-only:** No

## Description
Steps over the current source line (F10 in VS).
Executes the current statement without entering any called methods.

## Parameters
None.

## Returns
`"Stepped over. Use get_variables or get_stack_trace to inspect the new state."`

## Example
```
step_over()
```

## Notes
- VS must be in Break mode.
- After stepping, call `get_variables` or `get_stack_trace` to see what changed.
- Use `step_into` if you want to descend into a called method.
