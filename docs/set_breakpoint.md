# set_breakpoint

**Category:** Breakpoints
**Read-only:** No

## Description
Sets a breakpoint at a specific file path and line number in the Sydney codebase.
If a breakpoint already exists at that location it is replaced.

## Parameters
| Name | Type   | Required | Description                                   |
|------|--------|----------|-----------------------------------------------|
| file | string | yes      | Absolute path to the source file              |
| line | int    | yes      | 1-based line number                           |

## Returns
Confirmation string, e.g. `Breakpoint set at RequestContextInitializer.cs:255`

## Example
```
set_breakpoint(
  file: "C:\Sydney\services\TuringBot\src\Service\Implementation\RequestContextInitializer\RequestContextInitializer.cs",
  line: 255
)
```

## Notes
- The default debugging breakpoint is `RequestContextInitializer.cs:255` — hit on every request.
- Use `list_breakpoints` to verify the breakpoint was registered.
