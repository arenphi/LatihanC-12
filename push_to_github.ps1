# Skrip Otomatis Push ke GitHub: https://github.com/arenphi/LatihanC-12.git
$ErrorActionPreference = "Stop"

Write-Host "=== Inisialisasi & Push ke GitHub (LatihanC-12) ===" -ForegroundColor Cyan

if (-not (Test-Path ".git")) {
    git init
}

git add .
git commit -m "feat: implementasi lengkap Latihan Bab 12 C# WinForms & MySQL XAMPP"
git branch -M main

$remoteExists = git remote | Select-String -Pattern "^origin$"
if ($remoteExists) {
    git remote set-url origin https://github.com/arenphi/LatihanC-12.git
} else {
    git remote add origin https://github.com/arenphi/LatihanC-12.git
}

git push -u origin main
Write-Host "=== Selesai! Cek repository https://github.com/arenphi/LatihanC-12 ===" -ForegroundColor Green
