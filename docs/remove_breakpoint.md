# remove_breakpoint

**Category:** Breakpoints
**Read-only:** No

## Description
Removes the breakpoint at the given file and line number. No-op if no breakpoint exists there.

## Parameters
| Name | Type   | Required | Description                      |
|------|--------|----------|----------------------------------|
| file | string | yes      | Absolute path to the source file |
| line | int    | yes      | 1-based line number              |

## Returns
Confirmation string, e.g. `Breakpoint removed (if it existed) at RequestContextInitializer.cs:255`

## Example
```
remove_breakpoint(
  file: "C:\Sydney\services\TuringBot\src\Service\Implementation\RequestContextInitializer\RequestContextInitializer.cs",
  line: 255
)
```

## Notes
- Safe to call even if no breakpoint exists at that location.
- Use `list_breakpoints` after to confirm removal.
