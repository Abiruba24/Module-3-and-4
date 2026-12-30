# Lab 04 – Reference workflow

```powershell
git init
git add .
git commit -m "Add price calculator"
git branch -M main
git switch -c feature/discount
```
Make two edits and commits on the feature branch. Then:
```powershell
git switch main
```
Make and commit a different change on `main`. Then:
```powershell
git switch feature/discount
git rebase main
git log --oneline --graph --all
```
If a conflict occurs:
```powershell
# Resolve the file manually
git add Program.cs
git rebase --continue
```
To cancel an in-progress rebase:
```powershell
git rebase --abort
```
Rebase rewrites the feature branch commit history. Avoid rebasing shared commits that others depend on.
