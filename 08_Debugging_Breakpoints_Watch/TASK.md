# Lab 08 – IDE debugging and exception handling

**Goal:** Practise breakpoints, conditional breakpoints, step over/into, watch variables, call stack and exception diagnosis.

## Tasks
1. Open `DebugPractice.csproj` in VS Code or Visual Studio.
2. Put a breakpoint on the line that calculates `discount`.
3. Run in Debug mode and inspect `price`, `discountPercent`, and `discount`.
4. Use Step Over and Step Into; inspect the Call Stack.
5. Add a conditional breakpoint for `quantity == 0`.
6. Trigger the invalid quantity and inspect the exception.
7. Fix the input validation and run again.
8. Change a message while debugging to explore Hot Reload (supported edits only).

## Copilot debugging exercise
Paste the exception text and relevant method into Copilot. Ask it to explain the likely cause and suggest a fix. Verify the fix yourself; do not accept generated code without testing.
