# Changelog

Все заметные изменения проекта `OPD_Lab4` фиксируются в этом файле.

## [0.2.0] - 2026-12-17
### Changed (Сеньор — FelixFly69)
- Изменена геометрия, материалы и освещение на уровне `Lvl_ThirdPerson` (в режиме World Partition / OFPA).

### Added (Джуниор — MaxAj3100ITMO)
- Разделён уровень на 4 секции с помощью дверей (`BP_Doorframe`).
- Добавлен интерактивный Blueprint-объект `BP_JumpPad` в первую секцию.
- Добавлен интерактивный Blueprint-объект `BP_Wooble_target` во вторую секцию.

## [0.1.0] - 2026-12-11
### Added (Девопс — ortom-io)
- Инициализирован репозиторий `opd-lab-4` на базе шаблона Unreal Engine 5.9 (`Third Person`, C++).
- Настроен `.gitignore` для исключения служебных каталогов UE5 (`Binaries/`, `Intermediate/`, `Saved/`, `DerivedDataCache/`, `Builds/`, `.vs/`, `.vscode/`).
- Настроен Git LFS (`.gitattributes`) для всех бинарных расширений UE5 (`*.uasset`, `*.umap` и медиафайлы).
- Добавлена базовая документация прототипа (`README.md`, `docs/architecture.md`, `docs/changelog.md`).
