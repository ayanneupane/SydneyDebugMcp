# evaluate_expression

**Category:** Inspection
**Read-only:** Yes

## Description
Evaluates a C# expression in the context of the current (top) stack frame while VS is in Break mode.
Useful for inspecting nested properties or computed values not directly shown by `get_variables`.

## Parameters
| Name       | Type   | Required | Description                                              |
|------------|--------|----------|----------------------------------------------------------|
| expression | string | yes      | C# expression to evaluate in the current scope           |

## Returns
`"<expression> (<type>) = <value>"` on success, or an error message if evaluation fails.

## Example
```
evaluate_expression(expression: "request.Conversation.Id")
evaluate_expression(expression: "response.ResponseType.ToString()")
evaluate_expression(expression: "myList.Count")
```

## Notes
- Uses variable names visible in the current frame (as shown by `get_variables`).
- Evaluation timeout is 3000 ms (defined in `SydneyConfig.ExpressionTimeoutMs`).
- Complex expressions with side effects may behave unexpectedly — prefer read-only expressions.
- If `IsValidValue` is false, VS could not evaluate the expression (e.g. out of scope, error in eval).
