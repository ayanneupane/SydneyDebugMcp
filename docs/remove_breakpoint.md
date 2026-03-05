# remove_breakpoint

**Category:** Breakpoints
**Read-only:** No

## Description
Removes the breakpoint at the given file and line number. No-op if no breakpoint exists there.

## Parameters
| Name | Type   | Required | Description                                                                                     |
|------|--------|----------|-------------------------------------------------------------------------------------------------|
| file | string | yes      | Path to the source file — absolute, or relative to the solution directory (shown by connect_to_vs) |
| line | int    | yes      | 1-based line number                                                                             |

## Returns
Confirmation string, e.g. `Breakpoint removed (if it existed) at RequestContextInitializer.cs:255`

## Example
```
remove_breakpoint(
  file: "src\Service\Implementation\RequestContextInitializer\RequestContextInitializer.cs",
  line: 255
)
```

## Notes
- Call `connect_to_vs` first — it reports the solution root, which relative paths are resolved against.
- Safe to call even if no breakpoint exists at that location.
- Use `list_breakpoints` after to confirm removal.
