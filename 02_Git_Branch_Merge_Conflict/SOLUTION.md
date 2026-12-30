# Lab 02 – One possible workflow

```powershell
git init
git add .
git commit -m "Add student display"
git branch -M main
git switch -c feature/add-email
```
Change the output in `Program.cs` on this branch, then:
```powershell
git add Program.cs
git commit -m "Add student email display"
git switch main
```
Change the same line differently on `main`, then:
```powershell
git add Program.cs
git commit -m "Change student display format"
git merge feature/add-email
```
When Git reports a conflict, open `Program.cs`, choose the final combined code and delete
`<<<<<<<`, `=======`, and `>>>>>>>`. Then:
```powershell
dotnet run
git add Program.cs
git commit -m "Resolve student display merge conflict"
git log --oneline --graph --all
```
