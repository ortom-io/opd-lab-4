#!/bin/sh
# Инициализация локального окружения репозитория (Linux / macOS / Git Bash)
set -e

echo "1/3 Настройка пути к Git Hooks (.githooks)..."
git config core.hooksPath .githooks
chmod +x .githooks/pre-commit
echo "    core.hooksPath = $(git config --get core.hooksPath)"

echo "2/3 Инициализация Git LFS..."
git lfs install --local

echo "3/3 Инициализация и обновление Git Submodules..."
git submodule init
git submodule update

echo "Готово! Локальные хуки, Git LFS и сабмодули настроены."
