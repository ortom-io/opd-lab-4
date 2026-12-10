# OPD_Lab4 — Unreal Engine 5.9 + Git (LFS, Submodules, Hooks, OFPA)

Учебный проект по лабораторной работе № 4 (ОПД): настройка инфраструктуры Git для работы с проектом Unreal Engine 5 (C++ Third Person).

## Требования
- **Unreal Engine:** `5.9.0` (Windows / Linux — версия должна совпадать у всех участников)
- **Git** + **Git LFS** (`git lfs install`)

## Быстрый старт после клонирования
```bash
git clone --recurse-submodules https://github.com/ortom-io/opd-lab-4.git
cd opd-lab-4
git lfs pull
```

Активация локальных Git Hooks, Git LFS и Submodules:
- **Linux / macOS / Git Bash:** `./setup.sh`
- **Windows (PowerShell):** `.\setup.ps1`

## Документация
- [Архитектура прототипа](docs/architecture.md)
- [История изменений (Changelog)](docs/changelog.md)
