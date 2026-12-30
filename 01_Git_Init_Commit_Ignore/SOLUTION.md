# Lab 01 – Reference commands

```powershell
git init
dotnet build .\StudentApp\StudentApp.csproj
@"
bin/
obj/
.vs/
*.user
"@ | Set-Content .gitignore
git add .gitignore StudentApp
git status
git commit -m "Initial student registration app"
git status
```

To inspect a change:
```powershell
# Edit Program.cs first
git diff
git add StudentApp/Program.cs
git commit -m "Update student welcome output"
```
