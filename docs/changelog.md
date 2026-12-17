# Changelog

Все заметные изменения проекта `OPD_Lab4` фиксируются в этом файле.

## [0.1.0] - 2026-12-11
### Added
- Инициализирован репозиторий `opd-lab-4` на базе шаблона Unreal Engine 5.9 (`Third Person`, C++).
- Настроен `.gitignore` для исключения служебных каталогов UE5 (`Binaries/`, `Intermediate/`, `Saved/`, `DerivedDataCache/`, `Builds/`, `.vs/`, `.vscode/`).
- Настроен Git LFS (`.gitattributes`) для всех бинарных расширений UE5 (`*.uasset`, `*.umap` и медиафайлы).
- Добавлена базовая документация прототипа (`README.md`, `docs/architecture.md`, `docs/changelog.md`).
### Added (Джуниор)
- Разделил уровень на 4 секции,c помощью дверей (BP_Doorframe)
- В одну секцию итерактивный blueprint-объект BP_Jumppad
- В другую итерактивный blueprint-объект BP_Wooble_target
- Остальные секции пустые
