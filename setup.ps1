# Инициализация локального окружения репозитория (Windows PowerShell)
$ErrorActionPreference = "Stop"

Write-Host "1/3 Настройка пути к Git Hooks (.githooks)..." -ForegroundColor Cyan
git config core.hooksPath .githooks
$hooksPath = git config --get core.hooksPath
Write-Host "    core.hooksPath = $hooksPath"

Write-Host "2/3 Инициализация Git LFS..." -ForegroundColor Cyan
git lfs install --local

Write-Host "3/3 Инициализация и обновление Git Submodules..." -ForegroundColor Cyan
git submodule init
git submodule update

Write-Host "Готово! Локальные хуки, Git LFS и сабмодули настроены." -ForegroundColor Green
