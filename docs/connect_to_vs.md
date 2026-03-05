# connect_to_vs

**Category:** Connection
**Read-only:** Yes

## Description
Connects to the running Visual Studio instance that has the Sydney solution loaded.
Uses the Windows Running Object Table (ROT) to find the VS process via EnvDTE COM.
Call this before any other debug tools. Safe to call multiple times (idempotent).

## Parameters
None.

## Returns
`"Connected to Visual Studio with Sydney solution."`

## Example
```
connect_to_vs()
```

## Notes
- If VS is not running or the Sydney solution is not open, this throws with a descriptive error.
- You do not need to call this manually before every tool — other tools auto-connect on first use.
- Call explicitly if you see "not connected" errors after VS restarts.
