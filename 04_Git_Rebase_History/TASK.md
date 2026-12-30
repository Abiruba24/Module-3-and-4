# Lab 04 – Rebase and inspect history

**Goal:** Understand how rebase replays commits on a newer base.

## Tasks
1. Create a repository and commit the starter code.
2. Create `feature/discount` and make two small commits.
3. Switch to `main`, make one separate commit.
4. Switch back to `feature/discount` and run `git rebase main`.
5. If conflicts occur, edit the file, then use `git add` and `git rebase --continue`.
6. Inspect the result using `git log --oneline --graph --all`.
7. Practise cancelling a rebase with `git rebase --abort` in a separate test.
