# Lab 08 – Expected behaviour and debugging hints

Expected first output is an invoice total of 2,700.00 (currency display depends on OS culture),
followed by an input error because quantity is zero.

Useful debugger actions:
- **Breakpoint:** click the gutter beside a line.
- **Conditional breakpoint:** right-click the breakpoint and set `quantity == 0`.
- **Step Over (F10):** execute the current line without entering a method.
- **Step Into (F11):** enter the called method.
- **Watch:** add `price`, `quantity`, `subtotal`, and `discount`.
- **Call Stack:** shows the chain of method calls.
- **Hot Reload:** edit supported code while the app is running in the debugger.

To see a successful run only, remove the second call or change its quantity to a positive value.
