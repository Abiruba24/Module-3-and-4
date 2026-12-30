
# HCL .NET Fullstack – Module 3 & 4 Practice Pack

Based on the uploaded TOC:
- **Module 3 – Version Control: Git**: init, clone, add, commit, push, pull, `.gitignore`, SSH; branches, merge, rebase, conflict resolution.
- **Module 4 – Build Tools, IDE & Debugging**: `dotnet` CLI, project/solution structure, `.csproj`, multi-project awareness, NuGet, Visual Studio/VS Code debugging, breakpoints, watch, call stack, Hot Reload, diagnostics, Copilot-assisted debugging.

## Requirements
- .NET SDK 8 or later (the exercises use standard C# console projects).
- Git installed and configured.
- VS Code with C# Dev Kit, or Visual Studio.

## How to practise
1. Extract the ZIP.
2. Open the extracted `Module_3_4_Coding_Practice` folder in VS Code.
3. Start with `01_Git_...` and continue in order.
4. In each lab, read `TASK.md`, attempt the work yourself, then compare with `SOLUTION.md`.
5. Commands are intended for the VS Code terminal (PowerShell on Windows).

> Module 3 is Git/version-control practice, so those labs use a small C# project as the repository content. Module 4 contains .NET CLI, NuGet and debugging tasks.

## Lab list
| Lab | Module | Practice |
|---|---|---|
| 01 | 3 | Initialise repository, stage, commit, `.gitignore` |
| 02 | 3 | Branch, merge and resolve a conflict |
| 03 | 3 | Clone, push and pull with a remote |
| 04 | 3 | Rebase and inspect history |
| 05 | 4 | Create/build/run/publish a .NET project |
| 06 | 4 | Add and use a NuGet package |
| 07 | 4 | Multi-project solution and project reference |
| 08 | 4 | Debugging, breakpoints, watch and exception handling |

## Common commands
```powershell
dotnet --info
dotnet new console -n PracticeApp
cd PracticeApp
dotnet build
dotnet run
dotnet publish -c Release
```
