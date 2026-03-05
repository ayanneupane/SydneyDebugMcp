# continue_execution

**Category:** Execution control
**Read-only:** No

## Description
Resumes execution from a breakpoint (equivalent to pressing F5 / Continue in Visual Studio).
Sydney will keep running until the next breakpoint is hit or the request completes.

## Parameters
None.

## Returns
`"Execution resumed."`

## Example
```
continue_execution()
```

## Notes
- VS must be in Break mode. If it is not, this may do nothing or throw.
- After calling this, use `wait_for_break` to wait for the next breakpoint hit.
