# get_debug_status

**Category:** Connection
**Read-only:** Yes

## Description
Returns the current Visual Studio debugger mode as a string.

## Parameters
None.

## Returns
One of:
- `"VS debugger status: Break"` — paused at a breakpoint
- `"VS debugger status: Running"` — Sydney is executing
- `"VS debugger status: Design (not debugging)"` — no debug session active

## Example
```
get_debug_status()
```

## Notes
- Call this to check whether VS is in Break mode before using inspection tools.
- If status is "Design", start a debug session in VS first (F5 or the debug launch profile).
