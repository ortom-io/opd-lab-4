# Архитектура прототипа OPD_Lab4

## Общие сведения
- **Движок:** Unreal Engine `5.9`
- **Тип проекта:** C++ (`Third Person` шаблон)
- **Файл проекта:** `OPD_Lab4.uproject`
- **Подключённые плагины:** `ModelingToolsEditorMode`, `StateTree`, `GameplayStateTree`, `ControlRig`, `FullBodyIK`

## Структура каталогов в репозитории
| Папка / файл | Назначение | Хранение в Git |
|---|---|---|
| `OPD_Lab4.uproject` | Дескриптор проекта UE5 (JSON) | Текст (Git) |
| `Config/*.ini` | Конфигурация движка, ввода, редактора и игры | Текст (Git) |
| `Source/OPD_Lab4/` | Исходный код C++ и правила сборки (`*.cpp`, `*.h`, `*.cs`) | Текст (Git) |
| `Content/` | Бинарные ассеты (`*.uasset`) и уровни (`*.umap`) | **Git LFS** |
| `ContentSharedAssets/` | Общая библиотека ассетов (`opd-lab-4-shared-assets`) | **Git Submodule** (`mode 160000`) |
| `.githooks/` | Кроссплатформенный хук `pre-commit` (`#!/bin/sh`, `LF`) и LFS-хуки | Текст (Git) |
| `setup.sh`, `setup.ps1` | Скрипты локальной активации хуков, Git LFS и сабмодулей | Текст (Git) |
| `docs/` | Документация проекта в Markdown (`architecture.md`, `changelog.md`) | Текст (Git) |

Служебные и генерируемые директории (`Binaries/`, `Intermediate/`, `Saved/`, `DerivedDataCache/`, `Builds/`, `.vs/`, `.vscode/`, `*.sln`, `Makefile`) исключены через `.gitignore`.

## Основные классы C++ (`Source/OPD_Lab4/`)
- `AOPD_Lab4Character` (`OPD_Lab4Character.h/.cpp`) — управляемый персонаж с камерой от третьего лица (`SpringArmComponent`, `CameraComponent`) и Enhanced Input.
- `AOPD_Lab4PlayerController` (`OPD_Lab4PlayerController.h/.cpp`) — контроллер игрока и привязка контекстов ввода.
- `AOPD_Lab4GameMode` (`OPD_Lab4GameMode.h/.cpp`) — базовый игровой режим.
- Варианты геймплея в шаблоне: `Variant_Combat`, `Variant_Platforming`, `Variant_SideScrolling`.

## Основные уровни и контент (`Content/`)
- `Content/ThirdPerson/Lvl_ThirdPerson.umap` — основной стартовый уровень прототипа.
- `Content/Characters/` — скелеты, меши и анимации персонажей (Manny / Quinn).
- `Content/Input/` — ассеты Enhanced Input (`IA_*`, `IMC_*`).
- `Content/LevelPrototyping/` — базовые материалы и модульная геометрия уровня.
- `Content/__ExternalActors__/` и `Content/__ExternalObjects__/` — внешние файлы акторов для режима **One File Per Actor (OFPA)** в World Partition.
