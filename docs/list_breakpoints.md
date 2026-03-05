# list_breakpoints

**Category:** Breakpoints
**Read-only:** Yes

## Description
Lists all breakpoints currently registered in Visual Studio, including their enabled state.

## Parameters
None.

## Returns
Either `"No breakpoints set."` or a formatted list like:
```
2 breakpoint(s):
  [x] RequestContextInitializer.cs:255  (C:\Sydney\...\RequestContextInitializer.cs)
  [ ] Foo.cs:42  (C:\Sydney\...\Foo.cs)
```
`[x]` = enabled, `[ ]` = disabled.

## Example
```
list_breakpoints()
```

## Notes
- Shows both enabled and disabled breakpoints.
- Use after `set_breakpoint` or `remove_breakpoint` to verify the state.
