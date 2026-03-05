# step_into

**Category:** Execution control
**Read-only:** No

## Description
Steps into the current source line (F11 in VS).
If the current statement contains a function call, execution moves into that function.

## Parameters
None.

## Returns
`"Stepped into. Use get_variables or get_stack_trace to inspect the new state."`

## Example
```
step_into()
```

## Notes
- VS must be in Break mode.
- If the current line has no function call, this behaves like `step_over`.
- Use `get_stack_trace` after to confirm which frame you entered.
