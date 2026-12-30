# Lab 07 – CLI commands

From this lab folder, create/verify the solution structure:
```powershell
dotnet new sln -n ShopPractice
dotnet sln ShopPractice.sln add ShopApp/ShopApp.csproj
dotnet sln ShopPractice.sln add Shop.Core/Shop.Core.csproj
dotnet add ShopApp/ShopApp.csproj reference Shop.Core/Shop.Core.csproj
dotnet build ShopPractice.sln
dotnet run --project ShopApp/ShopApp.csproj
```
If the SDK creates a `.slnx` file instead of `.sln`, use the generated solution filename in the commands.
