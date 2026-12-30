# Lab 03 – Reference command sequence

Replace the placeholder URL with your own repository URL.

```powershell
git init
git branch -M main
git add .
git commit -m "Add product listing app"
git remote add origin https://github.com/YOUR_USERNAME/YOUR_REPOSITORY.git
git push -u origin main
```

Clone into another location:
```powershell
cd ..
git clone https://github.com/YOUR_USERNAME/YOUR_REPOSITORY.git ProductListing-Clone
cd ProductListing-Clone
```
Edit `Program.cs`, then:
```powershell
git add Program.cs
git commit -m "Add one more product"
git push
```
Return to the first copy and run:
```powershell
git pull
```
