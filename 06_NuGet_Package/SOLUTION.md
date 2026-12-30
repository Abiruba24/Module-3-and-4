# Lab 06 – Commands

```powershell
cd NugetPractice
dotnet restore
dotnet list package
dotnet run
```
Add/remove the package:
```powershell
dotnet add package Humanizer
dotnet remove package Humanizer
```
The package reference is recorded in the `.csproj`; restore downloads dependencies from configured NuGet sources.
